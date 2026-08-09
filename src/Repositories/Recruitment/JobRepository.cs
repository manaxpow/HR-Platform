using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public class JobRepository : IJobRepository
{
    private readonly AppDbContext _context;

    public JobRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Job>> GetPagedAsync(JobFilter filter)
    {
        var query = _context.Jobs
            .Include(j => j.Requirement)
            .Include(j => j.Department)
            .Include(j => j.Position)
            .Include(j => j.HiringManager)
            .AsQueryable();

        if (!string.IsNullOrEmpty(filter.Search))
        {
            query = query.Where(j => j.Title.Contains(filter.Search) || j.Requirement.Title.Contains(filter.Search));
        }

        if (filter.DepartmentId.HasValue)
        {
            query = query.Where(j => j.DepartmentId == filter.DepartmentId.Value);
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            query = query.Where(j => j.Status == filter.Status);
        }

        if (!string.IsNullOrEmpty(filter.Location))
        {
            query = query.Where(j => j.Location == filter.Location);
        }

        if (!string.IsNullOrEmpty(filter.EmploymentType))
        {
            query = query.Where(j => j.EmploymentType == filter.EmploymentType);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(j => j.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Job>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize,
        };
    }

    public async Task<Job?> GetByIdAsync(Guid id)
    {
        return await _context.Jobs
            .Include(j => j.Requirement)
            .Include(j => j.Department)
            .Include(j => j.Position)
            .Include(j => j.HiringManager)
            .FirstOrDefaultAsync(j => j.Id == id);
    }

    public async Task<Job> CreateAsync(Job job)
    {
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        return job;
    }

    public async Task UpdateAsync(Job job)
    {
        _context.Jobs.Update(job);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.Jobs.FindAsync(id);
        if (entity != null)
        {
            _context.Jobs.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
