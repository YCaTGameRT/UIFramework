using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;
using UIFramework.Models;

namespace UIFramework.Integration;

public class CountingThemeFactory : IThemeFactory
{
    public int PaletteCreated { get; private set; }
    public int FontCreated { get; private set; }

    public IColorPalette CreateColorPalette()
    {
        PaletteCreated++;
        return new ColorPalette("Blue", "Gray", "Red");
    }

    public IFont CreateFont()
    {
        FontCreated++;
        return new Font("Arial", 14);
    }
}
