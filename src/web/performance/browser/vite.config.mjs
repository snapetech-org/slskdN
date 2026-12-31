// Standalone synthetic fixtures. Never include these pages in the shipping build.
import config from '../../vite.config.mjs';

export default {
  ...config,
  build: {
    ...config.build,
    outDir: 'build-browser-check',
    rollupOptions: { ...config.build.rollupOptions, input: 'performance/browser/index.html' },
  },
};
