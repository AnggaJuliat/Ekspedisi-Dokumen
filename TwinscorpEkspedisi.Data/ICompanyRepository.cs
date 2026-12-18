using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Models;

namespace TwinscorpEkspedisi.Data
{
    public interface ICompanyRepository
    {
        List<CompanyModels> GetCompanyAll();

        bool CreateCompany(CompanyModels companyModels);

        bool UpdateCompany(CompanyModels companyModels);

        string DeleteCompany(string id);

    }
}
