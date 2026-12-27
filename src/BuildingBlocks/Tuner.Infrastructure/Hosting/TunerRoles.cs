using Microsoft.Extensions.Configuration;

namespace Tuner.Infrastructure.Hosting
{
    /// <summary>What this process does, from the setting <c>Tuner:Roles</c>, such as <c>api,worker</c>.</summary>
    [Flags]
    public enum TunerRoles
    {
        None = 0,
        Api = 1,
        Worker = 2,
        All = Api | Worker
    }

    public static class TunerRolesConfiguration
    {
        public const string Key = "Tuner:Roles";

        /// <summary>Both roles when the setting is missing. Throws on a name it doesn't know.</summary>
        public static TunerRoles GetTunerRoles(this IConfiguration configuration)
        {
            var setting = configuration[Key];
            if (string.IsNullOrWhiteSpace(setting))
            {
                return TunerRoles.All;
            }

            var roles = TunerRoles.None;
            foreach (var name in setting.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                roles |= name.ToUpperInvariant() switch
                {
                    "API" => TunerRoles.Api,
                    "WORKER" => TunerRoles.Worker,
                    _ => throw new InvalidOperationException($"{Key} holds '{name}'. Use 'api', 'worker' or 'api,worker'.")
                };
            }

            return roles;
        }
    }
}
