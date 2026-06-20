using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace UIFramework.Interfaces;

public interface IThemeFactory
{
    IColorPalette CreateColorPalette();
    IFont CreateFont();
}
