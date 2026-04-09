import { D365BasePage } from './D365BasePage';

export interface CaseData {
  title: string;
  priority: string;
  customer?: string;
  description?: string;
}

export class CaseFormPage extends D365BasePage {
  async navigateToNewCase() {
    await this.page.goto(
      `${process.env.D365_URL}/main.aspx?etn=incident&pagetype=entityrecord`
    );
    await this.waitForPageLoad();
  }

  async fillCaseDetails(data: CaseData) {
    await this.fillField('title', data.title);
    await this.selectOptionSet('prioritycode', data.priority);
    if (data.customer)    await this.setLookup('customerid', data.customer);
    if (data.description) await this.fillField('description', data.description);
  }

  async getRecordIdFromUrl(): Promise<string | null> {
    const url = this.page.url();
    return url.match(/id=([0-9a-f-]{36})/i)?.[1] ?? null;
  }
}
