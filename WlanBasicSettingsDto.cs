
namespace Cracking_My_Router;
public class WlanBasicSettingsDto
{
    public WlanBasicSettingsDto(bool enable5G, bool enableBSD, bool enable2G)
    {
        Enable5G = enable5G;
        EnableBSD = enableBSD;
        Enable2G = enable2G;
    }

    public bool Enable5G { get; set; }
    public bool EnableBSD { get; set; }
    public bool Enable2G { get; set; }

    public override string ToString()
    {
        return $"Enable 5G: {Enable5G}\nEnable BSD: {EnableBSD}\nEnable 2G: {Enable2G}";
    }
}