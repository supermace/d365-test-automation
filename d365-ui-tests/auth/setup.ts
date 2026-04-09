/**
 * auth/setup.ts — Pre-authentication script for D365 CE UI tests.
 *
 * Run once before the test suite to create a saved browser session.
 * The session is stored in auth/state.json (gitignored — never commit).
 *
 * PREREQUISITES:
 *   - Test account must have Conditional Access MFA exclusion configured.
 *   - See docs/03_UI_Testing.docx section 2.3 for Conditional Access setup.
 *   - Account must NOT have access to environments containing real patient data.
 */

import { chromium, FullConfig } from '@playwright/test';
import * as dotenv from 'dotenv';
import * as fs from 'fs';
import * as path from 'path';
dotenv.config({ path: '.env.test' });

async function globalSetup(_config: FullConfig) {
  const browser = await chromium.launch();
  const page    = await browser.newPage();

  console.log('[Auth Setup] Navigating to D365 CE...');
  await page.goto(process.env.D365_URL!);

  // Azure AD login
  await page.waitForSelector('[type=email]', { timeout: 30_000 });
  await page.fill('[type=email]', process.env.TEST_USER_EMAIL!);
  await page.click('[type=submit]');

  await page.waitForSelector('[type=password]', { timeout: 15_000 });
  await page.fill('[type=password]', process.env.TEST_USER_PASSWORD!);
  await page.click('[type=submit]');

  // Handle "Stay signed in?" prompt if present
  const staySignedIn = page.locator('#idBtn_Back'); // "No" button
  if (await staySignedIn.isVisible({ timeout: 5_000 }).catch(() => false)) {
    await staySignedIn.click();
  }

  // Wait for D365 UCI shell to load
  await page.waitForSelector('[data-id="entity-header-content"], .ms-nav-title', {
    timeout: 60_000,
  });
  console.log('[Auth Setup] D365 CE loaded successfully.');

  // Ensure auth directory exists
  const authDir = path.join(__dirname);
  if (!fs.existsSync(authDir)) fs.mkdirSync(authDir, { recursive: true });

  // Save authenticated session state
  await page.context().storageState({ path: path.join(authDir, 'state.json') });
  console.log('[Auth Setup] Session saved to auth/state.json');

  await browser.close();
}

export default globalSetup;
