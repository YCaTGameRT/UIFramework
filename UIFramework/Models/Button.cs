using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;

namespace UIFramework.Models;

public class Button : IButton
{
    public string Text { get; }
    public string Color { get; }

    public Button(string text, string color)
    {
        Text = text;
        Color = color;
    }

    public IButton Clone() => new Button(Text, Color);
}
