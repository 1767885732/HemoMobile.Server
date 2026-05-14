// 作者：mj.zhou
// 时间：2014-02-17 13:28
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using HemoMobile.SeedWork.Entity;
using HemoMobile.SeedWork.Log;
using HemoMobile.SeedWork.Repository;
using HemoMobile.SeedWork.Service;

namespace HemoMobile.SeedWork.Controller
{
    /// <summary>
    /// web api controller的基类，默认实现CRUD操作
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BaseWebApiController<T> : ApiController, IWebApiController<T> where T : IEntity
    {
        public abstract IBaseService<T> Service { get;  }

        /// <summary>
        /// Get all entities
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<T> GetAll()
        {
            return Service.GetAll();
        }

        /// <summary>
        /// Get entity by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual T GetById(string id)
        {
            return Service.GetById(id);
        }

        /// <summary>
        /// create an entity
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        public virtual T PostEntity(T t)
        {
            return Service.PostEntity(t);
        }

        /// <summary>
        /// update an entity
        /// </summary>
        /// <param name="t"></param>
        public virtual void PutEntity(T t)
        {
            Service.PutEntity(t);
        }

        /// <summary>
        /// delete an entity
        /// </summary>
        /// <param name="id"></param>
        public virtual void DeleteEntity(string id)
        {
            Service.DeleteEntity(id);
        }

    }
}
