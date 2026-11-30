using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.SitemapGenerator
{
    /// <summary>
    /// Query options for the Sitemap Generator API
    /// </summary>
    public class SitemapGeneratorQueryOptions
    {
        /// <summary>
        /// Array of URLs (strings or objects with url, priority, changeFreq, lastMod). Non-ASCII paths are percent-encoded and international domains punycoded; exact duplicates are dropped
        /// </summary>
        [JsonProperty("urls")]
        public object Urls { get; set; }

        /// <summary>
        /// Base URL to prepend to relative paths
        /// </summary>
        [JsonProperty("baseUrl")]
        public string BaseUrl { get; set; }

        /// <summary>
        /// Default change frequency
        /// </summary>
        [JsonProperty("changeFreq")]
        public string ChangeFreq { get; set; }

        /// <summary>
        /// Default priority
        /// </summary>
        [JsonProperty("priority")]
        public double? Priority { get; set; }

        /// <summary>
        /// Include lastmod dates in sitemap. URLs without their own lastMod are stamped with the request date, so pass false when you have no real modification dates
        /// </summary>
        [JsonProperty("includeLastMod")]
        public bool? IncludeLastMod { get; set; }
    }
}
