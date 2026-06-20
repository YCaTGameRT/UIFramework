using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UIFramework.Interfaces;

public interface IDialogBuilder
{
    IDialogBuilder SetTitle(string title);
    IDialogBuilder SetMessage(string message);
    IDialogBuilder AddButton(string text, string color);
    IDialogBuilder SetIcon(string type);
    IDialogBuilder SetTheme(ITheme theme);
    IDialogBuilder SetModal(bool isModal);
    IDialog Build();
}
