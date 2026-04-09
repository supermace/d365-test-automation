# D365 CE & Azure Integration — Test Automation Framework

> **Prepared by:** Bofor  
> **Reference customer:** To be defined  
> **Version:** 2.0 | April 2026

A production-ready test automation framework for **Microsoft Dynamics 365 Customer Engagement (D365 CE)** and connected Azure integration components. Designed for integration into Azure DevOps CI/CD pipelines.

---

## Architecture — Test Pyramid

```
┌─────────────────────────────────┐
│  Layer 3 · UI (critical only)   │  ~15% · Playwright + Robot Framework
├─────────────────────────────────┤
│  Layer 2 · API / Dataverse      │  ~50% · Dataverse Web API (regression core)
├─────────────────────────────────┤
│  Layer 1 · Unit / Domain        │  ~30% · .NET xUnit + FakeXrmEasy
└─────────────────────────────────┘
         Layer 4 · Pipeline / ALM  (Azure DevOps wraps all layers)
```

**Principle:** Test at the lowest possible layer. UI tests are reserved for critical user paths only.

---

## Repository Structure

```
bofor-d365-test-automation/
├── .azure/                          # Azure DevOps pipeline YAML
│   ├── azure-pipelines-ci.yml       # CI: build + unit tests on every PR
│   ├── azure-pipelines-release.yml  # Release: deploy → API → UI → promote
│   └── azure-pipelines-nightly.yml  # Nightly: full regression suite
│
├── src/
│   ├── Bofor.D365.UnitTests/        # Layer 1: xUnit + FakeXrmEasy
│   └── Bofor.D365.ApiTests/         # Layer 2: Dataverse Web API tests
│
├── d365-ui-tests/                   # Layer 3: Playwright (TypeScript)
├── robot-tests/                     # Layer 3: Robot Framework alternative
├── powerapps-test-engine/           # Layer 3: Power Apps Test Engine
├── scripts/                         # Utility scripts (cleanup, data gen)
└── docs/                            # Full documentation (Word .docx)
```

---

## Quick Start

### Prerequisites

- .NET 8 SDK
- Node.js 20+
- Python 3.11+
- Azure DevOps project with Power Platform Build Tools extension

### 1. Clone and restore

```bash
git clone https://github.com/supermace/bofor-d365-test-automation.git
cd bofor-d365-test-automation
dotnet restore src/
cd d365-ui-tests && npm ci
cd ../robot-tests && pip install -r requirements.txt
```

### 2. Configure environment

Copy the example env file and fill in your values:

```bash
cp d365-ui-tests/.env.example d365-ui-tests/.env.test
```

Set these variables (use Azure Key Vault in CI/CD — never commit real values):

| Variable | Description |
|---|---|
| `D365_URL` | e.g. `https://yourorg.crm4.dynamics.com` |
| `D365_TENANT_ID` | Azure AD tenant GUID |
| `D365_CLIENT_ID` | App Registration client ID |
| `D365_CLIENT_SECRET` | App Registration secret (Key Vault in CI) |
| `TEST_USER_EMAIL` | UI test service account email |
| `TEST_USER_PASSWORD` | UI test account password (Key Vault in CI) |

### 3. Run unit tests

```bash
dotnet test src/Bofor.D365.UnitTests --configuration Release
```

### 4. Run API regression tests

```bash
dotnet test src/Bofor.D365.ApiTests --configuration Release
```

### 5. Run UI smoke tests

```bash
# First-time: create authenticated session
cd d365-ui-tests
npx playwright test auth/setup.ts
# Then run smoke tests
npx playwright test --grep @smoke
```

---

## ⚠️ Licence

**FakeXrmEasy** (Layer 1): Uses the **RPL_1_5** licence for commercial use. The `NonCommercial` variant is **not permitted** for client delivery projects. See [FakeXrmEasy licensing](https://dynamicsvalue.github.io/fake-xrmeasy-docs/licensing/).

---

## ⚠️ GDPR & Healthcare Data

This framework is designed for use with **TO BE DEFINED** and other healthcare customers. All test data must be **synthetic**. Real patient data (names, henkilötunnus, diagnoses) must **never** appear in:
- Test scripts or data files
- Pipeline logs or artefacts
- Test result reports

See `docs/00_Overview_Strategy.docx` — Section 5 for full GDPR guidance.

---

## Documentation

Full documentation is in `docs/`:

| Document | Content |
|---|---|
| `00_Overview_Strategy.docx` | Architecture, GDPR governance, auth setup, effort estimates |
| `01_Unit_Domain_Testing.docx` | FakeXrmEasy setup, plugin tests, validation examples |
| `02_API_Dataverse_Testing.docx` | Dataverse Web API, Power Automate testing, rate limits |
| `03_UI_Testing.docx` | Playwright, MFA setup, Page Object Model, Robot Framework |
| `04_Pipeline_ALM.docx` | Azure DevOps YAML, agent pools, quality gates, GDPR logs |

---

## CI/CD Status

Pipeline templates are in `.azure/`. Connect them to your Azure DevOps project and configure service connections for each D365 environment.

---

*Bofor — Confidential*
