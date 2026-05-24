# WillCreate

WillCreate is an ASP.NET Core MVC prototype for a mobile banking experience with a built-in **DeathSwitch** feature. The app demonstrates how an account holder could protect loved ones by assigning beneficiaries, recording verification information, monitoring release signals, and preparing a controlled release of money left in a bank account.

The project is designed as a local demo. It uses seeded data, local SQLite storage, and prototype identity screens to show the intended user journey without connecting to real banking, identity, biometric, or government systems.

## Key Features

- Mobile-first banking dashboard with account balance, recent activity, and DeathSwitch access.
- DeathSwitch dashboard with weighted release signals and escalation thresholds.
- Beneficiary management for bank-account money allocation.
- Short add-beneficiary form with identity, contact, bank, account type, and account number fields.
- Beneficiary-side demo view for release readiness and liveness signal demonstration.
- Local document upload flow for BI-1663-style supporting documents.
- Prototype identity flow using SA ID number, face scan placeholder, and fingerprint placeholder.
- SQLite-backed local persistence for settings, signals, uploaded documents, and beneficiaries.

## Demo Flows

### Account Holder Side

1. Open the home dashboard.
2. Select **Open DeathSwitch**.
3. Review release probability, live signals, thresholds, documents, and beneficiaries.
4. Verify identity before adding a beneficiary.
5. Add beneficiary details, including allocation and bank account information.

### Beneficiary Side

1. Use the **Beneficiary demo** navigation button.
2. View the DeathSwitch release status from a beneficiary perspective.
3. Demo liveness-related signals from the beneficiary-side screen.
4. Review beneficiary allocations in a read-only format.

## DeathSwitch Signal Model

The demo calculates a probability score from local weighted signals:

| Signal | Weight |
| --- | ---: |
| Hospital discharge code | 40 |
| BI-1663 portal document | 30 |
| Next of kin report | 15 |
| Liveness ping | 10 |
| Network presence | 5 |

Release thresholds:

| Threshold | Action |
| ---: | --- |
| 40% | Alert beneficiaries and soft-freeze large transfers |
| 70% | Release emergency money from the bank account |
| 85% | Begin full bank-account money distribution |

## Tech Stack

- ASP.NET Core MVC
- .NET 9
- Razor views
- Bootstrap and Bootstrap Icons
- SQLite via `Microsoft.Data.Sqlite.Core`
- Local file storage under `App_Data/uploads`

## Project Structure

```text
Controllers/
  DeathSwitchController.cs
  HomeController.cs
  LovedOnesController.cs

Data/
  DeathSwitchRepository.cs

Models/
  DashboardViewModel.cs
  DeathSwitchViewModel.cs
  MoneyBeneficiaryViewModel.cs
  BeneficiariesViewModel.cs
  UploadedDocumentViewModel.cs
  VerifyIdentityViewModel.cs

Views/
  DeathSwitch/
  Home/
  LovedOnes/
  Shared/

wwwroot/
  css/
  js/
  lib/
```

## Getting Started

### Prerequisites

- .NET 9 SDK or newer
- Windows, macOS, or Linux with a supported .NET runtime

### Run Locally

From the project root:

```powershell
dotnet restore
dotnet run
```

Then open:

```text
http://localhost:5173
```

If the default port is already in use:

```powershell
dotnet run --urls http://localhost:5127
```

## Local Data

The app creates and uses local demo data in:

```text
App_Data/willcreate.db
App_Data/uploads/
```

The SQLite database stores:

- Account holder settings
- DeathSwitch signal confirmations
- Uploaded document metadata
- Beneficiary details and allocation percentages

Uploaded documents are stored locally and are not sent to any external service.

## Prototype Notes

This project is not production banking software. The identity, biometric, liveness, document, and death-confirmation flows are demo placeholders only.

Current limitations:

- No real authentication or authorization.
- No real bank account integration.
- No real biometric capture or verification.
- No external BI-1663, hospital, or government verification API.
- Uploaded documents are stored locally.
- Demo records are seeded for presentation purposes.

## Suggested Next Steps

- Add real authentication and role separation for account holders, beneficiaries, and bank staff.
- Integrate with verified identity and biometric providers.
- Add audit logs for beneficiary changes and signal updates.
- Add secure document scanning and review workflows.
- Add legal approval states before any release action.
- Replace local demo signal buttons with trusted external integrations.

## Presentation Asset

A PowerPoint presentation for the app is included in the workspace:

```text
WillCreate_App_Presentation.pptx
```

It summarizes the app concept, user journeys, signal model, architecture, and demo script.

Collaborator 1: Ismael
Collaborator 2: Luyanda Shezi
Collaborator 3: Edwin Van zyl

Overall Code Contributor: Ismael Dlamini

