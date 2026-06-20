using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UIFramework.Models;

namespace UIFramework.Interfaces;

public interface IDialog
{
    string Title { get; }
    string Message { get; }
    IReadOnlyList<IButton> Buttons { get; }
    IIcon? Icon { get; }
    ITheme Theme { get; }
    bool IsModal { get; }
    IDialog Clone();
}
