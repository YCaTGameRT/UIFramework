using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UIFramework.Interfaces;

public interface IFont : IPrototypical<IFont>
{
    string Name { get; }
    int Size { get; }
}
