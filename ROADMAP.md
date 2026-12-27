# SOC Task Manager roadmap

These are proposed changes. The [README](README.md) describes the current workflow.

## 1. Make incident registration reliable

- [ ] Move the hostname prompt and record initialization outside the IP validation loop. Confirm that a valid IP and a skipped IP each lead to exactly one hostname prompt. Invalid input should repeat only the IP question.
- [ ] Verify that each new record persists `Status = New` and a UTC registration timestamp. Check the JSON directly because the console can display a fallback status.
- [ ] Reject blank and whitespace-only titles. Keep the description and deadline optional.
- [ ] Test older records without a status. Preserve their open or completed state after saving.

## 2. Automate the regression checks

- [ ] Add a test project that writes to a temporary directory. Never run tests against the user's working `tasks.json`.
- [ ] Cover the cases below and run the build and tests on pull requests with GitHub Actions.

| Case | Expected result |
| --- | --- |
| Create, save and reload | ID, source IP, hostname, timestamp and classification match the original record |
| Investigating → Resolved → Investigating | Open count changes from 1 to 0 to 1 for a single record |
| Mark a record FalsePositive | Record remains visible and counts as completed |
| Open records due yesterday, today and with no date | Exactly one record is overdue |
| Start with malformed JSON | The original file remains unchanged |
| Enter an unknown ID | No record changes |

## 3. Support longer investigations

- [ ] Add a chronological history with the previous status, new status, UTC timestamp and analyst note.
- [ ] Filter by status, severity, hostname and source IP. Preserve the original IDs in filtered results.
- [ ] Show counts by severity separately from handling priority.

## 4. Connect the lab

- [ ] Define a sample JSON import using synthetic output from security-log-analyzer. Document how each field maps to an incident.
- [ ] Preview imports and flag duplicates. Importing the same sample twice should leave the record count unchanged.
- [ ] Repeat the workflow with a sanitized Wazuh lab alert. Record the alert ID so an analyst can trace the incident back to its source.
