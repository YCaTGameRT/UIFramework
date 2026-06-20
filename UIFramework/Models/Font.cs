using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;

namespace UIFramework.Models;

public class Font : IFont
{
    public string Name { get; }
    public int Size { get; }

    public Font(string name, int size)
    {
        Name = name;
        Size = size;
    }

    public IFont Clone() => new Font(Name, Size);
}
