import { swarmActivity } from './swarmActivity';

it.each([
  [[], 0, false],
  [[0, 0], 0, false],
  [[0, 3, 2], 2, true],
  [[null, 1], undefined, true],
  [[undefined, 0], undefined, undefined],
  [[-1, 0.5, '2'], undefined, undefined],
])('counts only jobs with observed sources (%j)', (values, count, running) => {
  expect(swarmActivity(values.map((activeSources) => ({ activeSources })))).toEqual({ count, running });
});
