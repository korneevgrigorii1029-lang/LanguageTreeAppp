using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace LanguageTreeApp.Models;

public sealed class LanguageNode //24
{
    public string Id { get; set; } = "";
    public string ParentId { get; set; } = "";
    public string Name { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public string Level { get; set; } = "";
    public string Description { get; set; } = "";
    public string Area { get; set; } = "";
    public string Speakers { get; set; } = "";
    public string Age { get; set; } = "";
    public string WritingSystem { get; set; } = "";
    public string Alphabet { get; set; } = ""; //нет в макросемьях 
    public string Grammar { get; set; } = "";
    public string Phonology { get; set; } = "";
    public string Examples { get; set; } = ""; //для семей - языки, для языков - слова
    public string WikipediaUrl { get; set; } = "";
    public string SourceUrl { get; set; } = ""; //интересное

    public string Notes { get; set; } = ""; //интесное

    public string Status { get; set; } = "";

    public string Author { get; set; } = "";

    public string Prapra { get; set; } = "";

    public string Collapse { get; set; } = "";

    public string Quantity { get; set; } = ""; //колво языков

    public string Familiar { get; set; } = "";

    public string References { get; set } = ""; //glottolog

    public List<string> ChildIds { get; set; } = new();

    
}