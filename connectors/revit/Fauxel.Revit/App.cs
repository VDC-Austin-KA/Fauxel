using System;
using System.IO;
using System.Reflection;
using Autodesk.Revit.UI;

namespace Fauxel.Revit
{
    public sealed class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication app)
        {
            try
            {
                const string tab = "Fauxel";
                try { app.CreateRibbonTab(tab); } catch (Autodesk.Revit.Exceptions.ArgumentException) { /* tab exists */ }
                var panel = app.CreateRibbonPanel(tab, "Progress");
                var dll = Assembly.GetExecutingAssembly().Location;

                panel.AddItem(Button(dll, "Settings", "Settings", typeof(Commands.SettingsCommand), "Set API URL, key and project id"));
                panel.AddSeparator();
                panel.AddItem(Button(dll, "ExportModel", "Export\nModel", typeof(Commands.ExportModelCommand), "Send model elements to Fauxel"));
                panel.AddItem(Button(dll, "SyncProgress", "Sync\nProgress", typeof(Commands.SyncProgressCommand), "Write verified field progress into the model"));
                panel.AddItem(Button(dll, "ClearOverrides", "Clear\nOverrides", typeof(Commands.ClearOverridesCommand), "Remove Fauxel colors from the Fauxel Progress view"));
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Fauxel", "Fauxel failed to start: " + ex.Message);
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication app) => Result.Succeeded;

        // Commands are nested types: Revit needs the CLR name "Fauxel.Revit.Commands+X"; a dotted name is "not found in the assembly".
        static PushButtonData Button(string dll, string id, string text, Type cmd, string tip) =>
            new PushButtonData("Fauxel_" + id, text, dll, cmd.FullName) { ToolTip = tip };
    }
}
