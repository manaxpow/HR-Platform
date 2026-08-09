using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public class RecruitmentRequirementRepository : IRecruitmentRequirementRepository
{
    private readonly AppDbContext _context;

    public RecruitmentRequirementRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<RecruitmentRequirement>> GetPagedAsync(RequirementFilter filter)
    {
        var query = _context.RecruitmentRequirements
            .Include(r => r.Department)
            .Include(r => r.Position)
            .Include(r => r.HiringManager)
            .AsQueryable();

        if (!string.IsNullOrEmpty(filter.Search))
        {
            query = query.Where(r => r.Title.Contains(filter.Search));
        }

        if (filter.DepartmentId.HasValue)
        {
            query = query.Where(r => r.DepartmentId == filter.DepartmentId.Value);
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            query = query.Where(r => r.Status == filter.Status);
        }

        if (!string.IsNullOrEmpty(filter.Priority))
        {
            query = query.Where(r => r.Priority == filter.Priority);
        }

        if (filter.HiringManagerId.HasValue)
        {
            query = query.Where(r => r.HiringManagerId == filter.HiringManagerId.Value);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<RecruitmentRequirement>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize,
        };
    }

    public async Task<RecruitmentRequirement?> GetByIdAsync(Guid id)
    {
        return await _context.RecruitmentRequirements
            .Include(r => r.Department)
            .Include(r => r.Position)
            .Include(r => r.HiringManager)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<RecruitmentRequirement> CreateAsync(RecruitmentRequirement requirement)
    {
        _context.RecruitmentRequirements.Add(requirement);
        await _context.SaveChangesAsync();
        return requirement;
    }

    public async Task UpdateAsync(RecruitmentRequirement requirement)
    {
        _context.RecruitmentRequirements.Update(requirement);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.RecruitmentRequirements.FindAsync(id);
        if (entity != null)
        {
            _context.RecruitmentRequirements.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
