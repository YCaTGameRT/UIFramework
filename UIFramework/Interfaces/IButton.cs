using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UIFramework.Interfaces;

public interface IButton : IPrototypical<IButton>
{
    string Text { get; }
    string Color { get; }
}
