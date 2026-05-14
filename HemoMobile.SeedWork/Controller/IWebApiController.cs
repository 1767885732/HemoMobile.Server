using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using HemoMobile.SeedWork.Entity;
using HemoMobile.SeedWork.Repository;
using HemoMobile.SeedWork.Service;

namespace HemoMobile.SeedWork.Controller
{
    public interface IWebApiController<T> where T : IEntity
    {

        /// <summary>
        /// 业务对象
        /// </summary>
        IBaseService<T> Service { get;  }

       
    }
}