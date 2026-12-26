# M2 Config core

**Goal:** define a schema, publish values, undo, redo and restore through the API.

## Steps

- [ ] 1. [Schemas: Tuner.Schemas.Rules](../06-schemas/rules-library.md)
- [ ] 2. [Schemas: domain and storage](../06-schemas/domain-and-storage.md)
- [ ] 3. [Schemas: IValueValidator](../06-schemas/value-validator.md)
- [ ] 4. [Schemas: ISchemaService](../06-schemas/schema-service.md)
- [ ] 5. [ConfigStore: domain](../07-config-store/domain.md)
- [ ] 6. [ConfigStore: storage](../07-config-store/storage.md)
- [ ] 7. [ConfigStore: ports](../07-config-store/ports.md)
- [ ] 8. [ConfigStore: IConfigBlockService, writes](../07-config-store/block-service-write.md), sections 2.1 to 2.3
- [ ] 9. [ConfigStore: IConfigBlockService, history moves](../07-config-store/block-service-history.md)
- [ ] 10. [ConfigStore: IConfigBlockService, reads](../07-config-store/block-service-read.md)
- [ ] 11. [ConfigStore: environment seeder](../07-config-store/environment-seeder.md)
- [ ] 12. [ConfigStore: schema migration target](../07-config-store/schema-migration-target.md)
- [ ] 13. [Approvals: SubmitAsync](../11-approvals/change-service.md), "apply now" path only
- [ ] 14. Endpoints: [schemas](../06-schemas/endpoints.md), [config store](../07-config-store/endpoints.md)
- [ ] 15. [ConfigStore: retention job](../07-config-store/retention-job.md)

## Done when

- Invalid values come back with field-level errors
- Undo, redo and restore behave as in [the domain rules](../07-config-store/domain.md)
- A child environment shows inherited and overridden fields
- No plain secret exists in any table

