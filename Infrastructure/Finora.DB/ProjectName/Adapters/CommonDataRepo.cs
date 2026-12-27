using Microsoft.EntityFrameworkCore;
using Finora.DB.ProjectName.Entities;
using Finora.Domain.ProjectName.Models.Entities;
using Finora.Domain.ProjectName.Ports.Driven.DB.Repo;
using Finora.Domain.ProjectName.Ports.Driven.DB.Utils;

namespace Finora.DB.ProjectName.Adapters
{
    public class CommonDataRepo : ICommonDataRepo
    {
        private ProjectNameDbContext _dbContext;

        public CommonDataRepo(ProjectNameDbContext dbContext) 
        {
            this._dbContext = dbContext;            
        }

        public void Add(CommonData model)
        {
            var entity = new CommonDataEntity();
            entity.Tag = model.Tag;
            entity.ID = model.ID;
            entity.Caption = model.Caption;
            entity.FixID = model.FixID;

            _dbContext.CommonDatas.Add(entity);
        }

        public IEnumerable<CommonData> GetCommonData(Domain.ProjectName.Util.PaginationInput paginationInput)
        {
            var result = _dbContext
                .CommonDatas
                .Skip((paginationInput.PageIndex - 1) * paginationInput.PageSize)
                .Take(paginationInput.PageSize)
                .AsNoTracking()
                .ToList()
                .Select(a => new CommonData()
            {
                ID = a.ID,
                Caption = a.Caption,
                FixID = a.FixID,
                Tag = a.Tag
            });

            return result;

        }
    }
}

