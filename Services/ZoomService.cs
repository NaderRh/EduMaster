using Core.Enteties;
using Core.Repository;
using EducationalPlatform.DTO;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

public class ZoomService : IZoomService
{
    private readonly HttpClient _httpClient;
    private readonly ZoomSetting _zoomSettings;

    public ZoomService(HttpClient httpClient, IOptions<ZoomSetting> zoomSettings)
    {
        _httpClient = httpClient;
        _zoomSettings = zoomSettings.Value;
    }

    public async Task<ZoomTokenResponse?> GetAccessTokenAsync(string code, string redirectUri)
    {
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_zoomSettings.ClientId}:{_zoomSettings.ClientSecret}"));

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

        var requestBody = new Dictionary<string, string>
        {
            { "grant_type", "authorization_code" },
            { "code", code },
            { "redirect_uri", redirectUri }
        };

        var response = await _httpClient.PostAsync("https://zoom.us/oauth/token", new FormUrlEncodedContent(requestBody));

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<ZoomTokenResponse>();
        }
        return null;
    }

    public async Task<ZoomMeetingResponse?> CreateMeetingAsync(string accessToken,  Lesson lesson)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var meetingDetails = new
        {
            topic = lesson.Title,
            type = 2, 
            start_time = lesson.StartTime.ToString("yyyy-MM-ddTHH:mm:ssZ"),  
            duration = lesson.DurationMinutes,  
            timezone = "Africa/Cairo" ,
            //settings= new
            //{
            //    host_video = true,
            //    participant_video = true,
            //    join_before_host = false,
            //    mute_upon_entry = true,
            //    approval_type = 0,
            //    registration_type = 1,
            //    audio = "both",
            //    auto_recording = "none"

            //}
        };

        var response = await _httpClient.PostAsJsonAsync("https://api.zoom.us/v2/users/me/meetings", meetingDetails);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<ZoomMeetingResponse>();
        }

       
        var error = await response.Content.ReadAsStringAsync();
        Console.WriteLine(error);  
        return null;
    }
}