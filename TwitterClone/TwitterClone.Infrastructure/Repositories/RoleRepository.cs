using Microsoft.EntityFrameworkCore;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;
using TwitterClone.Infrastructure.Persistence;

namespace TwitterClone.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private TwitterCloneDbContext _dbContext;
        public RoleRepository(TwitterCloneDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void AddRolePermission(RolePermission rolePermission)
        {
            _dbContext.RolePermissions.Add(rolePermission);
            _dbContext.SaveChanges();
        }

        public List<Role> GetAllRoles()
        {
            return _dbContext.Roles
                             .Include(r => r.RolePermissions)
                                .ThenInclude(rp => rp.Permission)
                             .AsNoTracking()
                             .ToList();
        }

        public Role? GetRoleByRoleName(string name)
        {
            var role = _dbContext.Roles
                                    .Include(r => r.RolePermissions)
                                       .ThenInclude(rp => rp.Permission)
                                    .SingleOrDefault(r => r.RoleNames == name);
            return role;
        }
    }
}
