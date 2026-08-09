using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPositionRepository
{
    Task<PagedResult<Position>> GetPagedAsync(Guid? departmentId, string? search, bool? status, int page, int pageSize);

    Task<Position?> GetByIdAsync(Guid id);

    Task<Position> CreateAsync(Position position);

    Task UpdateAsync(Position position);

    Task<bool> ExistsByCodeAsync(string code);

    Task<bool> ExistsAsync(Guid id);
}
