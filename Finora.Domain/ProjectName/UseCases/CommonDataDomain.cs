using Finora.Domain.ProjectName.Models;
using Finora.Domain.ProjectName.Ports.Driven.DB;
using Finora.Domain.ProjectName.Ports.Driving;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finora.Domain.ProjectName.UseCases
{
    internal class CommonDataDomain : ICommonDataDomain
    {

        private readonly ICommonDataRepo commonDataRepo;

        public CommonDataDomain(ICommonDataRepo commonDataRepo)
        {       

        }

        public int Add(CommonDataModel model)
        {
            throw new NotImplementedException();
        }

        public Task<CommonDataModel> GetCommonData()
        {
            return null;
        }
    }
}
