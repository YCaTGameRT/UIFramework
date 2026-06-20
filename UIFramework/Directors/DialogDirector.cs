using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;

namespace UIFramework.Directors;

public static class DialogDirector
{
    public static IDialog BuildErrorDialog(IDialogBuilder builder)
    {
        return builder
            .SetTitle("Error")
            .SetMessage("An error has occurred.")
            .AddButton("OK", "Red")
            .SetIcon("Error")
            .SetModal(true)
            .Build();
    }

    public static IDialog BuildMultiChoiceDialog(IDialogBuilder builder,
        string title, string message, params string[] options)
    {
        var b = builder
            .SetTitle(title)
            .SetMessage(message)
            .SetModal(true);

        foreach (var opt in options)
            b.AddButton(opt, "Blue");

        return b.Build();
    }
}
