using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public class PositionRepository : IPositionRepository
{
    private readonly AppDbContext _context;

    public PositionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Position>> GetPagedAsync(Guid? departmentId, string? search, bool? status, int page, int pageSize)
    {
        var query = _context.Positions.AsQueryable();

        if (departmentId.HasValue)
        {
            query = query.Where(p => p.DepartmentId == departmentId.Value);
        }

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(p => p.Title.Contains(search) || p.Code.Contains(search));
        }

        if (status.HasValue)
        {
            query = query.Where(p => p.IsActive == status.Value);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Position>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
        };
    }

    public async Task<Position?> GetByIdAsync(Guid id)
    {
        return await _context.Positions.FindAsync(id);
    }

    public async Task<Position> CreateAsync(Position position)
    {
        _context.Positions.Add(position);
        await _context.SaveChangesAsync();
        return position;
    }

    public async Task UpdateAsync(Position position)
    {
        _context.Positions.Update(position);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByCodeAsync(string code)
    {
        return await _context.Positions.AnyAsync(p => p.Code == code);
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Positions.AnyAsync(p => p.Id == id);
    }
}
