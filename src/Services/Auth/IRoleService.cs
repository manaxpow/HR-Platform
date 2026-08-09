using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRoleService
{
    Task<IEnumerable<RoleResponse>> GetAllRolesAsync(bool? status = null);

    Task<RoleResponse> GetRoleByIdAsync(Guid id);

    Task<RoleResponse> CreateRoleAsync(CreateRoleRequest request);

    Task<RoleResponse> UpdateRoleAsync(Guid id, UpdateRoleRequest request);
}
