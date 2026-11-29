using System;
using Avalonia.Controls;
using Avalonia.Media;
using YHMIS.AvaloniaUI.Abstractions;

namespace YHMIS.AvaloniaUI.Resources.ResultManager;

public sealed class ResultManagerSubscription<T> : IDisposable
where T : IResultProvider
{
    private UserControl UserControl {get;}
    private object Control {get;}
    /// <summary>
    /// Selector to get <c>IResultProvider</c>.
    /// </summary>
    public Func<T>? Selector {get; init;} = null;

    public SolidColorBrush SuccessColor {get; private set;}
    public SolidColorBrush ErrorColor {get; private set;}
    private ResultManager? ResultManager {get; set;}

    public ResultManagerSubscription(UserControl userControl, object control, SolidColorBrush? successColor = null,
    SolidColorBrush? errorColor = null)
    {
        UserControl = userControl;
        Control = control;

        SuccessColor = successColor ?? SolidColorBrush.Parse("Green");
        ErrorColor = errorColor  ?? SolidColorBrush.Parse("Red");
    }

    public void Dispose()
    {
        UserControl.DataContextChanged -= UpdateDataContextColors;
        ResultManager?.GotError -= SetErrorColor;
        ResultManager?.GotSuccess -= SetSuccessColor;

    }

    public void Subscribe()
    {
        UserControl.DataContextChanged += UpdateDataContextColors;
    }

    private void UpdateDataContextColors(object? sender, EventArgs e)
    {
        Dispose();
        T dc;

        if(Selector is not null)
            dc = Selector();
        else if(UserControl.DataContext is T vm)
            dc = vm;
        else
            return;

        ResultManager ??= dc.ResultManager;

        ResultManager.GotError += SetErrorColor;
        ResultManager.GotSuccess += SetSuccessColor;
        
    }

    private void SetErrorColor()
    {
        var foreground = Control.GetType().GetProperty("Foreground");

        if (foreground is not null && foreground.CanWrite)
            foreground.SetValue(Control, ErrorColor);
    }

    public void SetSuccessColor()
    {
        var foreground = Control.GetType().GetProperty("Foreground");

        if (foreground is not null && foreground.CanWrite)
            foreground.SetValue(Control, SuccessColor);
    }
    

    public void UpdateResultColors(SolidColorBrush successColor, SolidColorBrush errorColor)
    {
        SuccessColor = successColor;
        ErrorColor = errorColor;

        UpdateDataContextColors(this, EventArgs.Empty);
    }


}