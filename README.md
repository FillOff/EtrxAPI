# Etrx

## Codeforces handle changes

The Codeforces loader uses `user.info?checkHistoricHandles=true` to resolve stored
and DL-provided handles to the current Codeforces account. It reconciles known
historic handles before importing the DL roster, regardless of whether DL has
already changed its nickname. The Core user GUID is preserved, historic
normalized handles are stored in `user_handle_aliases`, and verified duplicates
are merged in one database transaction.

Submission IDs and ranklist/problem-result IDs are preserved; existing linked
Auth accounts and Codeforces ranklist member handles are updated in place.
The loader does not guess identity from names, school, rating, or registration
time alone. Conflicting registration times or distinct existing DL IDs are
rejected for manual review. An unresolved new handle with a matching stored
registration timestamp is deferred rather than guessed.

### Rollout

1. Back up the target Core PostgreSQL database and verify the backup.
2. Build/deploy the Core API and Codeforces loader from the same revision.
   If deploying all services, use the corresponding updated IOI loader as well.
3. Stop loader workers during rollout. Start Core API first; its normal database
   initializer applies migration `20261230161500_AddUserHandleAliases`.
4. Start the loader(s) once Core API and the migration are ready. A normal
   Codeforces user sync resolves stored handles and reconciles confirmed aliases.
   Check its logs for conflicting identities; do not force-merge them.
5. Verify the users list and submission counts. Do not replace production data
   with the local development database. A schema downgrade alone cannot undo
   a merged ID; restore from a verified target DB backup if needed.

### Isolated integration test

Run the following against an empty or restored, disposable PostgreSQL database
whose name begins with `etrx_handle_test_`. Set the connection string in your
environment, not in Git.

```powershell
$env:ETRX_HANDLE_TEST_CONNECTION = "<disposable test DB connection string>"
dotnet run --project tests/HandleReconciliation.Smoke
```

The test applies migrations, verifies model/snapshot consistency, and checks
rename, merge, foreign-key preservation, account and ranklist references, alias
resolution, repeated synchronization, conflicts, and case-only changes.
