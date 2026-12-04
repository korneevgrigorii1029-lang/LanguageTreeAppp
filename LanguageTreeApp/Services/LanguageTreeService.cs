using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LanguageTreeApp.Data;
using LanguageTreeApp.Models;

namespace LanguageTreeApp.Services;

public sealed class LanguageTreeService
{
    public IReadOnlyList<LanguageNode> GetRoots() =>
        LanguageTreeData.Nodes
            .Where(node => string.IsNullOrWhiteSpace(node.ParentId))
            .ToList();

    public LanguageNode? GetById(string id) =>
        LanguageTreeData.Nodes.FirstOrDefault(node => node.Id == id);

    public IReadOnlyList<LanguageNode> GetChildren(string id)
    {
        var parent = GetById(id);

        if (parent is null)
            return Array.Empty<LanguageNode>();

        return parent.ChildIds
            .Select(GetById)
            .Where(node => node is not null)
            .Cast<LanguageNode>()
            .ToList();
    }
}