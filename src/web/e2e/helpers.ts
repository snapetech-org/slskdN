import { type NodeCfg } from './env';
import { T } from './selectors';
import {
  type APIRequestContext,
  type ConsoleMessage,
  expect,
  type Page,
  type Request,
  type Response,
} from '@playwright/test';

// Startup indexing can still hold the scan lock after login. Only a busy
// scanner is retryable. Require an accepted request before checking results.
export async function requestShareScan(
  request: APIRequestContext,
  apiUrl: string,
  headers: Record<string, string>,
): Promise<void> {
  await expect.poll(async () => {
    const response = await request.put(`${apiUrl}/api/v0/shares`, { headers });
    if (response.status() === 409) return false;
    if (!response.ok()) throw new Error(`Share scan failed with HTTP ${response.status()}`);
    return true;
  }, { intervals: [250, 500, 1_000], timeout: 30_000 }).toBe(true);
}

function logWithTimestamp(message: string): void {
  const timestamp = new Date().toISOString();
  console.log(`[${timestamp}] ${message}`);
}

function diagnosticUrl(value: string): string {
  const url = new URL(value);
  if (url.protocol !== 'http:' && url.protocol !== 'https:') {
    return `${url.protocol}[redacted]`;
  }

  return `${url.origin}${url.pathname}`;
}

export async function waitForHealth(
  request: APIRequestContext,
  baseUrl: string,
) {
  const startTime = Date.now();
  const health = `${baseUrl}/health`;
  let lastConnectionError: string | undefined;
  logWithTimestamp(`[waitForHealth] Starting health check for ${baseUrl}`);

  // A restart briefly closes the listener. Treat that expected gap as not-ready
  // and keep polling until the bounded 15-second startup window expires.
  for (let index = 0; index < 30; index++) {
    try {
      const res = await request.get(health, {
        failOnStatusCode: false,
        timeout: 1_000,
      });
      if (res.ok()) {
        const elapsed = Date.now() - startTime;
        logWithTimestamp(
          `[waitForHealth] Health check passed after ${elapsed}ms`,
        );
        return;
      }
    } catch (error) {
      const message = error instanceof Error ? error.message : String(error);
      if (!/\b(?:ECONNREFUSED|ECONNRESET|EHOSTUNREACH|ETIMEDOUT|socket hang up)\b/iu.test(message)) {
        throw error;
      }

      lastConnectionError = message;
    }

    await new Promise((r) => setTimeout(r, 500));
  }

  const elapsed = Date.now() - startTime;
  const detail = lastConnectionError ? `; last connection error: ${lastConnectionError}` : '';
  throw new Error(`Timed out waiting for ${health} after ${elapsed}ms${detail}`);
}
export async function login(page: Page, node: NodeCfg) {
  const loginStartTime = Date.now();
  logWithTimestamp(`[Login] Starting login for ${node.baseUrl}`);

  // Capture network responses to diagnose loading issues
  const networkLog: Array<{
    status: number;
    time: number;
    type: string;
    url: string;
  }> = [];
  const failedRequestLog: Array<{
    error: string;
    method: string;
    time: number;
    type: string;
    url: string;
  }> = [];
  let loginSubmitted = false;
  const baseUrlPrefix = node.baseUrl.endsWith('/') ? node.baseUrl : `${node.baseUrl}/`;
  const handleResponse = (response: Response) => {
    const responseUrl = response.url();
    if (responseUrl.startsWith(baseUrlPrefix) && !responseUrl.includes('/api/')) {
      const url = diagnosticUrl(responseUrl);
      const status = response.status();
      networkLog.push({
        status,
        time: Date.now() - loginStartTime,
        type: response.request().resourceType(),
        url,
      });
      if (!(status >= 200 && status < 400)) {
        logWithTimestamp(
          `[Login] Failed response: ${status} ${url}`,
        );
      }
    }
  };
  const handleRequestFailed = (request: Request) => {
    if (loginSubmitted) return;

    const failure = request.failure()?.errorText || 'unknown';
    const failedRequest = {
      error: failure,
      method: request.method(),
      time: Date.now() - loginStartTime,
      type: request.resourceType(),
      url: diagnosticUrl(request.url()),
    };
    failedRequestLog.push(failedRequest);
    logWithTimestamp(
      `[Login] Failed request: ${failedRequest.method} ${failedRequest.type} ${failedRequest.url} - ${failedRequest.error}`,
    );
  };
  page.on('requestfailed', handleRequestFailed);
  page.on('response', handleResponse);

  // Capture console errors
  const consoleErrors: string[] = [];
  const handleConsole = (message: ConsoleMessage) => {
    if (message.type() === 'error') {
      const text = message.text();
      consoleErrors.push(text);
      logWithTimestamp(`[Login] Console error: ${text}`);
    }
  };
  page.on('console', handleConsole);

  try {
  await page.goto(node.baseUrl, { timeout: 10_000, waitUntil: 'domcontentloaded' });
  const navElapsed = Date.now() - loginStartTime;
  logWithTimestamp(`[Login] Navigation completed in ${navElapsed}ms`);

  // Check what we actually got
  const content = await page.content();
  const title = await page.title();
  const url = page.url();

  const checkElapsed = Date.now() - loginStartTime;
  logWithTimestamp(
    `[Login] After navigation - URL: ${url}, Title: ${title}, Content length: ${content.length} (+${checkElapsed}ms)`,
  );
  logWithTimestamp(
    `[Login] Content preview (first 500 chars): ${content.slice(0, 500)}`,
  );

  // Check for #root
  const rootCount = await page.locator('#root').count();
  const rootContent = await page
    .locator('#root')
    .textContent()
    .then((value) => value || '')
    .catch(() => '');
  logWithTimestamp(
    `[Login] #root count: ${rootCount}, content length: ${rootContent.length}`,
  );
  if (rootContent.length < 100) {
    logWithTimestamp(`[Login] #root content: ${rootContent}`);
  }

  // Check for React mounting
  const hasReactContent = await page
    .evaluate(() => {
      const root = document.querySelector('#root');
      return Boolean(
        root &&
          root.children.length > 0 &&
          !root.querySelector('#app-startup'),
      );
    })
    .catch(() => false);
  logWithTimestamp(
    `[Login] React has mounted (startup fallback replaced): ${hasReactContent}`,
  );

  // Check network log
  logWithTimestamp(`[Login] Network requests: ${networkLog.length} total`);
  logWithTimestamp(`[Login] Failed browser requests: ${failedRequestLog.length} total`);
  if (failedRequestLog.length > 0) {
    logWithTimestamp(
      `[Login] Failed browser request details: ${JSON.stringify(failedRequestLog, null, 2)}`,
    );
  }
  const failedRequests = networkLog.filter((r) => !(r.status >= 200 && r.status < 400));
  if (failedRequests.length > 0) {
    logWithTimestamp(
      `[Login] Failed requests: ${JSON.stringify(failedRequests, null, 2)}`,
    );
  }

  // Check console errors
  if (consoleErrors.length > 0) {
    logWithTimestamp(
      `[Login] Console errors (${consoleErrors.length}): ${consoleErrors.join('; ')}`,
    );
  }

  // Wait for React to mount - check for root div or any React-rendered content
  // The login form should appear once React loads
  logWithTimestamp(`[Login] Waiting for #root...`);
  const rootWaitStart = Date.now();
  try {
    await page.waitForSelector('#root', { state: 'attached', timeout: 10_000 });
    logWithTimestamp(
      `[Login] #root found after ${Date.now() - rootWaitStart}ms`,
    );
  } catch (error) {
    logWithTimestamp(
      `[Login] #root not found after ${Date.now() - rootWaitStart}ms: ${error}`,
    );
    throw new Error(
      `React root not found. Content length: ${content.length}, Root count: ${rootCount}, Network requests: ${networkLog.length}, Console errors: ${consoleErrors.length}`,
    );
  }

  // Wait for the login form to appear (either by testid or by placeholder text as fallback)
  console.log(`[Login] Waiting for login form...`);
  try {
    await page.waitForSelector(`[data-testid="${T.loginUsername}"]`, {
      timeout: 10_000,
    });
    console.log(`[Login] Login form found by testid`);
  } catch {
    console.log(
      `[Login] Login form not found by testid, trying placeholder...`,
    );
    // Fallback: wait for input with "Username" placeholder
    try {
      await page.waitForSelector('input[placeholder*="Username" i]', {
        timeout: 10_000,
      });
      console.log(`[Login] Login form found by placeholder`);
    } catch {
      // Last resort: check what's actually on the page
      const allInputs = await page.locator('input').count();
      const allButtons = await page.locator('button').count();
      const bodyText = await page
        .locator('body')
        .textContent()
        .then((value) => value || '')
        .catch(() => '');
      console.error(
        `[Login] Login form not found. Inputs: ${allInputs}, Buttons: ${allButtons}, Body text length: ${bodyText.length}`,
      );
      if (bodyText.length < 200) {
        console.error(`[Login] Body text: ${bodyText}`);
      }

      throw new Error(
        `Login form not found. Content length: ${content.length}, Root count: ${rootCount}, Inputs: ${allInputs}, Console errors: ${consoleErrors.length}`,
      );
    }
  }

  // Prefer input element over wrapper div
  const user = page
    .locator('input[placeholder*="Username" i]')
    .or(page.getByTestId(T.loginUsername).locator('input'))
    .first();
  const pass = page
    .locator('input[type="password"]')
    .or(page.getByTestId(T.loginPassword).locator('input'))
    .first();
  const submit = page
    .getByTestId(T.loginSubmit)
    .or(page.locator('button:has-text("Login")'))
    .first();

  await expect(user).toBeVisible({ timeout: 15_000 });
  await user.fill(node.username);
  await pass.fill(node.password);

  // Wait for submit button to be enabled (React might disable it until fields are filled)
  await expect(submit).toBeEnabled({ timeout: 5_000 });

  // Wait for the login API call to complete before checking for navigation
  // The login endpoint is POST /api/v0/session
  const loginResponsePromise = page.waitForResponse(
    (response) =>
      response.url().includes('/api/v0/session') &&
      response.request().method() === 'POST',
    { timeout: 15_000 },
  );

  loginSubmitted = true;
  await submit.click();

  // Wait for the login API response and check status
  let loginResponse;
  try {
    loginResponse = await loginResponsePromise;
    const status = loginResponse.status();
    const body = await loginResponse.json().catch(() => null);
    const apiElapsed = Date.now() - loginStartTime;
    logWithTimestamp(
      `[Login] API call completed with status ${status} after ${apiElapsed}ms`,
    );
    if (status !== 200) {
      logWithTimestamp(
        `[Login] Login failed with status ${status}, body: ${JSON.stringify(body)}`,
      );
      throw new Error(`Login API returned ${status}: ${JSON.stringify(body)}`);
    }

    if (!body || !body.token) {
      logWithTimestamp(`[Login] Login response missing token: ${JSON.stringify(body)}`);
      throw new Error('Login response missing token');
    }

    logWithTimestamp('[Login] API call completed successfully, token received');
  } catch (error) {
    console.error('[Login] Login API call failed or timed out:', error);
    throw error;
  }

  // Poll for token to be stored (more efficient than fixed timeout)
  // The React app stores the token asynchronously after receiving the response
  // The token key is 'slskd-token' (from config.js)
  let token: string | null = null;
  for (let index = 0; index < 10; index++) {
    token = await page.evaluate(() => {
      return (
        sessionStorage.getItem('slskd-token') ||
        localStorage.getItem('slskd-token')
      );
    });
    if (token) {
      const tokenElapsed = Date.now() - loginStartTime;
      logWithTimestamp(
        `[Login] Token stored successfully after ${tokenElapsed}ms`,
      );
      break;
    }

    await new Promise((r) => setTimeout(r, 200)); // Reduced from 300ms
  }

  if (!token) {
    const storageState = await page.evaluate(() => ({
      localStorageEntryCount: localStorage.length,
      sessionStorageEntryCount: sessionStorage.length,
      localTokenPresent: Boolean(localStorage.getItem('slskd-token')),
      sessionTokenPresent: Boolean(sessionStorage.getItem('slskd-token')),
    }));
    console.error(
      '[Login] Token not found after polling. Storage state:',
      storageState,
    );
    throw new Error('Login token not found in storage after login');
  }

  // Wait for navigation after login - either URL changes or nav appears
  // The app might redirect or the React app re-renders with authenticated state
  await Promise.race([
    page
      .waitForURL(
        (url) => !url.pathname.includes('/login') && url.href.startsWith(node.baseUrl),
        { timeout: 8_000 },
      )
      .catch(() => {}),
    page
      .waitForSelector(`[data-testid="${T.navSystem}"]`, { timeout: 8_000 })
      .catch(() => {}),
    page.waitForLoadState('networkidle', { timeout: 5_000 }).catch(() => {}), // More efficient than fixed timeout
  ]);

  // Wait for the session check API call to complete (the app checks /session on load)
  // This might be failing with 401 if the token isn't being sent correctly
  try {
    await page.waitForResponse(
      (response) =>
        response.url().includes('/api/v0/session') &&
        response.request().method() === 'GET',
      { timeout: 5_000 },
    );
    const sessionElapsed = Date.now() - loginStartTime;
    logWithTimestamp(
      `[Login] Session check API call completed after ${sessionElapsed}ms`,
    );
  } catch {
    console.log(
      '[Login] Session check API call timeout (may not have been called)',
    );
  }

  // Wait for React to finish rendering - use load state instead of fixed timeout
  await page.waitForLoadState('domcontentloaded').catch(() => {});

  // A stable post-login condition: sidebar/system link present
  // Try multiple ways to detect successful login
  // Note: Semantic UI Menu.Item might not forward data-testid properly, so try multiple selectors
  try {
    // First try the data-testid
    await expect(page.getByTestId(T.navSystem)).toBeVisible({
      timeout: 20_000,
    });
    const navElapsed = Date.now() - loginStartTime;
    logWithTimestamp(
      `[Login] Found nav-system using data-testid after ${navElapsed}ms`,
    );
  } catch {
    // Fallback: try finding by text content or by the Menu.Item structure
    // Semantic UI might render the menu items differently
    const navByText = page
      .getByRole('link', { name: /system/i })
      .or(page.locator('a:has-text("System")'));
    const navByMenuItem = page.locator(
      '.ui.menu .item[data-testid="nav-system"]',
    );
    const navByAnyText = page
      .locator('text=System')
      .filter({ has: page.locator('a, .item') });

    // Try waiting for any of these
    try {
      const found = navByText
        .or(navByMenuItem)
        .or(navByAnyText)
        .or(page.getByTestId(T.navSystem));
      await expect(found.first()).toBeVisible({ timeout: 10_000 });
      const navFallbackElapsed = Date.now() - loginStartTime;
      logWithTimestamp(
        `[Login] Found nav element using fallback selector after ${navFallbackElapsed}ms`,
      );
      return; // Success with fallback
    } catch {
      // Continue to full debugging below
      console.log('[Login] Fallback selectors also failed');
    }

    // Enhanced debugging: check what's actually on the page
    const currentUrl = page.url();
    const hasLoginForm = (await page.getByTestId(T.loginUsername).count()) > 0;

    // Check for nav elements using multiple methods
    const navByTestId = await page.locator('[data-testid^="nav-"]').count();
    const navByMenu = await page.locator('.ui.menu, .navigation').count();
    const navByTextCount = await page
      .locator('text=/Search|Downloads|System/i')
      .count();

    // Check for JavaScript errors
    const jsErrors = await page
      .evaluate(() => {
        return (window as Window & { __playwright_errors__?: string[] }).__playwright_errors__ || [];
      })
      .catch(() => []);

    // Check page content
    const bodyText = await page
      .locator('body')
      .textContent()
      .then((value) => value || '')
      .catch(() => '');
    const hasRoot = (await page.locator('#root').count()) > 0;
    const rootContent = await page
      .locator('#root')
      .textContent()
      .then((value) => value || '')
      .catch(() => '');

    // Check if menu items exist in DOM (even if not visible)
    const menuItemsInDom = await page.evaluate(() => {
      const items = document.querySelectorAll<HTMLElement>(
        '.ui.menu .item, [data-testid^="nav-"]',
      );
      return Array.from(items).map((element) => ({
        testid: element.dataset.testid,
        text: element.textContent?.trim().slice(0, 50),
        visible: element.offsetParent !== null,
      }));
    });

    console.log(`[Login Debug] URL: ${currentUrl}`);
    console.log(`[Login Debug] Has login form: ${hasLoginForm}`);
    console.log(`[Login Debug] Nav by testid: ${navByTestId}`);
    console.log(`[Login Debug] Nav menu containers: ${navByMenu}`);
    console.log(`[Login Debug] Nav by text: ${navByTextCount}`);
    console.log(`[Login Debug] Token in storage: ${token ? 'yes' : 'no'}`);
    console.log(
      `[Login Debug] Menu items in DOM: ${JSON.stringify(menuItemsInDom)}`,
    );

    // If we have menu items in DOM, even if not visible, login likely succeeded
    if (menuItemsInDom.length > 0) {
      console.log('[Login] Menu items found in DOM, login likely succeeded');
      // Try to wait for at least one to become visible
      try {
        await page.waitForSelector('.ui.menu .item, [data-testid^="nav-"]', {
          state: 'visible',
          timeout: 5_000,
        });
        console.log('[Login] At least one nav item is now visible');
        return;
      } catch {
        // If they're in DOM but not visible, that's still OK - the app is loaded
        console.log(
          '[Login] Menu items in DOM but not visible - this may be OK',
        );
        if (!hasLoginForm && !currentUrl.includes('/login') && token) {
          console.log(
            '[Login] Considering login successful: no login form, token present, menu in DOM',
          );
          return;
        }
      }
    }

    if (!hasLoginForm && !currentUrl.includes('/login') && token) {
      // We're past login, have a token, and no login form - login succeeded
      // The nav might just not be visible yet or testids aren't working
      console.log(
        '[Login] Login appears successful: no login form, token present, navigated away from login',
      );
      return;
    }

    // Last resort: check if we're still on login page
    if (hasLoginForm || currentUrl.includes('/login')) {
      throw new Error(
        `Login failed - still on login page. URL: ${currentUrl}, Token: ${token ? 'present' : 'missing'}`,
      );
    }

    // If we're not on login page but nav isn't visible, it might be a rendering issue
    throw new Error(
      `Login may have succeeded but nav elements not found. URL: ${currentUrl}, Nav testid count: ${navByTestId}, Menu items in DOM: ${menuItemsInDom.length}, Token: ${token ? 'present' : 'missing'}`,
    );
  }
  } finally {
    page.off('requestfailed', handleRequestFailed);
    page.off('response', handleResponse);
    page.off('console', handleConsole);
  }
}

export async function waitForLibraryItem(
  page: Page,
  query: string,
  timeoutMs: number = 20_000,
) {
  const start = Date.now();
  logWithTimestamp(
    `[waitForLibraryItem] Starting search for "${query}" (timeout: ${timeoutMs}ms)`,
  );
  let lastError = 'no response';

  while (Date.now() - start < timeoutMs) {
    const result = await page.evaluate(async (q) => {
      const token =
        sessionStorage.getItem('slskd-token') ||
        localStorage.getItem('slskd-token');
      if (!token) {
        return { ok: false, status: 401, text: 'missing token' };
      }

      const res = await fetch(
        `/api/v0/library/items?query=${encodeURIComponent(q)}&limit=5`,
        {
          headers: { Authorization: `Bearer ${token}` },
        },
      );
      const text = await res.text();
      return { ok: res.ok, status: res.status, text };
    }, query);

    if (result.ok) {
      try {
        const parsed = JSON.parse(result.text);
        const items = parsed?.items || [];
        if (Array.isArray(items) && items.length > 0) {
          const elapsed = Date.now() - start;
          logWithTimestamp(
            `[waitForLibraryItem] Found item after ${elapsed}ms`,
          );
          return items[0];
        }

        lastError = 'no items returned';
      } catch {
        lastError = 'invalid JSON';
      }
    } else {
      lastError = `status ${result.status}: ${result.text}`;
    }

    await page.waitForTimeout(500); // Reduced from 1000ms
  }

  const elapsed = Date.now() - start;
  logWithTimestamp(
    `[waitForLibraryItem] Timeout after ${elapsed}ms: ${lastError}`,
  );
  throw new Error(`Library item search failed for "${query}": ${lastError}`);
}

export async function goto(page: Page, node: NodeCfg, route: string) {
  await page.goto(`${node.baseUrl}${route}`, { waitUntil: 'domcontentloaded' });
}

export async function clickNav(page: Page, testId: string) {
  // Some destinations live inside a collapsed nav group (Discover / Network /
  // Sharing dropdowns) — open the enclosing dropdown first if the target
  // exists in the DOM but isn't visible yet.
  const targetInDom = page.locator(`[data-testid="${testId}"]`).first();
  const alreadyVisible = await targetInDom.isVisible().catch(() => false);
  if (!alreadyVisible) {
    const enclosingDropdown = page
      .locator(`[data-navigation-targets~="${testId}"]`)
      .first();
    if (await enclosingDropdown.count()) {
      await enclosingDropdown.click();
      await page
        .locator(`[data-testid="${testId}"]`)
        .first()
        .waitFor({ state: 'visible', timeout: 5_000 })
        .catch(() => {});
    }
  }

  // The Link component wraps the Menu.Item, so we need to find the Link that contains the Menu.Item
  // Try multiple approaches to find the clickable element
  const menuItem = page.getByTestId(testId);
  const linkWithMenuItem = page.locator(`a:has([data-testid="${testId}"])`);
  const menuItemInLink = page.locator(
    `.ui.menu a:has([data-testid="${testId}"])`,
  );

  // Wait for at least one to be visible
  let element = linkWithMenuItem.or(menuItemInLink).or(menuItem);

  try {
    await expect(element.first()).toBeVisible({ timeout: 15_000 });
    element = element.first();
  } catch {
    // Fallback: try finding by menu structure
    const navByMenu = page.locator(`.ui.menu .item[data-testid="${testId}"]`);
    try {
      await expect(navByMenu.first()).toBeVisible({ timeout: 8_000 });
      element = navByMenu.first();
    } catch {
      // Last resort: wait for load state and try again
      await page
        .waitForLoadState('networkidle', { timeout: 3_000 })
        .catch(() => {});
      await expect(menuItem.first()).toBeVisible({ timeout: 8_000 });
      element = menuItem.first();
    }
  }

  // Get current URL before clicking
  const urlBefore = page.url();

  // Click the element - prefer clicking the Link if we found it, otherwise click the Menu.Item
  // React Router Link should handle navigation immediately
  try {
    await element.click({ timeout: 5_000 });
  } catch {
    // If normal click fails, try force click
    await element.click({ force: true, timeout: 5_000 });
  }

  // Wait for URL to change (React Router does client-side navigation immediately)
  // But don't fail if it doesn't change - let the test handle that
  try {
    await page.waitForURL((url) => url.href !== urlBefore, { timeout: 3_000 });
  } catch {
    // URL didn't change, but that's OK - might have already been on that page
  }

  // Give React Router a moment to update the DOM
  await page.waitForTimeout(200); // Reduced from 300ms
}

export async function verifySpaFallback(
  request: APIRequestContext,
  baseUrl: string,
) {
  // First verify root serves index.html
  const rootResponse = await request.get(baseUrl, { failOnStatusCode: false });
  const rootStatus = rootResponse.status();
  const rootBody = await rootResponse.text();

  console.log(`[SPA Check] Root (/) status: ${rootStatus}`);
  console.log(`[SPA Check] Root body length: ${rootBody.length}`);
  console.log(
    `[SPA Check] Root body contains <html: ${rootBody.includes('<html')}`,
  );
  console.log(
    `[SPA Check] Root body contains #root: ${rootBody.includes('id="root"') || rootBody.includes("id='root'")}`,
  );

  if (rootStatus !== 200) {
    throw new Error(`Root path returned ${rootStatus}, expected 200`);
  }

  if (!rootBody.includes('<html') || !rootBody.includes('root')) {
    throw new Error(
      `Root path does not appear to serve index.html. Body length: ${rootBody.length}, Contains <html: ${rootBody.includes('<html')}, Contains root: ${rootBody.includes('root')}`,
    );
  }

  // Then verify a client-side route
  const clientRouteResponse = await request.get(`${baseUrl}/downloads`, {
    failOnStatusCode: false,
  });
  const clientRouteStatus = clientRouteResponse.status();
  const clientRouteBody = await clientRouteResponse.text();

  console.log(
    `[SPA Check] Client route (/downloads) status: ${clientRouteStatus}`,
  );
  console.log(
    `[SPA Check] Client route body length: ${clientRouteBody.length}`,
  );
  console.log(
    `[SPA Check] Client route body contains <html: ${clientRouteBody.includes('<html')}`,
  );
  console.log(
    `[SPA Check] Client route body contains #root: ${clientRouteBody.includes('id="root"') || clientRouteBody.includes("id='root'")}`,
  );

  if (clientRouteStatus === 404) {
    throw new Error(
      `Client route /downloads returned 404. SPA fallback is not working. Root works: ${rootStatus === 200}`,
    );
  }

  if (clientRouteStatus !== 200) {
    console.warn(
      `[SPA Check] Client route returned ${clientRouteStatus}, expected 200`,
    );
  }

  if (clientRouteBody.length < 100 || !clientRouteBody.includes('<html')) {
    throw new Error(
      `Client route /downloads does not appear to serve index.html. Status: ${clientRouteStatus}, Body length: ${clientRouteBody.length}, Contains <html: ${clientRouteBody.includes('<html')}`,
    );
  }

  return {
    clientRouteOk: clientRouteStatus === 200,
    rootOk: rootStatus === 200,
  };
}

export async function getAuthToken(page: Page): Promise<string> {
  const token = await page.evaluate(() => {
    return (
      sessionStorage.getItem('slskd-token') ||
      localStorage.getItem('slskd-token') ||
      ''
    );
  });

  if (!token) {
    throw new Error('Auth token not found after login.');
  }

  return token;
}

export async function announceShareGrant({
  request,
  owner,
  recipient,
  ownerToken,
  recipientToken,
  shareGrantId,
  tokenOverride,
  expiresInSeconds = 3_600,
  shareOverride,
}: {
  expiresInSeconds?: number;
  owner: NodeCfg;
  ownerToken: string;
  recipient: NodeCfg;
  recipientToken: string;
  request: APIRequestContext;
  shareGrantId: string;
  shareOverride?: {
    allowDownload?: boolean;
    allowReshare?: boolean;
    allowStream?: boolean;
    collectionId?: string;
    expiryUtc?: string;
    maxBitrateKbps?: number | null;
    maxConcurrentStreams?: number;
  };
  tokenOverride?: string;
}): Promise<{ token: string }> {
  const announceStartTime = Date.now();
  logWithTimestamp(
    `[announceShareGrant] Starting announcement for share grant ${shareGrantId}`,
  );
  const authOwner = { Authorization: `Bearer ${ownerToken}` };
  const authRecipient = { Authorization: `Bearer ${recipientToken}` };

  let share = shareOverride;
  if (!share) {
    const shareRes = await request.get(
      `${owner.baseUrl}/api/v0/share-grants/${shareGrantId}`,
      { headers: authOwner },
    );
    if (!shareRes.ok()) {
      throw new Error(
        `Failed to load share grant: ${shareRes.status()} ${shareRes.statusText()}`,
      );
    }

    share = await shareRes.json();
  }

  // Responses from APIRequestContext can be snake_case depending on endpoint.
  const shareCollectionId = share?.collectionId || (share as any)?.collection_id;
  const shareAllowDownload =
    share?.allowDownload ?? (share as any)?.allow_download ?? (share as any)?.allowdownload;
  const shareAllowReshare =
    share?.allowReshare ?? (share as any)?.allow_reshare ?? (share as any)?.allowreshare;
  const shareAllowStream =
    share?.allowStream ?? (share as any)?.allow_stream ?? (share as any)?.allowstream;
  const shareExpiryUtc = share?.expiryUtc || (share as any)?.expiry_utc;
  const shareMaxConcurrentStreams =
    share?.maxConcurrentStreams || (share as any)?.max_concurrent_streams;
  const shareMaxBitrateKbps =
    share?.maxBitrateKbps ?? (share as any)?.max_bitrate_kbps;

  if (!shareCollectionId) {
    throw new Error('Share grant missing collectionId.');
  }

  const collectionRes = await request.get(
    `${owner.baseUrl}/api/v0/collections/${shareCollectionId}`,
    { headers: authOwner },
  );
  if (!collectionRes.ok()) {
    throw new Error(
      `Failed to load collection: ${collectionRes.status()} ${collectionRes.statusText()}`,
    );
  }

  const collection = await collectionRes.json();

  const itemsRes = await request.get(
    `${owner.baseUrl}/api/v0/collections/${shareCollectionId}/items`,
    { headers: authOwner },
  );
  if (!itemsRes.ok()) {
    throw new Error(
      `Failed to load collection items: ${itemsRes.status()} ${itemsRes.statusText()}`,
    );
  }

  const items = await itemsRes.json();

  let token = tokenOverride;
  if (!token) {
    const tokenRes = await request.post(
      `${owner.baseUrl}/api/v0/share-grants/${shareGrantId}/token`,
      {
        data: { expiresInSeconds },
        headers: authOwner,
      },
    );
    if (!tokenRes.ok()) {
      const body = await tokenRes.text();
      throw new Error(
        `Failed to create share token: ${tokenRes.status()} ${body}`,
      );
    }

    const tokenBody = await tokenRes.json();
    token = tokenBody?.token;
    if (!token) {
      throw new Error('Share token missing from response.');
    }
  }

  const payload = {
    allowDownload: Boolean(shareAllowDownload),
    allowReshare: Boolean(shareAllowReshare),
    allowStream: Boolean(shareAllowStream),
    collectionDescription:
      collection?.description || (collection as any)?.collection_description || null,
    collectionId: shareCollectionId,
    collectionTitle: collection?.title || (collection as any)?.collection_title || null,
    collectionType: collection?.type || (collection as any)?.collection_type || null,
    expiryUtc: shareExpiryUtc,
    items: Array.isArray(items)
      ? items.map((item) => ({
          contentId: item?.contentId || (item as any)?.content_id,
          mediaKind: item?.mediaKind || (item as any)?.media_kind,
          ordinal: item.ordinal,
        }))
      : [],
    maxBitrateKbps: shareMaxBitrateKbps,
    maxConcurrentStreams: shareMaxConcurrentStreams,
    ownerEndpoint: owner.baseUrl,
    ownerUserId: owner.username,
    recipientUserId: recipient.username,
    shareGrantId,
    token,
  };

  const announceRes = await request.post(
    `${recipient.baseUrl}/api/v0/share-grants/announce`,
    { data: payload, headers: authRecipient },
  );
  if (!announceRes.ok()) {
    const body = await announceRes.text();
    throw new Error(
      `Failed to announce share grant: ${announceRes.status()} ${body}`,
    );
  }

  const announceElapsed = Date.now() - announceStartTime;
  logWithTimestamp(
    `[announceShareGrant] Announcement completed in ${announceElapsed}ms`,
  );
  return { token };
}

export async function waitForShareGrantById({
  request,
  baseUrl,
  token,
  shareGrantId,
  timeoutMs = 30_000,
}: {
  baseUrl: string;
  request: APIRequestContext;
  shareGrantId: string;
  timeoutMs?: number;
  token: string;
}): Promise<boolean> {
  const start = Date.now();
  const auth = { Authorization: `Bearer ${token}` };
  logWithTimestamp(`[waitForShareGrantById] Starting wait for ${shareGrantId}`);

  while (Date.now() - start < timeoutMs) {
    const res = await request.get(
      `${baseUrl}/api/v0/share-grants/${shareGrantId}`,
      {
        failOnStatusCode: false,
        headers: auth,
      },
    );
    if (res.ok()) {
      const elapsed = Date.now() - start;
      logWithTimestamp(
        `[waitForShareGrantById] Share grant found after ${elapsed}ms`,
      );
      return true;
    }

    if (res.status() === 404) {
      await new Promise((resolve) => setTimeout(resolve, 250)); // Reduced from 500ms
      continue;
    }

    const elapsed = Date.now() - start;
    logWithTimestamp(
      `[waitForShareGrantById] Failed with status ${res.status()} after ${elapsed}ms`,
    );
    return false;
  }

  const elapsed = Date.now() - start;
  logWithTimestamp(`[waitForShareGrantById] Timeout after ${elapsed}ms`);
  return false;
}

export async function waitForDownloadInList({
  request,
  baseUrl,
  token,
  searchTerms,
  timeoutMs = 30_000,
}: {
  baseUrl: string;
  request: APIRequestContext;
  searchTerms: string[];
  timeoutMs?: number;
  token: string;
}): Promise<boolean> {
  const start = Date.now();
  logWithTimestamp(
    `[waitForDownloadInList] Starting wait for "${searchTerms.join(', ')}" (timeout: ${timeoutMs}ms)`,
  );
  const auth = { Authorization: `Bearer ${token}` };

  while (Date.now() - start < timeoutMs) {
    const res = await request.get(`${baseUrl}/api/v0/transfers/downloads`, {
      failOnStatusCode: false,
      headers: auth,
    });
    if (res.ok()) {
      const payload = await res.json().catch(() => []);
      const users = Array.isArray(payload) ? payload : [];
      const files = users.flatMap((user) =>
        Array.isArray(user?.directories)
          ? user.directories.flatMap((dir: { files?: any[] }) =>
              Array.isArray(dir?.files) ? dir.files : [],
            )
          : [],
      );

      const match = files.find((file) => {
        const filename =
          file?.filename || file?.Filename || file?.name || file?.Name || '';
        const state = file?.state || file?.State || '';
        const lower = String(filename).toLowerCase();
        const matches = searchTerms.some((term) =>
          lower.includes(term.toLowerCase()),
        );
        if (!matches) return false;
        if (!state) return true;
        return String(state).toLowerCase().includes('completed');
      });

      if (match) {
        const elapsed = Date.now() - start;
        logWithTimestamp(
          `[waitForDownloadInList] Download found after ${elapsed}ms`,
        );
        return true;
      }
    }

    await new Promise((resolve) => setTimeout(resolve, 500)); // Reduced from 1000ms
  }

  const elapsed = Date.now() - start;
  logWithTimestamp(`[waitForDownloadInList] Timeout after ${elapsed}ms`);
  return false;
}
