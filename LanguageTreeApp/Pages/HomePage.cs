using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LanguageTreeApp.Services;

namespace LanguageTreeApp.Pages;

public sealed class HomePage : ContentPage
{
    private readonly LanguageTreeService _treeService;

    public HomePage(LanguageTreeService treeService)
    {
        _treeService = treeService;

        Title = "Генеалогия языков";
        BackgroundColor = Color.FromArgb("#F4F6FA");

        var title = new Label
        {
            Text = "Генеалогическое древо языков",
            FontSize = 28,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#172033")
        };

        var subtitle = new Label
        {
            Text = "Иерархический каталог языковых единиц",
            FontSize = 16,
            TextColor = Color.FromArgb("#5C667A")
        };

        var roots = new VerticalStackLayout
        {
            Spacing = 12
        };

        foreach (var root in _treeService.GetRoots())
        {
            var button = new Button
            {
                Text = $"{root.Name}  →",
                FontSize = 17,
                BackgroundColor = Colors.White,
                TextColor = Color.FromArgb("#243B67"),
                CornerRadius = 14,
                Padding = new Thickness(16, 14)
            };

            button.Clicked += async (_, _) =>
                await Shell.Current.GoToAsync(
                    $"details?id={Uri.EscapeDataString(root.Id)}");

            roots.Children.Add(button);
        }

        var note = new Label
        {
            Text = "Откройте макросемью, чтобы просмотреть описание и перейти к дочерним элементам.",
            FontSize = 14,
            TextColor = Color.FromArgb("#5C667A")
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(22, 34),
                Spacing = 18,
                Children = { title, subtitle, roots, note }
            }
        };
    }
}