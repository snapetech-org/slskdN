import { useInterfaceLanguage } from "../lib/interfaceLocale";
import { useExperiencePreference } from '../lib/experiencePreferences';
import React from 'react';
import { NavLink } from 'react-router-dom';
import { Icon, Menu, Popup } from 'semantic-ui-react';


const transfers = {
  icon: 'exchange',
  key: 'transfers',
  label: 'Transfers',
  items: [
    { icon: 'download', label: 'Downloads', testId: 'nav-downloads', to: '/downloads' },
    { icon: 'upload', label: 'Uploads', testId: 'nav-uploads', to: '/uploads' },
  ],
};

const NAVIGATION_GROUPS = [
  {
    icon: 'compass outline',
    key: 'discover',
    label: "Discover",
    items: [
      { icon: 'crosshairs', label: "Discovery Graph", testId: 'nav-discovery-graph', to: '/discovery-graph' },
      { icon: 'list alternate outline', label: "Playlist Intake", testId: 'nav-playlist-intake', to: '/playlist-intake' },
      { icon: 'star', label: "Wishlist", testId: 'nav-wishlist', to: '/wishlist' },
      { icon: 'music', label: "Lidarr", testId: 'nav-lidarr', to: '/lidarr' },
    ],
  },
  {
    icon: 'user circle outline',
    key: 'network',
    label: "Network",
    items: [
      { icon: 'users', label: "Users", testId: 'nav-users', to: '/users' },
      { icon: 'address book', label: "Contacts", testId: 'nav-contacts', to: '/contacts' },
      { icon: 'key', label: "Solid", testId: 'nav-solid', to: '/solid' },
    ],
  },
  {
    icon: 'share alternate',
    key: 'sharing',
    label: "Sharing",
    items: [
      { icon: 'list', label: "Collections", testId: 'nav-collections', to: '/collections' },
      { icon: 'users', label: "Share Groups", testId: 'nav-groups', to: '/sharegroups' },
      { icon: 'share', label: "Shared with Me", testId: 'nav-shared-with-me', to: '/shared' },
      { icon: 'folder open', label: "Browse", testId: 'nav-browse', to: '/browse' },
    ],
  },
];

const LocalizedText = ({ source }) => {
  const { directionFor, languageFor, t } = useInterfaceLanguage();
  return (
    <span dir={directionFor(source)} lang={languageFor(source)}>
      {t(source)}
    </span>
  );
};

const NavigationIcon = ({ alert, alertTestId, name }) => {
  const { directionFor, languageFor, t } = useInterfaceLanguage();
  return (
    <span className="navigation-alert-icon">
      <Icon name={name} />
      {alert && (
        <span
          aria-label={t('New activity')}
          className="navigation-alert-dot"
          data-testid={alertTestId}
          dir={directionFor('New activity')}
          lang={languageFor('New activity')}
          role="status"
        />
      )}
    </span>
  );
};

const NavigationDropdown = ({ group }) => {
  const [open, setOpen] = React.useState(false);
  const triggerId = React.useId();
  const links = React.useRef([]);
  const pendingFocus = React.useRef(null);
  const returnFocus = React.useRef(false);
  React.useLayoutEffect(() => {
    if (!open && returnFocus.current) {
      document.getElementById(triggerId)?.focus();
      returnFocus.current = false;
    }
  }, [open, triggerId]);
  React.useEffect(() => {
    if (open && pendingFocus.current !== null) links.current[pendingFocus.current]?.focus();
    pendingFocus.current = null;
  }, [open]);
  const { directionFor, languageFor, t } = useInterfaceLanguage();
  return (
    <Popup
      className="navigation-dropdown-popup"
      closeOnEscape={false}
      on="click"
      onClose={() => setOpen(false)}
      onOpen={() => setOpen(true)}
      open={open}
      position="bottom left"
      trigger={(
        <Menu.Item
          aria-label={t(group.label)}
          aria-expanded={open}
          aria-controls={open ? `${triggerId}-links` : undefined}
          id={triggerId}
          className="navigation-dropdown-trigger"
          data-navigation-targets={group.items.map((item) => item.testId).join(' ')}
          data-testid={`nav-group-${group.key}`}
          dir={directionFor(group.label)}
          lang={languageFor(group.label)}
          onKeyDown={(event) => {
            if (event.key === 'Enter' || event.key === ' ') {
              event.preventDefault();
              pendingFocus.current = 0;
              setOpen((current) => !current);
            } else if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
              event.preventDefault();
              const index = event.key === 'ArrowDown' ? 0 : group.items.length - 1;
              if (open) links.current[index]?.focus();
              else {
                pendingFocus.current = index;
                setOpen(true);
              }
            } else if (event.key === 'Escape') {
              setOpen(false);
            }
          }}
          role="button"
          tabIndex={0}
        >
          <Icon name={group.icon} />
          <LocalizedText source={group.label} />
          <Icon name="dropdown" />
        </Menu.Item>
      )}
    >
      <Menu
        aria-label={t(group.label)}
        className="navigation-dropdown-menu"
        id={`${triggerId}-links`}
        role="group"
        onKeyDown={(event) => {
          const index = links.current.indexOf(event.target.closest('a'));
          if (event.key === 'Escape' || (event.key === 'Tab' && event.shiftKey && index === 0)) {
            event.preventDefault();
            returnFocus.current = true;
            setOpen(false);
            return;
          }
          const count = group.items.length;
          const next = {
            ArrowDown: (index + 1) % count,
            ArrowUp: (index + count - 1) % count,
            Home: 0,
            End: count - 1,
          }[event.key];
          if (typeof next === 'number') {
            event.preventDefault();
            links.current[next]?.focus();
          }
        }}
        vertical
      >
        {group.items.map((item, index) => (
          <NavLink ref={(link) => { links.current[index] = link; }} key={item.to} onClick={() => setOpen(false)} to={item.to}>
            <Menu.Item data-testid={item.testId} dir={directionFor(item.label)} lang={languageFor(item.label)}>
              <Icon name={item.icon} />
              <LocalizedText source={item.label} />
            </Menu.Item>
          </NavLink>
        ))}
      </Menu>
    </Popup>
  );
};

const PrimaryNavigation = ({ isAgent, navActivity, version }) => {
  const compact = useExperiencePreference('compactNavigation', false);
  const { directionFor, languageFor, t } = useInterfaceLanguage();
  return (
  <div className="navigation-primary">
    {version.isCanary && (
      <Menu.Item dir={directionFor('Canary')} lang={languageFor('Canary')}>
        <Icon color="yellow" name="flask" />
        <LocalizedText source="Canary" />
      </Menu.Item>
    )}
    {isAgent ? (
      <Menu.Item dir={directionFor('Agent Mode')} lang={languageFor('Agent Mode')}>
        <Icon name="detective" />
        <LocalizedText source="Agent Mode" />
      </Menu.Item>
    ) : (
      <>
        {!compact && (
          <NavLink aria-label={t('Overview')} to="/dashboard">
            <Menu.Item data-testid="nav-dashboard" dir={directionFor('Overview')} lang={languageFor('Overview')}>
              <Icon name="exchange" />
              <LocalizedText source="Overview" />
            </Menu.Item>
          </NavLink>
        )}
        <NavLink aria-label={t('Search')} to="/searches">
          <Menu.Item data-testid="nav-search" dir={directionFor('Search')} lang={languageFor('Search')}>
            <Icon name="search" />
            <LocalizedText source="Search" />
          </Menu.Item>
        </NavLink>
        {compact ? (
          <>
            <NavLink aria-label={t('Browse')} to="/browse">
              <Menu.Item data-testid="nav-browse" dir={directionFor('Browse')} lang={languageFor('Browse')}>
                <Icon name="folder open" />
                <LocalizedText source="Browse" />
              </Menu.Item>
            </NavLink>
            <NavigationDropdown group={transfers} />
          </>
        ) : (
          <>
            {transfers.items.map((item) => (
              <NavLink aria-label={t(item.label)} key={item.to} to={item.to}>
                <Menu.Item data-testid={item.testId} dir={directionFor(item.label)} lang={languageFor(item.label)}>
                  <Icon name={item.icon} />
                  <LocalizedText source={item.label} />
                </Menu.Item>
              </NavLink>
            ))}
          </>
        )}
        <NavLink aria-label={t('Messages')} to="/messages">
          <Menu.Item data-testid="nav-messages" dir={directionFor('Messages')} lang={languageFor('Messages')}>
            <NavigationIcon
              alert={navActivity.rooms || navActivity.chat}
              alertTestId={navActivity.chat ? 'nav-chat-alert' : 'nav-rooms-alert'}
              name="comments"
            />
            <LocalizedText source="Messages" />
          </Menu.Item>
        </NavLink>
        {compact ? (
          <NavLink aria-label={t('Settings')} to="/system/experience">
            <Menu.Item data-testid="nav-settings" dir={directionFor('Settings')} lang={languageFor('Settings')}>
              <Icon name="sliders horizontal" />
              <LocalizedText source="Settings" />
            </Menu.Item>
          </NavLink>
        ) : NAVIGATION_GROUPS.map((group) => (
          <NavigationDropdown group={group} key={group.key} />
        ))}
      </>
    )}
  </div>
  );
};

export default PrimaryNavigation;
