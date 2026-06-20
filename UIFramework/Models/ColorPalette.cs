using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;

namespace UIFramework.Models;

public class ColorPalette : IColorPalette
{
    public string Primary { get; }
    public string Secondary { get; }
    public string Error { get; }

    public ColorPalette(string primary, string secondary, string error)
    {
        Primary = primary;
        Secondary = secondary;
        Error = error;
    }

    public IColorPalette Clone() => new ColorPalette(Primary, Secondary, Error);
}
