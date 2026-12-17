using Newtonsoft.Json;

namespace Edgegap.Editor.Api.Models.Results
{
    /// <summary>
    /// Result model for `GET v3/container-registry` (and `POST v3/container-registry`).
    /// </summary>
    public class GetRegistryResult
    {
        /// <summary>Host to `docker login` to and to prefix image names with, ex: "registry.edgegap.com"</summary>
        [JsonProperty("registry_host")]
        public string RegistryHost { get; set; }

        /// <summary>First segment of the image names, ex: "mycompany-asdf"</summary>
        [JsonProperty("project")]
        public string Project { get; set; }

        [JsonProperty("quota_bytes")]
        public long QuotaBytes { get; set; }
    }
}
