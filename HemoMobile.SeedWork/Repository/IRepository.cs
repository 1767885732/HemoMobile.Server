// 作者：mj.zhou
// 时间：2014-02-17 13:28
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using HemoMobile.SeedWork.Entity;
using HemoMobile.SeedWork.UnitOfWork;

namespace HemoMobile.SeedWork.Repository
{
    public interface IRepository<TEntity>  where TEntity : IEntity
    {
        IUnitOfWork UnitOfWork { get; }
        IEnumerable<TEntity> GetAll();
        TEntity Get(string id);
        TEntity Add(TEntity entity);
        void Remove(string id);
        void Update(TEntity entity);
        IEnumerable<TEntity> FindEntities(Expression<Func<TEntity, bool>> expression);
    }
}
