using Microsoft.EntityFrameworkCore;
using PractLibrary.DTOs;
using PractLibrary.Contexts;
using PractLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PractLibrary.Services
{
    public class RoleService(PractWorkDbContext practWorkDbContext)
    {

        public async Task<List<RoleDto>?> GetRoleDtosAsync()
            => await practWorkDbContext.Roles
                .Select(u => new RoleDto
                {
                    Id = u.Id,
                    Name = u.Name
                })
                .ToListAsync();
    }
}
