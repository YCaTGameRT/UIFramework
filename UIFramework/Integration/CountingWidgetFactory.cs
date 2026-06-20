using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;
using UIFramework.Models;

namespace UIFramework.Integration;

public class CountingWidgetFactory : IWidgetFactory
{
    public int ButtonCreated { get; private set; }
    public int IconCreated { get; private set; }

    public IButton CreateButton(string text, string color)
    {
        ButtonCreated++;
        return new Button(text, color);
    }

    public IIcon CreateIcon(string type)
    {
        IconCreated++;
        return new Icon(type);
    }

    public ILabel CreateLabel(string text, string color) => throw new NotImplementedException();
}
