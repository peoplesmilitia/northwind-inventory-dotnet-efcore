# Contributing & Pull Request Workflow

This guide walks through the Git workflow for this repository. Every code change enters the `main` branch through a Pull Request (PR) with at least one review.

## 1. Clone the Repository

```bash
git clone <repo-url>
cd <repo-folder>
```

## 2. Create a Branch for One Task

Each branch should cover a single task rather than an entire workflow. Start every branch from an up-to-date `main`:

```bash
git checkout main
git pull
git checkout -b feature/checkout-transaction
```

Name the branch after the task using a type prefix and lowercase hyphenated words:

| Task | Branch |
| :--- | :--- |
| Checkout service: the transaction and its rollback | `feature/checkout-transaction` |
| Concurrency handling for stock updates | `feature/checkout-concurrency` |
| The Checkout page | `feature/checkout-page` |
| Tests for commit, rollback, and conflict | `test/checkout-rollback` |

Keeping branches small makes pull requests faster to review, gets work merged into `main` earlier, and reduces merge conflicts on shared tables and files.

## 3. Make Your Changes

Work in your workflow's folder, for example:
* Service: `src/NorthwindTraders.Web/Workflows/Checkout/Services/CheckoutService.cs`
* Page: `src/NorthwindTraders.Web/Workflows/Checkout/Pages/Checkout.razor`

Change only what the task needs and commit frequently with descriptive messages:

```bash
git add src/NorthwindTraders.Web/Workflows/Checkout/Services/CheckoutService.cs
git commit -m "feat: wrap checkout in a single transaction"
git add src/NorthwindTraders.Web/Workflows/Checkout/Services/CheckoutService.cs
git commit -m "feat: roll back and clear the tracker when checkout fails"
```

Keep concurrency handling, UI pages, and tests on their own separate branches after the service change is merged.

## 4. Push Your Branch

```bash
git push -u origin feature/checkout-transaction
```

## 5. Create a Pull Request

1. Go to the repository on GitHub.
2. Click **Compare & pull request**.
3. Write a concise description covering:
   * What this branch adds (e.g., the checkout transaction and its rollback)
   * How to test it
4. Request a teammate's review.

## 6. Review a Teammate's PR

When reviewing a pull request:

1. Open the PR on GitHub and go to the **Files changed** tab.
2. Check for:
   * **Transaction scope:** Are the right operations wrapped together?
   * **Concurrency handling:** Is `DbUpdateConcurrencyException` caught and handled?
   * **BYSResult usage:** Does the service return proper success/failure results?
   * **Rollback behavior:** Does a failure path leave the database unchanged?
   * **Test coverage:** Are commit, rollback, and concurrency scenarios tested?
3. Leave substantive feedback on the transaction design.
4. Click **Review changes** and select **Approve** (or **Request changes** if updates are needed).

## 7. Merge After Review

1. Click **Merge pull request** and keep **Create a merge commit** (the default) to preserve commit history.
2. Delete the merged branch.
3. Locally, switch back to `main`, run `git pull`, and return to **Step 2** for the next task.

## Common Issues

### Merge Conflicts
If your branch conflicts with `main`:

```bash
git fetch origin
git merge origin/main
```

Resolve any conflicts, then commit the merge.

### CI Failing
Check the **Actions** tab on GitHub for details. Common causes include:
* Build errors (missing `using` statements, wrong namespaces)
* Test failures where the implementation does not yet match the expected behavior

### Concurrency Conflicts in Shared Tables
Multiple workflows access the `Products` table:
* Use different products in your test data where possible
* Expect `DbUpdateConcurrencyException` when modifying shared rows
