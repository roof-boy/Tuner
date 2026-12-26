# ScheduledFetchJob

Runs every 5 seconds in the `worker` role.

# 1. Behaviour

- Should claim due definitions with `FOR UPDATE SKIP LOCKED`, so workers share the load. Unlike other jobs, it needs no lease.
- Should set `NextRunAt` when claiming, so a crash doesn't repeat the run at once.
- Should run up to 8 fetches at a time, calling `FetchAndStoreAsync`.
- Should add up to 10% random delay to intervals, so sources aren't all hit together.
- After a long stop, should run each source once, not once per missed time.
- Cron is in UTC. The dashboard should say so.

# 2. Tests

- With a fake clock: interval, cron, and catching up after a stop

