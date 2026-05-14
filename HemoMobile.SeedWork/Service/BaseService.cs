using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using HemoMobile.SeedWork.Entity;
using HemoMobile.SeedWork.Log;
using HemoMobile.SeedWork.Repository;
using HemoMobile.SeedWork.UnitOfWork;

namespace HemoMobile.SeedWork.Service
{
    public class BaseService<T> : IBaseService<T> where T : class, IEntity
    {
        private IUnitOfWork _unitOfWork;
        public BaseService(IUnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException("unitOfWork不能为空");
            }

            _unitOfWork = unitOfWork;
            Repository = new BaseReposistory<T>(_unitOfWork);
        }

        /// <summary>
        /// 实体的仓储
        /// </summary>
        public IRepository<T> Repository { get; set; }

        /// <summary>
        /// Get all entities
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<T> GetAll()
        {
            return Repository.GetAll();
        }

        /// <summary>
        /// Get entity by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual T GetById(string id)
        {
            return Repository.Get(id);
        }

        /// <summary>
        /// create an entity
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        public virtual T PostEntity(T t)
        {
            try
            {
                var item = Repository.Add(t);
                Repository.UnitOfWork.Commit();
                return item;
            }
            catch (Exception exc)
            {
                LogHelper.Logger.LogError("提交失败", exc);
                throw;
            }

        }

        /// <summary>
        /// update an entity
        /// </summary>
        /// <param name="t"></param>
        public virtual void PutEntity(T t)
        {
            try
            {
                Repository.Update(t);
                Repository.UnitOfWork.Commit();
            }
            catch (Exception exc)
            {
                LogHelper.Logger.LogError("提交失败", exc);
                throw;
            }
        }

        /// <summary>
        /// delete an entity
        /// </summary>
        /// <param name="id"></param>
        public virtual void DeleteEntity(string id)
        {
            try
            {
                Repository.Remove(id);
                Repository.UnitOfWork.Commit();
            }
            catch (Exception exc)
            {
                LogHelper.Logger.LogError("提交失败", exc);
                throw;
            }
        }

        /// <summary>
        /// Find by expression
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public IEnumerable<T> FindEntities(Expression<Func<T, bool>> expression)
        {
            return Repository.FindEntities(expression);
        }
    }
}
