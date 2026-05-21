using HtmlAgilityPack;

namespace Cracking_My_Router;

public class RouterSession
{
    public HttpClient HttpClient { get; }
    public CSRF CSRF { get; set; } = new CSRF();

    public RouterSession()
    {
        var handler = new HttpClientHandler
        {
            UseCookies = true,
            ServerCertificateCustomValidationCallback =
                (req, cert, chain, errors) => true
        };

        HttpClient = new HttpClient(handler);
    }

    public async Task HeartbeatEvery(TimeSpan every)
    {
        while (true)
        {
            string url = "https://192.168.1.1/api/system/heartbeat";
            _ = HttpClient.GetAsync(url);

            await Task.Delay(every);
        }
    }


    public void UpdateCSRF(CSRF csrf)
    {
        this.CSRF = csrf;
    }

    public void UpdateCSRF(HtmlDocument doc)
    {
        var csrfParamNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_param']");
        var csrfTokenNode = doc.DocumentNode.SelectSingleNode("//meta[@name='csrf_token']");

        string? CSRFParam = csrfParamNode?.GetAttributeValue("content", "");
        string? CSRFToken = csrfTokenNode?.GetAttributeValue("content", "");
        CSRF csrf = new CSRF(CSRFParam, CSRFToken);
        UpdateCSRF(csrf);
    }
    public void UpdateCSRF(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);
        UpdateCSRF(doc);
    }
}