using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;

namespace UIFramework.Models;

public class Icon : IIcon
{
    public string Type { get; }

    public Icon(string type) => Type = type;

    public IIcon Clone() => new Icon(Type);
}
