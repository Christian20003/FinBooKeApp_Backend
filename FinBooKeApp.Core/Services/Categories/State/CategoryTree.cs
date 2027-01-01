using FinBooKeApp.Core.Services.Categories.Limits;
using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories.State;

public record CategoryTreeNode
{
    public required Guid CategoryId { get; set; }
    public CategoryTreeNode? Parent { get; set; } = null;
    public List<CategoryTreeNode> Children { get; set; } = [];
    public decimal? NormalizedLimitAmount { get; set; } = null;
    public decimal? NormalizedChildrenLimitAmount { get; set; } = null;
}

public class CategoryTree
{
    private readonly Dictionary<Guid, CategoryTreeNode> _nodes = [];

    public CategoryTree(List<Category> categories, List<CategoryLimit> limits)
    {
        foreach (var category in categories)
        {
            var hasParent = categories.Any(parent => parent.Children.Contains(category.Id));
            if (hasParent)
                continue;
            var root = SetNode(category, null, categories, limits);
        }
    }

    public List<decimal> AvailableNormalizedLimits(Guid start)
    {
        var result = new List<decimal>();
        var node = _nodes[start];
        while (node != null)
        {
            var availableAmount = node.NormalizedLimitAmount - node.NormalizedChildrenLimitAmount;
            if (availableAmount != null)
                result.Add(availableAmount.Value);
            node = node.Parent;
        }
        return result;
    }

    public bool ExistCycle(Guid start, List<Guid> ends)
    {
        if (ends.Contains(start))
            return true;
        var node = _nodes[start];
        if (node.Parent == null)
            return true;
        return ExistCycle(node.Parent.CategoryId, ends);
    }

    private CategoryTreeNode SetNode(
        Category category,
        CategoryTreeNode? parentNode,
        List<Category> categories,
        List<CategoryLimit> limits
    )
    {
        var node = new CategoryTreeNode { CategoryId = category.Id, Parent = parentNode };
        var limit = limits.FirstOrDefault(limit => limit.CategoryId == category.Id);
        if (limit != null)
            node.NormalizedLimitAmount = CategoryLimitCalculator.NormalizeAmountValue(
                limit.Amount,
                limit.Period
            );
        if (limit != null && parentNode != null)
        {
            parentNode.NormalizedChildrenLimitAmount ??= 0m;
            parentNode.NormalizedChildrenLimitAmount += node.NormalizedLimitAmount;
        }
        foreach (var childId in category.Children)
        {
            var child = categories.First(child => child.Id == childId);
            var childNode = SetNode(child, node, categories, limits);
            node.Children.Add(childNode);
        }
        _nodes.Add(node.CategoryId, node);
        return node;
    }
}
