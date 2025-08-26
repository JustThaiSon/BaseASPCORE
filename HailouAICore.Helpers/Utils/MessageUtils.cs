using HailouAICore.Helpers.Constants.Globals;
using System.Globalization;
using System.Resources;

namespace HailouAICore.Helpers.Utils
{
    public static class ResourceUtil
    {
        public static string GetMessage(int code, string language)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(language);
            string codeString = code.ToString();
            string message = string.Empty;

            ResourceManager rm = new ResourceManager("HailouAICore.Helpers.ResourceFiles.MessageResource", typeof(ResponseCodeEnum).Assembly);
            if (rm == null) return message;

            return rm.GetString(codeString) ?? "";
        }
    }
}
