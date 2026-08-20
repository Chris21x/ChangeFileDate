using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ChangeFileDate.Services
{
    internal static class ContextMenuService
    {
        private const string MenuKey = @"Software\Classes\*\shell\ChangeFileDate";

        internal static bool IsRegistered()
        {
            using (RegistryKey commandKey = Registry.CurrentUser.OpenSubKey(MenuKey + @"\command"))
            {
                string configured = commandKey == null ? null : commandKey.GetValue(null) as string;
                string expected = BuildCommandValue();

                return string.Equals(configured, expected, StringComparison.OrdinalIgnoreCase);
            }
        }

        internal static void Register()
        {
            using (RegistryKey menuKey = Registry.CurrentUser.CreateSubKey(MenuKey, true))
            {
                if (menuKey == null)
                    throw new InvalidOperationException("Der Registry-Schlüssel für das Kontextmenü konnte nicht erstellt werden.");

                menuKey.SetValue(null, AppInfo.ContextMenuText, RegistryValueKind.String);
                menuKey.SetValue("Icon", "\"" + Application.ExecutablePath + "\",0", RegistryValueKind.String);
                menuKey.SetValue("MultiSelectModel", "Single", RegistryValueKind.String);

                using (RegistryKey commandKey = menuKey.CreateSubKey("command", true))
                {
                    if (commandKey == null)
                        throw new InvalidOperationException("Der Registry-Schlüssel für den Kontextmenübefehl konnte nicht erstellt werden.");

                    commandKey.SetValue(null, BuildCommandValue(), RegistryValueKind.String);
                }
            }
        }

        internal static bool Unregister()
        {
            using (RegistryKey existingKey = Registry.CurrentUser.OpenSubKey(MenuKey))
            {
                if (existingKey == null)
                    return false;
            }

            Registry.CurrentUser.DeleteSubKeyTree(MenuKey, false);
            return true;
        }

        private static string BuildCommandValue()
        {
            return "\"" + Application.ExecutablePath + "\" \"%1\"";
        }
    }
}
