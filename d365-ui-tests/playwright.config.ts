import { defineConfig, devices } from '@playwright/test';
import * as dotenv from 'dotenv';
dotenv.config({ path: '.env.test' });

export default defineConfig({
  testDir: './tests',
  timeout: 120_000,           // D365 CE can be slow — allow 2 minutes per test
  expect: { timeout: 20_000 },
  retries: process.env.CI ? 2 : 0,   // Retry twice in CI to handle transient flakiness
  workers: 1,                 // Run sequentially — shared D365 TEST environment
  reporter: [
    ['html',  { outputFolder: 'playwright-report' }],
    ['junit', { outputFile: 'test-results/results.xml' }],
    ['list'],
  ],
  use: {
    baseURL: process.env.D365_URL,
    headless: true,
    screenshot: 'only-on-failure',
    video:      'retain-on-failure',
    trace:      'on-first-retry',
    storageState: 'auth/state.json', // Pre-authenticated session (see auth/setup.ts)
  },
  projects: [
    {
      name: 'setup',
      testMatch: /auth\/setup\.ts/,
      use: { storageState: undefined }, // Auth setup runs without existing state
    },
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
      dependencies: ['setup'],
    },
  ],
  globalSetup: './auth/setup.ts',
});
