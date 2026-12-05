using System.Text;
using System.Text.Json.Nodes;

namespace Attendance.Front.Services;

public class AttendanceApi(HttpClient http)
{
    public async Task<List<JsonObject>> List(string resource)
    {
        var response = await http.GetAsync($"api/{resource}");
        await Check(response);
        var array = JsonNode.Parse(await response.Content.ReadAsStringAsync())!.AsArray();
        return array.Select(x => x!.AsObject()).ToList();
    }
    public async Task Save(string resource, JsonObject data, int? id = null)
    {
        using var content = new StringContent(data.ToJsonString(), Encoding.UTF8, "application/json");
        var response = id == null ? await http.PostAsync($"api/{resource}", content)
            : await http.PutAsync($"api/{resource}/{id}", content);
        await Check(response);
    }
    public async Task Delete(string resource, int id) => await Check(await http.DeleteAsync($"api/{resource}/{id}"));
    private static async Task Check(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var text = await response.Content.ReadAsStringAsync();
        try
        {
            var json = JsonNode.Parse(text);
            text = json?["message"]?.ToString() ?? json?["title"]?.ToString() ?? text;
        }
        catch (System.Text.Json.JsonException) { }
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(text) ? "Не удалось выполнить действие." : text);
    }
}
