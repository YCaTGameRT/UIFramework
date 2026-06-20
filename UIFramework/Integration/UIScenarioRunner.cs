using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Builders;
using UIFramework.Directors;
using UIFramework.Interfaces;
using UIFramework.Models;
using UIFramework.Registry;

namespace UIFramework.Integration;

public class UIScenarioRunner
{
    private readonly CountingWidgetFactory _widgetFactory = new();
    private readonly CountingThemeFactory _themeFactory = new();
    private readonly DialogRegistry _registry = new();

    public void Run()
    {
        Console.WriteLine("=== UIScenarioRunner ===");

        var builder = new DialogBuilder(_widgetFactory, _themeFactory);
        var prototype = DialogDirector.BuildErrorDialog(builder);

        Console.WriteLine($"Prototype created: {prototype.Title}, Buttons: {prototype.Buttons.Count}");

        _registry.Register("ErrorDialog", prototype);

        var clone1 = _registry.Create("ErrorDialog");
        var modifiedClone = new Dialog(
            "Custom Error",
            clone1.Message,
            clone1.Buttons,
            clone1.Icon,
            clone1.Theme,
            clone1.IsModal
        );

        var customButton = _widgetFactory.CreateButton("Custom", "Green");
        var finalDialog = new Dialog(
            modifiedClone.Title,
            modifiedClone.Message,
            new List<IButton>(modifiedClone.Buttons) { customButton }.AsReadOnly(),
            modifiedClone.Icon,
            modifiedClone.Theme,
            modifiedClone.IsModal
        );

        Console.WriteLine($"\nOriginal: {prototype.Title} | Buttons: {prototype.Buttons.Count}");
        Console.WriteLine($"Clone: {clone1.Title} | Buttons: {clone1.Buttons.Count}");
        Console.WriteLine($"Modified: {finalDialog.Title} | Buttons: {finalDialog.Buttons.Count}");

        Console.WriteLine($"\n=== STATISTICS ===");
        Console.WriteLine($"WidgetFactory: Buttons={_widgetFactory.ButtonCreated}, Icons={_widgetFactory.IconCreated}");
        Console.WriteLine($"ThemeFactory: Palettes={_themeFactory.PaletteCreated}, Fonts={_themeFactory.FontCreated}");

        var clonedCount = 0;
        for (int i = 0; i < 100; i++)
        {
            var d = _registry.Create("ErrorDialog");
            clonedCount++;
        }
        Console.WriteLine($"\nCloned 100 dialogs without using factories again.");
        Console.WriteLine($"Total WidgetFactory calls: Buttons={_widgetFactory.ButtonCreated}, Icons={_widgetFactory.IconCreated}");
        Console.WriteLine($"Total ThemeFactory calls: Palettes={_themeFactory.PaletteCreated}, Fonts={_themeFactory.FontCreated}");
        Console.WriteLine($"Clone count: {clonedCount}");
    }
}
