namespace Flow.ConfluenceSearch.Settings;

public record PluginSettings
{
    public PluginSettings()
    {
        BaseUrl = "https://www.example.com";
        UserEmail = string.Empty;
        Timeout = TimeSpan.FromSeconds(10);
        ApiToken = string.Empty;
        MaxResults = 10;
        DefaultSpaces = new List<string>();
    }

    public string BaseUrl { get; set; }
    public string UserEmail { get; set; }
    public TimeSpan Timeout { get; set; }
    public string ApiToken { get; set; }
    public List<string> DefaultSpaces { get; set; }
    public int MaxResults { get; set; }
}
