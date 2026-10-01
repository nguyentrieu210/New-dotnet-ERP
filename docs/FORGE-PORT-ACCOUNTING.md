# Forge accounting port: first domain slice

Source repository: nguyentrieu210/forge, commit b702376ff8b2d4dfe0a53dc2759b71e9df3c99ab.
Source contract: server/docs/spec/business-rules/erp/journal-entry.md.

## Implemented in C#

- Draft entries may be edited; posting validates balance before changing state.
- Posted and reversed entries reject line edits.
- Cancellation is represented by a new posted entry with debit and credit exchanged and a link to the original entry.
- Original lines remain unchanged. A second reversal of the original is rejected.
- Failed posting/reversal does not mutate the original state or emit events.
- Posting and reversal emit domain events.
- Currency is required on both sides of every line; this core supports one currency per entry.

This translates selected business invariants into the existing Domain layer. There is no Worker, D1, WinForms or Forge runtime dependency.

## Limits and next implementation sequence

This is an in-memory domain aggregate, not an operational ledger or complete ERP migration.
Domain events are not yet a durable outbox. An application transaction must save the original, reversal, ledger rows and outbox atomically before exposing cancellation through an API.

1. Company/tenant and actor ownership; account/party validity; period locks and monetary precision policy.
2. Application posting/reversal commands with command IDs and optimistic concurrency.
3. PostgreSQL mappings, append-only GL rows, transactional outbox and migration/reconciliation.
4. Authorized API endpoints and integration tests against PostgreSQL.
5. Inventory ledger, Sales/Purchasing and Manufacturing slices.

Multi-currency, exchange-rate differences, fiscal policy and upstream parity fixtures remain out of scope for this slice. Do not claim full Forge parity or import production data from these domain methods.
