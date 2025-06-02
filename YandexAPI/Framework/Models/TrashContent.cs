using Newtonsoft.Json;

namespace Framework.Models
{
    public class TrashContent
    {
        [JsonProperty("path")]
        public string? Path { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("created")]
        public DateTime? Created { get; set; }

        [JsonProperty("modified")]
        public DateTime? Modified { get; set; }

        [JsonProperty("_embedded")]
        public Embedded? Embedded { get; set; }

        [JsonProperty("resource_id")]
        public string? ResourceId { get; set; }

        [JsonProperty("revision")]
        public long Revision { get; set; }

        [JsonProperty("comment_ids")]
        public CommentIds? CommentIds { get; set; }

        [JsonProperty("exif")]
        public Dictionary<string, object>? Exif { get; set; }

        [JsonProperty("origin_path")]
        public string? OriginPath { get; set; }
    }

    public class Embedded
    {
        [JsonProperty("path")]
        public string? Path { get; set; }

        [JsonProperty("limit")]
        public int Limit { get; set; }

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("sort")]
        public string? Sort { get; set; }

        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("items")]
        public List<Item>? Items { get; set; }
    }

    public class Item
    {
        [JsonProperty("path")]
        public string? Path { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("created")]
        public DateTime? Created { get; set; }

        [JsonProperty("modified")]
        public DateTime? Modified { get; set; }

        [JsonProperty("size")]
        public long Size { get; set; }

        [JsonProperty("mime_type")]
        public string? MimeType { get; set; }

        [JsonProperty("md5")]
        public string? Md5 { get; set; }

        [JsonProperty("sha256")]
        public string? Sha256 { get; set; }

        [JsonProperty("preview")]
        public string? Preview { get; set; }

        [JsonProperty("media_type")]
        public string? MediaType { get; set; }

        [JsonProperty("sizes")]
        public List<Size>? Sizes { get; set; }

        [JsonProperty("resource_id")]
        public string? ResourceId { get; set; }

        [JsonProperty("revision")]
        public long Revision { get; set; }

        [JsonProperty("comment_ids")]
        public CommentIds? CommentIds { get; set; }

        [JsonProperty("exif")]
        public Dictionary<string, object>? Exif { get; set; }

        [JsonProperty("antivirus_status")]
        public string? AntivirusStatus { get; set; }

        [JsonProperty("file")]
        public string? File { get; set; }

        [JsonProperty("origin_path")]
        public string? OriginPath { get; set; }

        [JsonProperty("deleted")]
        public DateTime? Deleted { get; set; }
    }

    public class Size
    {
        [JsonProperty("url")]
        public string? Url { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }
    }

    public class CommentIds
    {
        [JsonProperty("public_resource")]
        public string? PublicResource { get; set; }

        [JsonProperty("private_resource")]
        public string? PrivateResource { get; set; }
    }
}
