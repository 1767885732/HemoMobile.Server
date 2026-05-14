// 作者：mj.zhou
// 时间：2014-02-20 9:57

using System.Linq;
using HemoMobile.Entities;
using HemoMobile.SeedWork.Service;
using HemoMobile.SeedWork.UnitOfWork;

namespace HemoMobile.Services
{
    /// <summary>
    /// MedUser的业务类
    /// 继承BaseService的话默认实现了CRUD操作
    /// </summary>
    public class MedHemoRecipeService : BaseService<MED_HEMO_RECIPE>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="unitOfWork"></param>
        public MedHemoRecipeService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

    }
}
