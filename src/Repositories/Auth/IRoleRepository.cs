using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRoleRepository
{
    Task<IEnumerable<Role>> GetAllAsync(bool? status = null);

    Task<Role?> GetByIdAsync(Guid id);

    Task<Role> CreateAsync(Role role);

    Task UpdateAsync(Role role);
}
