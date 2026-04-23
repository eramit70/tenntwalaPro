using System.Collections.Generic;
using System.Threading.Tasks;
using APSRA.Domain.Entities;

namespace APSRA.Application.Interfaces
{
    public interface ICompanyService
    {
        Task<IEnumerable<Company>> GetAllCompaniesAsync();
        Task<Company> GetCompanyByIdAsync(Guid id);
        Task<Guid> CreateCompanyAsync(Company company, string adminUsername, string adminPassword);
        Task UpdateCompanyAsync(Company company);
    }
}
