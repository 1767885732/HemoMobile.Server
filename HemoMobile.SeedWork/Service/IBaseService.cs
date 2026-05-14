using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using HemoMobile.SeedWork.Entity;
using HemoMobile.SeedWork.Repository;

namespace HemoMobile.SeedWork.Service
{
    public interface IBaseService<T> where T:IEntity
    {
        /// <summary>
        /// 实体的仓储
        /// </summary>
        IRepository<T> Repository { get; set; }

        /// <summary>
        /// Get all entities
        /// </summary>
        /// <returns></returns>
        IEnumerable<T> GetAll();

        /// <summary>
        /// Get entity by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        T GetById(string id);

        /// <summary>
        /// create an entity
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        T PostEntity(T t);

        /// <summary>
        /// update an entity
        /// </summary>
        /// <param name="t"></param>
        void PutEntity(T t);

        /// <summary>
        /// delete an entity
        /// </summary>
        /// <param name="id"></param>
        void DeleteEntity(string id);

        /// <summary>
        /// FIND By expression
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        IEnumerable<T> FindEntities(Expression<Func<T, bool>> expression);
    }
}
