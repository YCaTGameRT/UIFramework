using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UIFramework.Interfaces;

public interface IPrototypical<out T> where T : class
{
    T Clone();
}
