using Newtonsoft.Json;

namespace Edgegap.Editor.Api.Models.Results
{
    /// <summary>
    /// Result model for `POST v3/container-registry/short-lived-credentials`.
    /// The registry refuses them 24 hours after they are issued, delete them once the push is done.
    /// </summary>
    public class ShortLivedRegistryCredentialsResult
    {
        /// <summary>16 hex digits, used to delete the credentials.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        /// <summary>The docker login password. Only present in the issue response.</summary>
        [JsonProperty("secret")]
        public string Secret { get; set; }

        [JsonProperty("project")]
        public string Project { get; set; }

        [JsonProperty("registry_host")]
        public string RegistryHost { get; set; }

        [JsonProperty("expires_at")]
        public string ExpiresAt { get; set; }
    }
}
