using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LanguageTreeApp.Models;
using LanguageTreeApp.Services;

namespace LanguageTreeApp.Pages;

public sealed class DetailPage : ContentPage, IQueryAttributable
{
    private readonly LanguageTreeService _treeService;
    private readonly VerticalStackLayout _content;

    public DetailPage(LanguageTreeService treeService)
    {
        _treeService = treeService;

        Title = "Сведения";
        BackgroundColor = Color.FromArgb("#F4F6FA");

        _content = new VerticalStackLayout
        {
            Padding = new Thickness(22, 24),
            Spacing = 14
        };

        Content = new ScrollView
        {
            Content = _content
        };
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("id", out var value))
            return;

        var id = Uri.UnescapeDataString(value?.ToString() ?? "");
        var node = _treeService.GetById(id);

        if (node is null)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _content.Clear();
                _content.Add(new Label
                {
                    Text = "Элемент не найден.",
                    FontSize = 18
                });
            });

            return;
        }

        MainThread.BeginInvokeOnMainThread(() => BuildPage(node));
    }

    private void BuildPage(LanguageNode node)
    {
        _content.Clear();

        _content.Add(new Label
        {
            Text = node.Name,
            FontSize = 30,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#172033")
        });

        _content.Add(new Label
        {
            Text = $"{node.EnglishName} · {node.Level}",
            FontSize = 16,
            TextColor = Color.FromArgb("#53627A")
        });

        AddField("Описание", node.Description);
        AddField("Распространение", node.Area);
        AddField("Количество носителей", node.Speakers);
        AddField("Возраст/период распада", node.Age);
        AddField("Письменность", node.WritingSystem);
        AddField("Характеристики алфавита", node.Alphabet);
        AddField("Грамматика", node.Grammar);
        AddField("Фонетика", node.Phonology);
        AddField("Примеры", node.Examples);
        AddField("Примечания", node.Notes);
        AddField("Автор гипотезы", node.Author);
        AddField("Гипотетический праязык", node.Prapra);
        AddField("Время распада", node.Collapse);
        AddField("Примерное количество входящих языков", node.Quantity);
        AddField("Схожие черты языков", node.Familiar);
        
        AddLinkButton("Открыть Википедию", node.WikipediaUrl);
        AddLinkButton("Открыть источник", node.SourceUrl);
        AddLinkButton("Открыть Глоттолог", node.References);

        var children = _treeService.GetChildren(node.Id);

        _content.Add(new Label
        {
            Text = children.Count > 0 ? "Дочерние элементы" : "Нижний уровень",
            FontSize = 21,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#172033"),
            Margin = new Thickness(0, 12, 0, 0)
        });

        if (children.Count == 0)
        {
            _content.Add(new Label
            {
                Text = "У этого элемента пока нет дочерних записей.",
                FontSize = 15,
                TextColor = Color.FromArgb("#5C667A")
            });

            return;
        }

        foreach (var child in children)
        {
            var button = new Button
            {
                Text = $"{child.Name}  ·  {child.Level}  →",
                FontSize = 16,
                BackgroundColor = Colors.White,
                TextColor = Color.FromArgb("#243B67"),
                CornerRadius = 12,
                Padding = new Thickness(14, 13)
            };

            button.Clicked += async (_, _) =>
                await Shell.Current.GoToAsync(
                    $"details?id={Uri.EscapeDataString(child.Id)}");

            _content.Add(button);
        }
    }

    private void AddField(string title, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        var card = new VerticalStackLayout
        {
            Spacing = 5,
            Padding = 14,
            BackgroundColor = Colors.White
        };

        card.Add(new Label
        {
            Text = title,
            FontSize = 13,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#68758A")
        });

        card.Add(new Label
        {
            Text = value,
            FontSize = 15,
            TextColor = Color.FromArgb("#202B3D")
        });

        _content.Add(card);
    }

    private void AddLinkButton(string title, string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return;

        var button = new Button
        {
            Text = title,
            BackgroundColor = Color.FromArgb("#E7EDFA"),
            TextColor = Color.FromArgb("#243B67"),
            CornerRadius = 12
        };

        button.Clicked += async (_, _) =>
        {
            try
            {
                await Launcher.Default.OpenAsync(new Uri(url));
            }
            catch
            {
                await DisplayAlert(
                    "Не удалось открыть ссылку",
                    url,
                    "ОК");
            }
        };

        _content.Add(button);
    }
}
