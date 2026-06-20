using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace UIFramework.Interfaces;

public interface IWidgetFactory
{
    IButton CreateButton(string text, string color);
    ILabel CreateLabel(string text, string color);
    IIcon CreateIcon(string type);
}
