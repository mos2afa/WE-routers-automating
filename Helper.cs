using System.Text.Json;

namespace Cracking_My_Router;
public static class Helper
{
    public enum enResponseType
    {
        Array,
        Object
    }

    public static string trimResponseToValidJsonString(string response, enResponseType responseType = enResponseType.Array)
    {
        int startIndex = -1;
        int endIndex = -1;
        if (responseType == enResponseType.Array)
        {
            startIndex = response.IndexOf('[');
            endIndex = response.LastIndexOf(']');
        }
        else if (responseType == enResponseType.Object)
        {
            startIndex = response.IndexOf('{');
            endIndex = response.LastIndexOf('}');
        }


        if (startIndex == -1 || endIndex == -1)
            throw new Exception("Invalid API response");

        string json = response.Substring(startIndex, endIndex - startIndex + 1);
        return json;
    }
    public static JsonDocument trimResponseToJsonDocument(string response, enResponseType responseType = enResponseType.Array)
    {
        string jsonString = trimResponseToValidJsonString(response, responseType);
        return JsonDocument.Parse(jsonString);
    }
}