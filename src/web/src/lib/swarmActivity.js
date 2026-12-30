// A queued job has no active sources. An incomplete response can prove some
// activity without giving an accurate total.
export const swarmActivity = (jobs) => {
  if (!Array.isArray(jobs)) return {};
  let active = 0;
  let complete = true;
  for (const job of jobs) {
    const count = job?.activeSources;
    if (!Number.isSafeInteger(count) || count < 0) complete = false;
    else if (count > 0) active += 1;
  }
  return {
    count: complete ? active : undefined,
    running: active > 0 || (complete ? false : undefined),
  };
};
