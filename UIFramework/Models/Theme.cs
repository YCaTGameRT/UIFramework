using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;

namespace UIFramework.Models;

public class Theme : ITheme
{
    public IColorPalette Colors { get; }
    public IFont Font { get; }

    public Theme(IColorPalette colors, IFont font)
    {
        Colors = colors;
        Font = font;
    }

    public ITheme Clone() => new Theme(Colors.Clone(), Font.Clone());
}
