// 作者：mj.zhou
// 时间：2014-02-17 13:28
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HemoMobile.SeedWork.Log;

namespace HemoMobile.SeedWork.UnitOfWork
{
    public class BaseUnitOfWork : DbContext, IUnitOfWork
    {
        public BaseUnitOfWork(string connStr) : base( connStr)
        {

        }

        public void Commit()
        {
            try
            {
                this.SaveChanges();
            }
            catch (Exception exc)
            {
                LogHelper.Logger.LogError("提交失败",exc);
                throw;
            }
        }

        public void RollbackChanges()
        {
            base.ChangeTracker.Entries()
                   .ToList()
                   .ForEach(entry => entry.State = EntityState.Unchanged);
        }

        public IDbSet<TEntity> CreateSet<TEntity>() where TEntity : class
        {
            return base.Set<TEntity>();
        }
    }
}
