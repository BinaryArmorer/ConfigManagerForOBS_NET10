using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.Win32;

namespace CMfOBS
{
    public static class AppSettingsControl
    {
        public static string pathSettingsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ConfigManagerForOBS");
        public static string pathSettingsFile = Path.Combine(pathSettingsDir, "settings.json");
        public static string DefaultOBSconfigDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "obs-studio");
        public static string DefaultCMFconfigsDir = Path.Combine(AppContext.BaseDirectory, "configs");

        public static AppSettings LoadDefault()
        {
            DirControl.CreateEmptyDir(pathSettingsDir);

            var appSettings = new AppSettings
            {
                OBSconfigDir = DefaultOBSconfigDir,
                CMFconfigsDir = DefaultCMFconfigsDir
            };

            File.WriteAllText(pathSettingsFile, JsonSerializer.Serialize<AppSettings>(appSettings));

            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(pathSettingsFile))!;
        }

        public static AppSettings Load()
        {
            if (File.Exists(pathSettingsFile))
            {
                try
                {
                    return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(pathSettingsFile))!;
                }
                catch
                {
                    return LoadDefault();
                }
            }
            else
            {
                return LoadDefault();
            }
        }

        public static void Save(string OBSconfigDir, string CMFconfigsDir)
        {
            if (OBSconfigDir != "" && CMFconfigsDir != "")
            {
                DirControl.CreateEmptyDir(pathSettingsDir);

                var appSettings = new AppSettings
                {
                    OBSconfigDir = OBSconfigDir,
                    CMFconfigsDir = CMFconfigsDir
                };

                File.WriteAllText(pathSettingsFile, JsonSerializer.Serialize<AppSettings>(appSettings));
            }
        }
    }
}
