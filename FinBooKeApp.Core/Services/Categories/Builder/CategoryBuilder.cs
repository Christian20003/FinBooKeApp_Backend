using FinBooKeApp.Core.Shared.Types;
using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories.Builder;

public class CategoryBuilder
{
    public Category Category { get; }

    public CategoryBuilder(Category category)
    {
        Category = new Category();
        SetName(category.Name);
        SetColor(category.Color);
        SetId(category.Id);
        SetUserId(category.UserId);
        SetChildrentIds([.. category.Children]);
        Category.CreatedAt = category.CreatedAt;
        Category.ModifiedAt = category.ModifiedAt;
    }

    public CategoryBuilder(string name, string color)
    {
        Category = new Category();
        SetName(name);
        SetColor(color);
    }

    public CategoryBuilder SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Invalid name property", name);
        Category.Name = name;
        Category.ModifiedAt = DateTime.UtcNow;
        return this;
    }

    public CategoryBuilder SetColor(string color)
    {
        if (!Color.IsValid(color))
            throw new ArgumentException("Invalid color property", color);
        Category.Color = color;
        Category.ModifiedAt = DateTime.UtcNow;
        return this;
    }

    public CategoryBuilder SetId(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid id property");
        Category.Id = id;
        Category.ModifiedAt = DateTime.UtcNow;
        return this;
    }

    public CategoryBuilder SetUserId(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Invalid userId property");
        Category.UserId = userId;
        Category.ModifiedAt = DateTime.UtcNow;
        return this;
    }

    public CategoryBuilder SetChildrentIds(List<Guid> children)
    {
        if (children.Contains(Guid.Empty))
            throw new ArgumentException("Invalid childrenIds property");
        Category.Children = children;
        Category.ModifiedAt = DateTime.UtcNow;
        return this;
    }
}
