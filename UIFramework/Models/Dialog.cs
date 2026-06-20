using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;

namespace UIFramework.Models;

public sealed class Dialog : IDialog, IPrototypical<IDialog>
{
    public string Title { get; }
    public string Message { get; }
    public IReadOnlyList<IButton> Buttons { get; }
    public IIcon? Icon { get; }
    public ITheme Theme { get; }
    public bool IsModal { get; }

    internal Dialog(string title, string message, IReadOnlyList<IButton> buttons,
        IIcon? icon, ITheme theme, bool isModal)
    {
        Title = title;
        Message = message;
        Buttons = buttons;
        Icon = icon;
        Theme = theme;
        IsModal = isModal;
    }

    public IDialog Clone()
    {
        return new Dialog(
            Title,
            Message,
            Buttons.Select(b => b.Clone()).ToList().AsReadOnly(),
            Icon?.Clone(),
            Theme.Clone(),
            IsModal
        );
    }

    IDialog IDialog.Clone() => Clone();
}
