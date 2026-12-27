namespace Tuner.Application.Common.Contracts
{
#pragma warning disable CA1711 // Identifiers should not have incorrect suffix
    public enum Permission
#pragma warning restore CA1711 // Identifiers should not have incorrect suffix
    {
        /// <summary>From Viewer up.</summary>
        ViewValues,

        /// <summary>From Editor up.</summary>
        EditValues,

        /// <summary>From Reviewer up.</summary>
        Review,

        /// <summary>Admin only.</summary>
        Admin,

        /// <summary>Granted separately. No role includes it.</summary>
        RevealSecrets,

        /// <summary>An instance role, not tied to a project.</summary>
        InstanceAdmin
    }
}
