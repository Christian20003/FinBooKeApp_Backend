using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories;

public partial class CategoryService : ICategoryService
{
    private List<Category> RemoveChildId(List<Category> parents, List<Guid> childrenIds)
    {
        var result = new List<Category>();
        foreach (var id in childrenIds)
        {
            var parent = parents.FirstOrDefault(item => item.Children.Contains(id));
            if (parent is null)
                continue;
            parent.Children = parent.Children.Where(childId => childId != id);
            _categoryCollection.Update(parent);
            result.Add(parent);
        }
        return result;
    }
}
