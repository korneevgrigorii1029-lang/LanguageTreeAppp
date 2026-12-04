using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace LanguageTreeApp.Models;

public sealed class LanguageNode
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
    public string Alphabet { get; set; } = "";
    public string Grammar { get; set; } = "";
    public string Phonology { get; set; } = "";
    public string Examples { get; set; } = "";
    public string WikipediaUrl { get; set; } = "";
    public string SourceUrl { get; set; } = "";

    public string Notes { get; set; } = "";

    public string Status { get; set; } = "";

    public string Author { get; set; } = "";

    public string Prapra { get; set; } = "";

    public string Collapse { get; set; } = "";

    public string Quantity { get; set; } = "";

    public string Familiar { get; set; } = "";

    public List<string> ChildIds { get; set; } = new();

    
}