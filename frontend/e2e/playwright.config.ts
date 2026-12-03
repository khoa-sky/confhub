import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './',
  fullyParallel: false,
  workers: 1,
  reporter: [['list'], ['html', { open: 'never', outputFolder: '../playwright-report' }]],
  use: {
    browserName: 'chromium',
    headless: true,
    actionTimeout: 15000,
    baseURL: 'http://localhost:8080',
    trace: 'retain-on-failure',
  },
});