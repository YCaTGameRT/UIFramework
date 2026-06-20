using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UIFramework.Interfaces;

public interface ITheme : IPrototypical<ITheme>
{
    IColorPalette Colors { get; }
    IFont Font { get; }
}
