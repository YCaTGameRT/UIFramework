using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace UIFramework.Interfaces;

public interface ILabel
{
    string Text { get; }
    string Color { get; }
}
