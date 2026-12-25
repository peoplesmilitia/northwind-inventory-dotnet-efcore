# NorthwindTraders — Team 1 The Rogues

A collaborative OLTP e-commerce and inventory management application built with .NET and Entity Framework Core. The solution is organized around five core transactional workflows backed by SQLite and automated test suites.

## Screenshots

### Home & Workflows Overview
Landing page displaying NorthwindTraders database statistics, sidebar navigation, and the status of all OLTP workflows.

<p align="center">
  <img src="screenshots/Home_Dashboard.png" alt="NorthwindTraders Home Dashboard" width="800" />
</p>

### Receive Shipment Workflow *(My Contribution)*
Record a supplier shipment—creating the shipment header, shipment lines, and incrementing product inventory—within a single database transaction.

<p align="center">
  <img src="screenshots/Receive_Shipment.png" alt="NorthwindTraders Receive Shipment Form" width="800" />
</p>

### Receive Shipment Data *(My Contribution)*
Query and verify persisted shipment lines for a given product directly from the database.

<p align="center">
  <img src="screenshots/Receive_Shipment_Data_v2.png" alt="NorthwindTraders Receive Shipment Data" width="800" />
</p>

## Workflows
| Workflow | Folder | Description |
| :--- | :--- | :--- |
| **Receive Shipment** *(My Contribution)* | `Workflows/ReceiveShipment/` | Processes incoming inventory shipments and updates stock levels |
| **Checkout** | `Workflows/Checkout/` | Handles order checkout transactions and rollback behavior |
| **Return / Refund** | `Workflows/ReturnRefund/` | Manages customer returns and refund processing |
| **Amend Order** | `Workflows/AmendOrder/` | Supports modifications to existing orders |
| **Pay Order** | `Workflows/PayOrder/` | Processes order payments |

## My Contributions
- Implemented the **Receive Shipment** workflow (`Workflows/ReceiveShipment/`) end-to-end using Entity Framework Core transactions.
- Wrote unit and integration tests for shipment receiving in `tests/NorthwindTraders.StudentTests/`.
- Collaborated using a short-lived branch-per-task workflow (`feature/`, `test/`, `fix/`, `refactor/`, `docs/`), pull request reviews, and GitHub Actions CI.

## Team & Collaboration
Built collaboratively by **Team 1 The Rogues** using a short-lived branch-per-task workflow (`feature/`, `test/`, `docs/`, `refactor/`, `fix/`), small peer-reviewed pull requests, and GitHub Actions CI. The team finished two days ahead of the December 10 deadline.

| Team Member | Workflow | Folder |
| :--- | :--- | :--- |
| **Aviral** *(Me)* | **Receive Shipment** | `Workflows/ReceiveShipment/` |
| Adam | Checkout | `Workflows/Checkout/` |
| Sukhman | Return/Refund | `Workflows/ReturnRefund/` |
| Aidan | Pay Order | `Workflows/PayOrder/` |
| — | Amend Order | `Workflows/AmendOrder/` |

## Setup
1. Clone the repository:
   ```bash
   git clone <repo-url>
   ```
2. Open `NorthwindTraders.sln` in Visual Studio and press **Start**.

The SQLite database is created automatically on first run with seed data (30 products, 10 customers, and 15 orders).

## Running Tests
Open **Test Explorer** in Visual Studio (`Test > Test Explorer`, or `Ctrl+E, T`). The solution includes two test projects:
- **`NorthwindTraders.Tests`** — Integration and specification tests organized by workflow.
- **`NorthwindTraders.StudentTests`** — Team-authored unit and edge-case tests.

To run all tests across both projects, select **Run All Tests** (`Ctrl+R, A`) in Test Explorer. GitHub Actions CI automatically runs the full test suite on every push and pull request.

## Retrospective

### What went well
- **Communication:** The team stayed aligned throughout development and hit the internal deadline two days early.
- **Pull request workflow:** Used a one-branch-per-task workflow (`feature/`, `test/`, `docs/`, `refactor/`, `fix/`), keeping PRs small and fast to review and merge.
- **Code review:** Provided thorough, constructive reviews—for example, PR #14 received two reviews catching a UI alignment update.

### What to improve
- **Git identity:** Configure `git config --global user.name` and `user.email` to match GitHub accounts from the start so commits stay attributed to a single author.