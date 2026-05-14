// 作者：mj.zhou
// 时间：2014-02-18 10:28
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HemoMobile.Entities;
using HemoMobile.SeedWork.UnitOfWork;

namespace HemoMobile.UnitOfWork
{
    public class HemoUnitOfWork : hemo,IUnitOfWork
    {
        public void Commit()
        {
            this.SaveChanges();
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
