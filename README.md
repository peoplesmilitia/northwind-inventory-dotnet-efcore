# NorthwindTraders — Team 1 The Rogues

> **Everything you need for this lab is in Brightspace.**
>
> This repo is your team's working copy — the code, not the assignment. The full
> instructions, the rubric you'll be marked against, the submission dropbox, and the
> peer-evaluation form are all in Brightspace under **Assessments → Lab 3 — Team OLTP E-Commerce**.
>
> There are no links here on purpose. Brightspace gives every section its own addresses,
> so a link saved in this repo would be wrong for most classes. Navigate from your own
> course.

## Setup

1. Clone: `git clone <repo-url>`
2. Open `NorthwindTraders.sln` in Visual Studio, press Start

The SQLite database is created automatically on first run with seed data (30 products, 10 customers, 15 orders).

## Team Members

| Student | Workflow | Folder |
|---------|----------|--------|
| Adam | Checkout | `Workflows/Checkout/` |
| Sukhman | Return/Refund | `Workflows/ReturnRefund/` |
| Aviral | Receive Shipment | `Workflows/ReceiveShipment/` |
| [Name] | Amend Order | `Workflows/AmendOrder/` |
| Aidan | Pay Order | `Workflows/PayOrder/` |

Your workflow is yours for the whole lab. Your **branches are not**: make one short branch per task (`feature/checkout-transaction`, `test/checkout-rollback`), merge it through a pull request, delete it, and branch again from an updated `main`. See *YOUR-FIRST-PR.md*, Step 2.

## Running Tests

Use **Test Explorer** in Visual Studio (`Test > Test Explorer`, or `Ctrl+E, T`). It shows two
test projects:

- `NorthwindTraders.Tests` -- the instructor tests you can see, one folder per workflow. They count
  toward rubric row A3; hidden tests you cannot run score row A1. Do not edit them. To run only the tests for your workflow, right-click your workflow's
  namespace (for example `NorthwindTraders.Tests.Checkout`) and choose **Run**.
- `NorthwindTraders.StudentTests` -- the tests you write. Right-click the project and choose
  **Run Tests** to run only these.

To run every test in both projects, choose **Run All Tests** (`Ctrl+R, A`) at the top of Test Explorer.

Debugging a failing test is the fastest way to understand what it expects: set a breakpoint in
your workflow's service method, then right-click the test and choose **Debug**.

### What CI is telling you

Every push and every pull request runs these same tests on GitHub, under the **Actions** tab.

**Your repo will be red until you finish the lab. That is expected — the starter is not
broken.** The instructor tests in `tests/NorthwindTraders.Tests/` describe the *finished* behaviour, so
they fail until the code behind them exists. A few may pass from your very first commit;
those cover code you were given, not code you wrote.

Turning those tests green **is** the assignment. Watch the failure count fall as you land
features — it is the most honest progress bar you have, and green means done.

Two things follow from that:

- **Do not expect green checks on a pull request.** They will be red for most of the lab.
  Review each other's work on what the code does, not on the checkmark.
- **Never edit `tests/NorthwindTraders.Tests/` to make CI pass.** You are marked against those tests as
  they shipped, so a weakened copy changes nothing except your grade. Your own tests belong
  in `tests/NorthwindTraders.StudentTests/`, and writing them well is worth marks.


## Retrospective

### What went well

- **Communication:**
  - The team communicated well throughout the lab, and everyone finished their work on time
  - Team agreed upon deadline of Dec10 which was defeated 2 days early.
    
- **Pull request workflow:**
  - We followed the one-branch-per-task workflow (`feature/`, `test/`, `docs/`, `refactor/`, `fix/`) and merged everything. PRs were small, so they were quick to review and merge
- **Code review:**
  - Review feedback was helpful and encouraging, and it led to real
  - Comprehensive reviews were provided. Example PR #14, have two reviews, where a member requested to change the ui to match it to spec.
### What to improve

- **Git identity:** Adam (Me) and Sukhman show up under two different names in the commit history. Next time, everyone should set at the start `git config --global user.name` and `user.email` to match their GitHub account
