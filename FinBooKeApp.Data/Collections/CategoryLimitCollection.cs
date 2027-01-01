using FinBooKeApp.Data.Configuration;
using FinBooKeApp.Data.Interfaces;
using FinBooKeApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FinBooKeApp.Data.Collections;

public class CategoryLimitCollection(DataDbContext context) : ICategoryLimitCollection
{
    private readonly DataDbContext _context = context;

    public async Task<List<CategoryLimit>> SelectByCategoryId(
        Guid categoryId,
        CancellationToken cancellationToken
    )
    {
        return await _context
            .CategoryLimits.AsNoTracking()
            .Where(limit => limit.CategoryId == categoryId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<CategoryLimit>> SelectByCategoryId(
        List<Guid> categoryIds,
        CancellationToken cancellationToken
    )
    {
        return await _context
            .CategoryLimits.AsNoTracking()
            .Where(limit => categoryIds.Contains(limit.CategoryId))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<CategoryLimit>> SelectCurrentLimitByCategoryIdAsync(
        List<Guid> categoryIds,
        CancellationToken cancellationToken
    )
    {
        return await _context
            .CategoryLimits.AsNoTracking()
            .GroupBy(limit => limit.CategoryId)
            .Select(g => g.OrderByDescending(limit => limit.CreatedAt).First())
            .Where(limit => categoryIds.Contains(limit.CategoryId))
            .ToListAsync(cancellationToken);
    }

    public void Update(CategoryLimit limit)
    {
        _context.CategoryLimits.Update(limit);
    }

    public void Insert(CategoryLimit limit)
    {
        _context.CategoryLimits.Add(limit);
    }

    public async Task SaveAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
