using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;
using UIFramework.Models;

namespace UIFramework.Builders;

public class DialogBuilder : IDialogBuilder
{
    private string _title = string.Empty;
    private string _message = string.Empty;
    private readonly List<IButton> _buttons = new();
    private IIcon? _icon;
    private ITheme? _theme;
    private bool _isModal;

    private readonly IWidgetFactory _widgetFactory;
    private readonly IThemeFactory _themeFactory;

    public DialogBuilder(IWidgetFactory widgetFactory, IThemeFactory themeFactory)
    {
        _widgetFactory = widgetFactory;
        _themeFactory = themeFactory;
    }

    public IDialogBuilder SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));
        _title = title;
        return this;
    }

    public IDialogBuilder SetMessage(string message)
    {
        _message = message ?? string.Empty;
        return this;
    }

    public IDialogBuilder AddButton(string text, string color)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Button text cannot be empty", nameof(text));
        var btn = _widgetFactory.CreateButton(text, color);
        _buttons.Add(btn);
        return this;
    }

    public IDialogBuilder SetIcon(string type)
    {
        _icon = _widgetFactory.CreateIcon(type);
        return this;
    }

    public IDialogBuilder SetTheme(ITheme theme)
    {
        _theme = theme ?? throw new ArgumentNullException(nameof(theme));
        return this;
    }

    public IDialogBuilder SetModal(bool isModal)
    {
        _isModal = isModal;
        return this;
    }

    public IDialog Build()
    {
        Validate();
        var theme = _theme ?? CreateDefaultTheme();
        return new Dialog(_title, _message, _buttons.AsReadOnly(), _icon, theme, _isModal);
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(_title))
            throw new InvalidOperationException("Title must be set");
        if (_buttons.Count == 0)
            throw new InvalidOperationException("At least one button required");
    }

    private ITheme CreateDefaultTheme()
    {
        var palette = _themeFactory.CreateColorPalette();
        var font = _themeFactory.CreateFont();
        return new Theme(palette, font);
    }
}
