using System.Text.Json.Serialization;

namespace EducationalPlatform.DTO
{
    public class ZoomMeetingResponse
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }
        [JsonPropertyName("join_url")]
        public string JoinUrl { get; set; }
        [JsonPropertyName("start_url")]
        public string StartUrl { get; set; }
    }
}
