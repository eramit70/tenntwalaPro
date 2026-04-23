using APSRA.Application.Interfaces;
using APSRA.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APSRA.Application.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CompanyService(IApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IEnumerable<Company>> GetAllCompaniesAsync()
        {
            return await _context.Companies.ToListAsync();
        }

        public async Task<Company> GetCompanyByIdAsync(Guid id)
        {
            return await _context.Companies.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Guid> CreateCompanyAsync(Company company, string adminUsername, string adminPassword)
        {
            company.Id = Guid.NewGuid();
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            var user = new ApplicationUser
            {
                UserName = adminUsername,
                Email = adminUsername + "@local.com",
                FullName = "Company Administrator",
                CompanyId = company.Id,
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, adminPassword);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "CompanyAdmin");
            }
            else
            {
                // Simple error handling for now - in production, handle Identity errors properly
                throw new Exception($"Failed to create company admin: {string.Join(", ", result.Errors)}");
            }

            return company.Id;
        }

        public async Task UpdateCompanyAsync(Company company)
        {
            _context.Companies.Update(company);
            await _context.SaveChangesAsync();
        }
    }
}
