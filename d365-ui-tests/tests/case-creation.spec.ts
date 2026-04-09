import { test, expect } from '@playwright/test';
import { CaseFormPage } from '../pages/CaseFormPage';
import { D365DialogHandler } from '../helpers/D365DialogHandler';

/**
 * Critical path: Case creation
 * Tags: @smoke @P1
 *
 * GDPR note: Test data uses synthetic values only ([TEST] prefix).
 * Records should be deleted after the test via Dataverse API cleanup.
 */
test.describe('Case creation — critical path @smoke @P1', () => {

  test('User can create a high-priority case and it is saved correctly', async ({ page }) => {
    const casePage = new CaseFormPage(page);

    await casePage.navigateToNewCase();
    await D365DialogHandler.dismissBPFDialog(page);

    await casePage.fillCaseDetails({
      title:    '[TEST] Critical UI smoke case',
      priority: 'High',
    });
    await casePage.saveRecord();
    await D365DialogHandler.handleDuplicateWarning(page, 'save');

    // Verify saved successfully (URL contains record ID)
    const recordId = await casePage.getRecordIdFromUrl();
    expect(recordId, 'Record ID should be present in URL after save').toBeTruthy();

    // Verify title persisted
    await expect(page.locator('[data-id="title.fieldControl-text-box-text"]'))
      .toHaveValue('[TEST] Critical UI smoke case');
  });

  test('Saving case without title shows validation error @P1', async ({ page }) => {
    const casePage = new CaseFormPage(page);
    await casePage.navigateToNewCase();
    await D365DialogHandler.dismissBPFDialog(page);
    await casePage.saveRecord();

    const message = await casePage.getNotificationText();
    expect(message.toLowerCase()).toContain('required');
  });
});
