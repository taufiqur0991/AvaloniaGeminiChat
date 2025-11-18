using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;
using System;

namespace ChatUI.Services;

public class GeminiService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    private const string MODEL = "gemini-2.5-flash";
    private const string ENDPOINT = "https://generativelanguage.googleapis.com/v1beta/models/";

    public GeminiService()
    {
        _http = new HttpClient();
        // 🔥 Baca API Key dari config.json
        var json = File.ReadAllText("config.json");
        var cfg = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
        if (cfg == null || !cfg.ContainsKey("gemini_api_key"))
            throw new Exception("config.json tidak valid: 'gemini_api_key' tidak ditemukan.");
        _apiKey = cfg["gemini_api_key"];
    }

    public async Task<string> GetCompletionAsync(string prompt)
    {
        var url = $"{ENDPOINT}{MODEL}:generateContent?key={_apiKey}";

        var req = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        var json = JsonConvert.SerializeObject(req);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var resp = await _http.PostAsync(url, content);
        var respStr = await resp.Content.ReadAsStringAsync();

        dynamic obj = JsonConvert.DeserializeObject(respStr)!;

        try
        {
            return obj.candidates[0].content.parts[0].text;
        }
        catch
        {
            return respStr;
        }
    }
}
