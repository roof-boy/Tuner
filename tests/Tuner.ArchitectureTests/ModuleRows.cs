namespace Tuner.ArchitectureTests;

/// <summary>The rows of conventions.md, section 3. A module calls only modules with a lower number.</summary>
internal static class ModuleRows
{
    public static IReadOnlyDictionary<string, int> All { get; } = new Dictionary<string, int>
    {
        ["Audit"] = 1,
        ["Secrets"] = 2,
        ["Identity"] = 3,
        ["Projects"] = 3,
        ["Tokens"] = 4,
        ["Schemas"] = 4,
        ["ConfigStore"] = 5,
        ["Sources"] = 6,
        ["Shadows"] = 6,
        ["Approvals"] = 7,
        ["Delivery"] = 8,
        ["Webhooks"] = 8,
        ["Dashboard"] = 8
    };
}
