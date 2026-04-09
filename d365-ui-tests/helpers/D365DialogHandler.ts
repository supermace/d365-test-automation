import { Page } from '@playwright/test';

/**
 * Handles common D365 CE dialogs that can interrupt test flows.
 * Call these helpers defensively when navigating or saving in D365.
 */
export class D365DialogHandler {

  static async dismissUnsavedChanges(page: Page): Promise<void> {
    const btn = page.locator('[data-id="msdyn_onDiscard"], [aria-label="Discard"]');
    if (await btn.isVisible({ timeout: 3_000 }).catch(() => false)) {
      await btn.click();
    }
  }

  static async handleDuplicateWarning(
    page: Page,
    action: 'save' | 'cancel' = 'save'
  ): Promise<void> {
    const dialog = page.locator('[data-id="DuplicateDetectionDialog"]');
    if (await dialog.isVisible({ timeout: 5_000 }).catch(() => false)) {
      const btn = action === 'save'
        ? dialog.locator('[data-id="ok_id"]')
        : dialog.locator('[data-id="cancel_id"]');
      await btn.click();
    }
  }

  static async dismissBPFDialog(page: Page): Promise<void> {
    const dialog = page.locator('[data-id="BPFSwitcherDialog"]');
    if (await dialog.isVisible({ timeout: 3_000 }).catch(() => false)) {
      await dialog.locator('button').first().click();
    }
  }
}
