using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LanguageTreeApp.Models;

namespace LanguageTreeApp.Data;

public static class LanguageTreeData
{
    public static readonly List<LanguageNode> Nodes = CreateNodes();

    private static List<LanguageNode> CreateNodes()
    {
        var nodes = new List<LanguageNode>
        {

            Node(
                "nostr",
                "",
                "Ностратическая",
                "Nostratic",
                "Макросемья",
                "Гипотетическая макросемья, объединяющая ряд семей Евразии.",
                "Евразия",
                "",
                "Предполагаемая глубина: около 12 000–15 000 лет",
                "",
                "",
                "",
                "",
                "Индоевропейские, уральские, тюркские языки",
                "https://ru.wikipedia.org/wiki/Ностратические_языки",
                "https://glottolog.org/",
                "",
                "",
                "Хольгер Педерсен",
                "Праностратический язык",
                "Около 12–10 тысячелетий до н. э.",
                "От 800 до 1200 современных языков",
                "Регулярные звуковые соответствия, сходство местоимений, общие грамматические показатели, сходную морфологическую структуру", ""
                ),

            Node(
                "i-e",
                "nostr",
                "Индоевропейская",
                "Indo-European",
                "Семья",
                "Одна из крупнейших языковых семей мира.",
                "Европа, Южная и Западная Азия; глобальное распространение",
                "Более 3 млрд говорящих, оценка зависит от методики",
                "Письменные свидетельства примерно с II тыс. до н. э.",
                "Латиница, кириллица, деванагари, клинопись и другие",
                "Разные алфавиты и письменности",
                "От аналитических до флективных систем",
                "Разнообразные фонологические системы",
                "Русский, английский, хинди, испанский",
                "https://ru.wikipedia.org/wiki/Индоевропейские_языки",
                "https://glottolog.org/",
                "В твоей модели — семья внутри ностратической макросемьи.",
                "Живой", "", "", "", "", "", ""

                ),

            Node(
                "ge",
                "i-e",
                "Германская",
                "Germanic",
                "Ветвь",
                "Ветвь индоевропейской семьи.",
                "Европа и регионы европейской колонизации",
                "Сотни миллионов говорящих",
                "Древнейшие памятники — первые века нашей эры",
                "В основном латиница; исторически руны",
                "Латиница с дополнительными знаками",
                "От аналитических до флективных систем",
                "Исторические германские согласные соответствия",
                "Английский, немецкий, нидерландский",
                "https://ru.wikipedia.org/wiki/Германские_языки",
                "https://glottolog.org/",
                "В твоей модели — ветвь индоевро", "Живой", "", "", "", "", "", ""
                ),

            Node(
                "w-ge",
                "ge",
                "Западногерманская",
                "West Germanic",
                "Группа",
                "Группа германских языков.",
                "Западная и Центральная Европа; глобальное распространение",
                "Более 1 млрд говорящих с учётом второго языка",
                "Раннее Средневековье",
                "Латиница",
                "Латинский алфавит",
                "Различается по языкам",
                "Различается по языкам",
                "Английский, немецкий, нидерландский",
                "https://ru.wikipedia.org/wiki/Западногерманские_языки",
                "https://glottolog.org/",
                "Уровень «группа» соответствует твоему древу.",
                "Живой", "", "", "", "", "", ""
                ),

            Node(
                "ang-f",
                "w-ge",
                "Англо-фризская",
                "Anglo-Frisian",
                "Подгруппа",
                "Подгруппа западногерманских языков.",
                "Британские острова и Нидерланды",
                "Сотни миллионов, прежде всего за счёт английского",
                "Раннее Средневековье",
                "Латиница",
                "Латинский алфавит",
                "Различается по языкам",
                "Различается по языкам",
                "Английский, фризские языки",
                "https://ru.wikipedia.org/wiki/Англо-фризские_языки",
                "https://glottolog.org/",
                "Границы и статус группы обсуждаются.",
                "Живой", "", "", "", "", "", ""
                ),

            Node(
                "eng",
                "ang-f",
                "Английский",
                "English",
                "Язык",
                "Западногерманский язык международного общения.",
                "Великобритания, США, Канада, Австралия и другие страны",
                "Около 1,5 млрд L1+L2 по оценке Ethnologue 2025",
                "Древнеанглийский период — примерно с VII века",
                "Латиница",
                "26 букв",
                "Преимущественно аналитическая грамматика",
                "Диалектная вариативность",
                "Hello; water; language",
                "https://ru.wikipedia.org/wiki/Английский_язык",
                "https://en.wikipedia.org/wiki/Ethnologue_list_of_most_spoken_languages",
                "Оценка включает носителей второго языка.",
                "Живой", "", "", "", "", "", ""
                ),


            //новое

            Node( //uralic
                "urlc",
                "",
                "Уральская",
                "Uralic",
                "Семья",
                "Семья,включающая в себя финно-угорские и самодийские языки",
                "Страны Скандинавии и часть Рооссии - Урал",
                "~25 миллионов",
                "Начало 4 тысячелетия до н. э.",
                "Латиница",
                "",
                "Неоднородные, аглютативные, в некоторых языках проявляется флексия",
                "Согласных фонем - от 13 до 26" +
                "Противоставление долгих и кратких гласных" +
                "В финском и эстонском есть дифтонги" +
                "Разообразное ударение - в одних на первый слог, в других - разное, в третьих - на последний (редко)" +
                "В некоторых язках сохранился сингармонизм",
                "Финский, эстонский, ненецкий",
                "https://ru.wikipedia.org/wiki/Уральские_языки#",
                "",
                "Уральские языки формировались под влиянием языков других народностей, поэтому в них сохранилось много взаимствований, в том числе славянские",
                "",
                "Родство этих языков доказала Э. Н. Сетяля",
                "Прауральский",
                "",
                "~49",
                "",
                "https://glottolog.org/resource/languoid/id/ural1272"
                )



    
        };

        Link(nodes, "nostr", "i-e");
        Link(nodes, "i-e", "ge");
        Link(nodes, "ge", "w-ge");
        Link(nodes, "w-ge", "ang-f");
        Link(nodes, "ang-f", "eng");



        return nodes;
    }

    private static LanguageNode Node(
        string id,
        string parentId,
        string name,
        string englishName,
        string level,
        string description,
        string area,
        string speakers,
        string age,
        string writingSystem,
        string alphabet,
        string grammar,
        string phonology,
        string examples,
        string wikipediaUrl,
        string sourceUrl,
        string notes,
        string status,
        string author,
        string prapra,
        string collapse,
        string quantity,
        string familiar,
        string references)
    {
        return new LanguageNode
        {
            Id = id,
            ParentId = parentId,
            Name = name,
            EnglishName = englishName,
            Level = level,
            Description = description,
            Area = area,
            Speakers = speakers,
            Age = age,
            WritingSystem = writingSystem,
            Alphabet = alphabet,
            Grammar = grammar,
            Phonology = phonology,
            Examples = examples,
            WikipediaUrl = wikipediaUrl,
            SourceUrl = sourceUrl,
            Notes = notes,
            Status = status,
            Author = author,
            Prapra = prapra,
            Collapse = collapse,
            Quantity = quantity,
            Familiar = familiar,
            references = references
        };
    }

    private static void Link(
        List<LanguageNode> nodes,
        string parentId,
        params string[] childIds)
    {
        var parent = nodes.First(node => node.Id == parentId);
        parent.ChildIds.AddRange(childIds);
    }
}