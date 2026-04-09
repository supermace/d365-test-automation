import { Page } from '@playwright/test';

/**
 * Base class for all D365 CE Page Objects.
 * Provides stable helper methods using data-id selectors (Microsoft standard).
 *
 * Selector stability note: Microsoft updates the UCI regularly.
 * After each release wave, run the smoke suite and update any broken selectors here.
 */
export class D365BasePage {
  readonly page: Page;

  constructor(page: Page) {
    this.page = page;
  }

  async waitForPageLoad() {
    await this.page.waitForLoadState('networkidle');
    await this.page.waitForSelector('[data-id="entity-header-content"]', { timeout: 30_000 });
  }

  async fillField(fieldName: string, value: string) {
    const selector = `[data-id='${fieldName}.fieldControl-text-box-text']`;
    await this.page.waitForSelector(selector, { timeout: 10_000 });
    await this.page.fill(selector, value);
  }

  async selectOptionSet(fieldName: string, optionLabel: string) {
    await this.page
      .locator(`[data-id='${fieldName}.fieldControl-option-set-select']`)
      .selectOption({ label: optionLabel });
  }

  async setLookup(fieldName: string, searchText: string) {
    const inputSelector = `[data-id='${fieldName}.fieldControl-LookupResultsDropdown_${fieldName}_textInputBox_with_filter_new']`;
    await this.page.fill(inputSelector, searchText);
    await this.page.locator('.ms-BasePicker-item').first().waitFor({ state: 'visible', timeout: 10_000 });
    await this.page.locator('.ms-BasePicker-item').first().click();
  }

  async saveRecord() {
    await this.page.click('[aria-label="Save"], [data-id="editForm_headerButton_SaveAndClose"]');
    await this.waitForPageLoad();
  }

  async getNotificationText(): Promise<string> {
    const notification = this.page.locator('[data-id="notificationWrapper"]');
    await notification.waitFor({ state: 'visible', timeout: 10_000 });
    return notification.innerText();
  }
}
