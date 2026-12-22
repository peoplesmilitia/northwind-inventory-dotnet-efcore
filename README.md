# NorthwindTraders

A collaborative OLTP e-commerce and inventory management application built with .NET and Entity Framework Core. The solution is organized around five core transactional workflows backed by SQLite and automated test suites.

## Workflows
| Workflow | Folder | Description |
| :--- | :--- | :--- |
| **Receive Shipment** *(My Contribution)* | `Workflows/ReceiveShipment/` | Processes incoming inventory shipments and updates stock levels |
| **Checkout** | `Workflows/Checkout/` | Handles order checkout transactions and rollback behavior |
| **Return / Refund** | `Workflows/ReturnRefund/` | Manages customer returns and refund processing |
| **Amend Order** | `Workflows/AmendOrder/` | Supports modifications to existing orders |
| **Pay Order** | `Workflows/PayOrder/` | Processes order payments |

## My Contributions
* Implemented the **Receive Shipment** workflow (`Workflows/ReceiveShipment/`) end-to-end using Entity Framework Core transactions.
* Wrote unit and integration tests for shipment receiving in `tests/NorthwindTraders.StudentTests/`.
* Collaborated using a short-lived branch-per-task workflow (`feature/`, `test/`, `fix/`, `refactor/`, `docs/`), pull request reviews, and GitHub Actions CI.

## Setup
1. Clone the repository:
   ```bash
   git clone <repo-url>
   ```
2. Open `NorthwindTraders.sln` in Visual Studio and press **Start**.

The SQLite database is created automatically on first run with seed data (30 products, 10 customers, and 15 orders).

## Running Tests
Open **Test Explorer** in Visual Studio (`Test > Test Explorer`, or `Ctrl+E, T`). The solution includes two test projects:
* **`NorthwindTraders.Tests`** — Integration and specification tests organized by workflow.
* **`NorthwindTraders.StudentTests`** — Team-authored unit and edge-case tests.

To run all tests across both projects, select **Run All Tests** (`Ctrl+R, A`) in Test Explorer. GitHub Actions CI automatically runs the full test suite on every push and pull request.
