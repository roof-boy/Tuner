namespace Tuner.Api.Security
{
    internal static class AuthSchemes
    {
        /// <summary>People, with the session cookie.</summary>
        public const string Cookie = "Tuner.Cookie";

        /// <summary>
        /// Services, with <c>Authorization: Bearer</c>. The Tokens module adds the handler for it. Until then every
        /// endpoint that needs a token fails, which is better than leaving it open.
        /// </summary>
        public const string Token = "Tuner.Token";
    }

    internal static class AuthPolicies
    {
        public const string User = "User";
        public const string Token = "Token";
    }

    internal static class RateLimits
    {
        public const string PerToken = "per-token";
        public const string SignIn = "sign-in";
    }
}
