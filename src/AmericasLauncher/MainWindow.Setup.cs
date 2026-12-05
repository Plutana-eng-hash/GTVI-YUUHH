// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    // ---- Custom Runners: rename (Launch page, pencil on the card) -----------------------------------------------

    private void ApplyCustomRunnerNames()
    {
        foreach (var p in _profiles.Where(p => p.IsCustom))
            if (_config.CustomRunnerNames.TryGetValue(p.Id, out var name) && !string.IsNullOrWhiteSpace(name))
                p.Name = name;
    }

    private void RenameRunner_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;   // not a click on the card
        if (sender is not Button { Tag: RunnerProfile profile } || !profile.IsCustom) return;
        var name = AskText("Rename runner", "Name for this Custom Runner:", profile.Name);
        if (name == null) return;
        name = name.Trim();
        if (name.Length == 0) return;
        if (name.Length > 40) name = name[..40];
        profile.Name = name;
        _config.CustomRunnerNames[profile.Id] = name;
        _configService.Save(_config);
        UpdateDashboardState();
    }

    /// <summary>A small window in the launcher's colours with one text box. Null when cancelled.</summary>
    private string? AskText(string title, string label, string initial)
    {
        var box = new TextBox
        {
            Text = initial, Background = Hex("#131823"), Foreground = Hex("#F8FAFC"), CaretBrush = Hex("#F8FAFC"),
            BorderBrush = Hex("#2E3A52"), Padding = new Thickness(10, 8, 10, 8), FontSize = 13, MaxLength = 40
        };
        string? result = null;
        var win = NewDialog(title, 420, 190);
        var ok = new Button { Content = "OK", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        ok.Click += (_, _) => { result = box.Text; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new UIElement[] { Txt(label), box }, ok, cancel);
        win.Loaded += (_, _) => { box.Focus(); box.SelectAll(); };
        win.ShowDialog();
        return result;
    }

    private static Brush Hex(string hex) => (Brush)new BrushConverter().ConvertFromString(hex)!;

    private static TextBlock Txt(string text, double size = 13, string color = "#CBD5E1") => new()
    {
        Text = text, FontSize = size, Foreground = Hex(color), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8)
    };

    private Window NewDialog(string title, double width, double height)
    {
        var win = new Window
        {
            Title = title, Owner = this, Width = width, Height = height, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = Hex("#191E29"), Foreground = Hex("#F8FAFC"), ShowInTaskbar = false, ResizeMode = ResizeMode.CanResize
        };
        win.Loaded += (_, _) => Localizer.Apply(win);   // the launcher language
        return win;
    }

    private static UIElement DialogLayout(IEnumerable<UIElement> body, params Button[] buttons)
    {
        var grid = new Grid { Margin = new Thickness(20) };
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var stack = new StackPanel();
        foreach (var e in body) stack.Children.Add(e);
        grid.Children.Add(stack);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        foreach (var b in buttons) bar.Children.Add(b);
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        return grid;
    }

}
