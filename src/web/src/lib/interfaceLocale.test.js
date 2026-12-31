import { vi } from 'vitest';
import { interfaceText, interfaceTextProps, resetInterfaceLanguage, setInterfaceLanguage } from './interfaceLocale';

describe('cached locale compatibility', () => {
  afterEach(async () => {
    vi.unstubAllGlobals();
    await resetInterfaceLanguage();
  });

  it('retries an unusable catalog and preserves valid RTL entries alongside English fallbacks', async () => {
    const fetchCatalog = vi.fn()
      .mockResolvedValueOnce({ ok: true, json: async () => ({ Search: {} }) })
      .mockResolvedValueOnce({
        ok: true,
        json: async () => ({
          Search: 'بحث',
          Browse: '  ',
          Downloads: ['a'],
          '{file} by {user}': '{user} / {file}',
          'Retry {count}': 'Retry {total}',
          'Remove {name}': 'Remove {name} {name}',
          'Help {topic}': 'Help',
        }),
      });
    vi.stubGlobal('fetch', fetchCatalog);
    await setInterfaceLanguage('ar');
    expect(interfaceTextProps('Search')).toMatchObject({ lang: 'en', title: 'Search' });
    await setInterfaceLanguage('ar');
    expect(fetchCatalog).toHaveBeenCalledTimes(2);
    expect(interfaceTextProps('Search')).toMatchObject({ lang: 'ar', dir: 'rtl', title: 'بحث' });
    expect(interfaceText('{file} by {user}', { file: 'a.wav', user: 'Lee' })).toBe('Lee / a.wav');
    for (const source of ['Browse', 'Downloads', 'constructor']) {
      expect(interfaceTextProps(source)).toMatchObject({ lang: 'en', dir: 'ltr', title: source });
    }
    expect(interfaceText('Retry {count}', { count: 3 })).toBe('Retry 3');
    expect(interfaceText('Remove {name}', { name: 'A' })).toBe('Remove A');
    expect(interfaceText('Help {topic}', { topic: 'B' })).toBe('Help B');
  });
});
