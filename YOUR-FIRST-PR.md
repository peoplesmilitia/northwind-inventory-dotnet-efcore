# Your First Pull Request

This guide walks you through the Git workflow for this lab. Every code change enters the main branch through a Pull Request (PR) with at least one review.

## 1. Clone the Repository

```bash
git clone <repo-url>
cd <repo-folder>   # the folder git just created, named after your team's repo
```

## 2. Create a Branch for ONE Task

**A branch is for one task, not for your whole workflow.** Do not build all of Checkout on one
branch and merge it at the end. Split your workflow into small tasks. Each task gets its own branch
and its own pull request, and it is merged in a day or two.

Start every branch from an up-to-date `main`:

```bash
git checkout main
git pull
git checkout -b feature/checkout-transaction
```

Name the branch after the task. Use a type prefix, then lowercase words joined by hyphens:

| Task | Branch |
|------|--------|
| Checkout service: the transaction and its rollback | `feature/checkout-transaction` |
| Concurrency handling for stock updates | `feature/checkout-concurrency` |
| The Checkout page | `feature/checkout-page` |
| Tests for commit, rollback and conflict | `test/checkout-rollback` |

Why small branches: small pull requests are fast to review, your work reaches `main` early so
teammates build on it, and conflicts on shared tables and files stay small.

## 3. Make Your Changes

Work in your workflow's folder:
- Service: `src/NorthwindTraders.Web/Workflows/Checkout/Services/CheckoutService.cs`
- Page: `src/NorthwindTraders.Web/Workflows/Checkout/Pages/Checkout.razor`

On a task branch, change **only what this task needs**. Commit frequently with descriptive messages:
```bash
git add src/NorthwindTraders.Web/Workflows/Checkout/Services/CheckoutService.cs
git commit -m "feat: wrap checkout in a single transaction"
# Make your next change to the file, then stage and commit it
git add src/NorthwindTraders.Web/Workflows/Checkout/Services/CheckoutService.cs
git commit -m "feat: roll back and clear the tracker when checkout fails"
```

Concurrency, the page and the tests are **different tasks**, on their own branches after this one
is merged.

## 4. Push Your Branch

```bash
git push -u origin feature/checkout-transaction
```

## 5. Create a Pull Request

1. Go to the repository on GitHub
2. Click "Compare & pull request"
3. Write a description of **this task only**:
   - What this branch adds (for example: the checkout transaction and its rollback)
   - How to test it
4. Request a teammate's review

## 6. Review a Teammate's PR

When a teammate creates a PR:

1. Go to their PR on GitHub
2. Click the **Files changed** tab
3. Review their code -- look for:
   - **Transaction scope:** Are the correct operations wrapped together?
   - **Concurrency handling:** Is `DbUpdateConcurrencyException` caught and handled?
   - **BYSResult usage:** Does the service return proper success/failure results?
   - **Rollback behavior:** Does a failure path leave the database unchanged?
   - **Test coverage:** Are commit, rollback, and concurrency scenarios tested?
4. Leave at least one substantive comment about the transaction design
5. Click **"Review changes"** and select **Approve** (or **Request changes** if needed)

## 7. Merge After Review

After approval:
1. Click "Merge pull request" and keep "Create a merge commit" (the default). Do not choose "Squash and merge": it collapses your commits into one, and your commit history is part of your mark.
2. Delete the branch
3. Locally, switch back to `main`, run `git pull`, and go back to **Step 2** for your next task.
   Never keep working on a branch after it has been merged.

## Common Issues

### Merge Conflicts
If your branch conflicts with main:
```bash
git fetch origin
git merge origin/main
# Resolve conflicts, then commit
```

### CI Failing
Check the GitHub Actions tab. Common causes:
- Build errors (missing using statements, wrong namespaces)
- Test failures (your implementation does not match the expected behavior)
- Most tests stay red until the lab is finished, so a red check does not stop you requesting review. Reviewers judge the code, not the checkmark (see `README.md`)

### Concurrency Conflicts in Shared Tables
Multiple workflows access the Products table. Coordinate with teammates:
- Use different products in your test data
- Expect `DbUpdateConcurrencyException` when modifying shared rows
- This is realistic and expected behavior in OLTP systems
