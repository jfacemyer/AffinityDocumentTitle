using System;
using System.IO;
using System.Linq;
using HarmonyLib;
using AolLoader;
using AolLoader.Core;
using AolLoader.Settings;

namespace AolDocumentTitle
{
    /// <summary>
    /// Affinity Document Title: the active document's name in Affinity's menu bar.
    /// Until 1.1.0 of the loader this was part of its fixes plugin; the setting carries over.
    /// </summary>
    public class DocumentTitlePlugin : AffinityPlugin
    {
        public const string PluginId = "document_title";
        public const string SettingShow = "document_title_in_menu_bar";

        public override PluginSettingsDefinition DefineSettings()
        {
            return new PluginSettingsDefinition(PluginId)
                .AddSection("Menu bar")
                .AddBool(SettingShow, "Show the document's name",
                    defaultValue: CarriedSetting(),
                    restartRequired: true,
                    description: "Affinity names its window only \"Affinity\", so the active document's name shows only on its tab. Show it in the empty part of the menu bar as well, between the menus and the window buttons.");
        }

        public override void OnPatch(Harmony harmony, IPluginContext context)
        {
            if (!context.Settings.GetEffectiveValue<bool>(SettingShow))
            {
                Logger.Info("Skipping the document title in the menu bar (setting: disabled)");
                return;
            }
            if (OldFixesShowIt(out var version))
            {
                Logger.Warning($"aol-fixes {version.ToString(3)} shows the document title itself; this plugin stays off " +
                               "until the loader is 1.1.0 or later");
                return;
            }
            context.Patch("Document title in the menu bar", h => Patches.DocumentTitlePatch.ApplyPatches(h));
        }

        /// <summary>
        /// The default for a first start: what the fixes plugin's own setting said, if it was
        /// turned off there; otherwise on. Once this plugin has its own settings file, that
        /// file decides. The loader loads plugins in name order, so aol-document-title reads
        /// fixes.toml before aol-fixes rewrites it without the old entry.
        /// </summary>
        private static bool CarriedSetting()
        {
            try
            {
                var config = Path.Combine(Path.GetDirectoryName(typeof(AffinityPlugin).Assembly.Location), "aol", "config");
                var fixes = Path.Combine(config, "fixes.toml");
                if (File.Exists(Path.Combine(config, PluginId + ".toml")) || !File.Exists(fixes))
                    return true;
                foreach (var raw in File.ReadLines(fixes))
                {
                    var line = raw.Trim();
                    if (!line.StartsWith(SettingShow, StringComparison.Ordinal))
                        continue;
                    var rest = line.Substring(SettingShow.Length).TrimStart();
                    if (rest.StartsWith("="))
                        return !rest.Substring(1).TrimStart().StartsWith("false", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch (Exception e)
            {
                Logger.Debug("Document title: the fixes plugin's old setting was not read: " + e.Message);
            }
            return true;
        }

        /// <summary>The fixes plugin before 1.1.0 draws the title too; two labels would show.</summary>
        private static bool OldFixesShowIt(out Version version)
        {
            version = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetName())
                .FirstOrDefault(n => string.Equals(n.Name, "aol-fixes", StringComparison.OrdinalIgnoreCase))?.Version;
            return version != null && version < new Version(1, 1);
        }
    }
}
