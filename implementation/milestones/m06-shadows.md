# M6 Shadow configs

**Goal:** test a candidate on a share of instances, then commit it or roll it back.

## Steps

- [ ] 1. [Candidate versions in ConfigStore](../07-config-store/block-service-write.md), sections 2.4 and 2.5
- [ ] 2. [Domain and storage](../10-shadows/domain-and-storage.md)
- [ ] 3. [IShadowAssigner](../10-shadows/shadow-assigner.md)
- [ ] 4. [IShadowService](../10-shadows/shadow-service.md)
- [ ] 5. [Version pins for retention](../10-shadows/version-pins.md)
- [ ] 6. [Shadow mode in SubmitAsync](../11-approvals/change-service.md)
- [ ] 7. [Shadow step in delivery](../12-delivery/delivery-service.md)
- [ ] 8. [Endpoints](../10-shadows/endpoints.md)
- [ ] 9. [Shadow pages](../15-dashboard-app/shadow-pages.md)

## Done when

- Raising the percentage never removes an instance
- Lowering it moves a connected SDK back to live within 5 seconds
- Editing a covered block is refused while the shadow runs

