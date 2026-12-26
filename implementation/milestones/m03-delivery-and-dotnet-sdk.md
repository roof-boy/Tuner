# M3 Delivery and the .NET SDK

**Goal:** the first version you can use for real. A .NET service binds options from Tuner and sees changes within 5 seconds.

## Steps

- [ ] 1. [Tokens: domain and storage](../05-tokens/domain-and-storage.md)
- [ ] 2. [Tokens: ITokenService](../05-tokens/token-service.md)
- [ ] 3. [Tokens: ITokenAuthenticator](../05-tokens/token-authenticator.md)
- [ ] 4. [Tokens: endpoints](../05-tokens/endpoints.md)
- [ ] 5. [Secrets: ISecretResolver](../02-secrets/secret-resolver.md), stored secrets only
- [ ] 6. [Delivery: effective version](../12-delivery/effective-version.md)
- [ ] 7. [Delivery: storage and cache](../12-delivery/storage-and-cache.md)
- [ ] 8. [Delivery: IInstanceDirectory](../12-delivery/instance-directory.md)
- [ ] 9. [Delivery: IDeliveryService](../12-delivery/delivery-service.md)
- [ ] 10. [Delivery: CacheInvalidator](../12-delivery/cache-invalidator.md)
- [ ] 11. [Delivery: ILiveChannel](../12-delivery/live-channel.md)
- [ ] 12. [Delivery: endpoints](../12-delivery/endpoints.md)
- [ ] 13. [SDK protocol](../16-sdks/protocol.md)
- [ ] 14. [.NET SDK: Tuner.Client](../16-sdks/dotnet-client.md)
- [ ] 15. [.NET SDK: configuration provider](../16-sdks/dotnet-configuration.md)
- [ ] 16. [Conformance suite](../16-sdks/conformance.md) with the .NET runner
- [ ] 17. [Docker Compose](../17-operations/compose.md)

## Done when

- A sample app's `IOptionsMonitor<T>` updates after a publish and after an undo
- The sample app starts from its disk cache while Tuner is stopped
- All conformance scenarios pass for .NET

