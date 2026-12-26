# M5 Approvals

**Goal:** protected environments need a second person, with break glass for emergencies.

## Steps

- [ ] 1. [Domain and storage](../11-approvals/domain-and-storage.md)
- [ ] 2. [IChangeService: request path of SubmitAsync](../11-approvals/change-service.md)
- [ ] 3. [IChangeService: reviews](../11-approvals/review-methods.md)
- [ ] 4. [OutOfDateMarker](../11-approvals/out-of-date-marker.md)
- [ ] 5. [Endpoints](../11-approvals/endpoints.md)
- [ ] 6. [Dashboard consumers](../14-dashboard-server/consumers.md): review queue and break-glass alert
- [ ] 7. [Review pages](../15-dashboard-app/review-queue.md)

## Done when

- An author can't approve their own request, not even as Admin
- A request goes out of date when live changes, and can be approved after a rebase
- A token write on a protected environment returns 202 with the request id

