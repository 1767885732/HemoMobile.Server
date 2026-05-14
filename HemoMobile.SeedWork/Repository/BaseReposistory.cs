// 作者：mj.zhou
// 时间：2014-02-17 13:28
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using HemoMobile.SeedWork.Entity;
using HemoMobile.SeedWork.UnitOfWork;

namespace HemoMobile.SeedWork.Repository
{
    public class BaseReposistory<TEntity> : IRepository<TEntity> where TEntity : class ,IEntity
    {
        private IUnitOfWork _unitOfWork;
        public BaseReposistory(IUnitOfWork unitOfWork)
        {
            if (unitOfWork==null)
            {
                throw  new ArgumentNullException("unitOfWork不能为空");
            }

            _unitOfWork = unitOfWork;
        }

        public IUnitOfWork UnitOfWork
        {
            get
            {
                return _unitOfWork;
            }
        }

        public virtual IEnumerable<TEntity> GetAll()
        {
            return this.GetDbSet();
        }

        public virtual TEntity Get(string id)
        {
            return this.GetDbSet().Find(id);
        }

        public virtual TEntity Add(TEntity entity)
        {
            return this.GetDbSet().Add(entity);
        }

        public virtual void Remove(string id)
        {
            var entity = Get(id);
            this.GetDbSet().Remove(entity);
        }

        public virtual void Update(TEntity entity)
        {
            this.GetDbSet().AddOrUpdate(entity);
        }

        public virtual IEnumerable<TEntity> FindEntities(Expression<Func<TEntity, bool>> expression)
        {
            return this.GetDbSet().Where(expression);
        }

        protected IDbSet<TEntity> GetDbSet()
        {
            return _unitOfWork.CreateSet<TEntity>();
        }
    }
}
