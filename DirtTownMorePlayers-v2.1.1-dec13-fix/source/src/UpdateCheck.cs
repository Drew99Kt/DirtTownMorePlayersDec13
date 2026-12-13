using System;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;

namespace DirtTownMorePlayers
{
    /// Checks GitHub for a newer release. It only ever asks which version is newest:
    /// it never downloads, installs or runs anything. The app shows a link to the
    /// Releases page and you download the new version yourself.
    static class UpdateCheck
    {
        public const string Repo = "PSYCHOdk1/DirtTownMorePlayers";
        public const string ReleasesPage = "https://github.com/" + Repo + "/releases/latest";
        const string Api = "https://api.github.com/repos/" + Repo + "/releases/latest";

        public static Version Current
        {
            get
            {
                var info = (AssemblyInformationalVersionAttribute)Attribute.GetCustomAttribute(
                    Assembly.GetExecutingAssembly(), typeof(AssemblyInformationalVersionAttribute));
                Version v;
                return info != null && Version.TryParse(info.InformationalVersion, out v) ? v : new Version(0, 0);
            }
        }

        /// The newest release's version, e.g. 2.1.0, or null if GitHub couldn't be reached.
        /// Throws nothing.
        public static Version Latest(out string error)
        {
            error = null;
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                using (var web = new WebClient())
                {
                    web.Headers[HttpRequestHeader.UserAgent] = "DirtTownMorePlayers/" + Current;
                    web.Headers[HttpRequestHeader.Accept] = "application/vnd.github+json";
                    var json = web.DownloadString(Api);
                    var m = Regex.Match(json, "\"tag_name\"\\s*:\\s*\"v?([0-9]+(\\.[0-9]+){1,3})\"");
                    Version v;
                    if (m.Success && Version.TryParse(m.Groups[1].Value, out v)) return v;
                    error = "the newest release has no version number";
                    return null;
                }
            }
            catch (Exception e)
            {
                error = e.Message;
                return null;
            }
        }

        public static string Show(Version v) { return v.Major + "." + v.Minor + "." + Math.Max(0, v.Build); }
    }
}
