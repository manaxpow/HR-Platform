using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _context;

    public DepartmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Department>> GetPagedAsync(string? search, bool? status, int page, int pageSize)
    {
        var query = _context.Departments.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(d => d.Name.Contains(search) || d.Code.Contains(search));
        }

        if (status.HasValue)
        {
            query = query.Where(d => d.IsActive == status.Value);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Department>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
        };
    }

    public async Task<Department?> GetByIdAsync(Guid id, bool includeEmployees = false, bool includePositions = false)
    {
        var query = _context.Departments.AsQueryable();

        if (includeEmployees)
        {
            query = query.Include(d => d.Employees);
        }

        if (includePositions)
        {
            query = query.Include(d => d.Positions);
        }

        return await query.FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Department> CreateAsync(Department department)
    {
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
        return department;
    }

    public async Task UpdateAsync(Department department)
    {
        _context.Departments.Update(department);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByCodeAsync(string code)
    {
        return await _context.Departments.AnyAsync(d => d.Code == code);
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Departments.AnyAsync(d => d.Id == id);
    }
}
