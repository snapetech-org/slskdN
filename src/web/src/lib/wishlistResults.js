import { filterResponse, parseFiltersFromString } from './searches';

// Match WishlistService's format alternatives and global exclusions, including
// the bitrate attached to each OR clause. Keep quoted terms intact.
export const parseWishlistFilters = (text = '') => {
  const clauses = [[]];
  const excluded = [];
  for (const term of text.match(/-?"[^"]+"|\S+/gu) || []) {
    if (term.toLowerCase() === 'or') clauses.push([]);
    else if (term.startsWith('-')) excluded.push(term);
    else clauses.at(-1).push(term);
  }

  const alternatives = clauses.filter((terms) => terms.length > 0);
  if (alternatives.length === 0) alternatives.push([]);
  return alternatives.map((terms) => parseFiltersFromString([...terms, ...excluded].join(' ')));
};

export const withoutIgnoredFolders = (response, rules) => {
  if (!rules.length) return response;
  const visible = (file) => {
    const path = file.filename.replaceAll('\\', '/');
    const directory = path.slice(0, Math.max(0, path.lastIndexOf('/'))).toLowerCase();
    return !rules.some((rule) => rule.username.toLowerCase() === response.username.toLowerCase()
      && rule.directory.toLowerCase() === directory);
  };
  const files = (response.files || []).filter(visible);
  const lockedFiles = (response.lockedFiles || []).filter(visible);
  return { ...response, files, fileCount: files.length, lockedFiles, lockedFileCount: lockedFiles.length };
};

export const visibleWishlistResponses = (responses, filter, rules) => {
  const alternatives = parseWishlistFilters(filter || '');
  return responses.map((response) => filterResponse({
    alternatives,
    response: { ...withoutIgnoredFolders(response, rules), lockedFiles: [], lockedFileCount: 0 },
  })).filter((response) => response.fileCount > 0);
};
