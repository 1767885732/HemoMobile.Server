// 作者：mj.zhou
// 时间：2014-02-17 13:28
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HemoMobile.SeedWork.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IDbSet<TEntity> CreateSet<TEntity>() where TEntity : class;
        void Commit();
        void RollbackChanges();
    }
}
