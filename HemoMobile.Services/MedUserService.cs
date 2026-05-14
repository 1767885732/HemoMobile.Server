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
    public class MedUserService : BaseService<MED_USER>
    {
        public MedUserService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public MED_USER Login(string userName, string password)
        {
            var query = this.FindEntities(u =>
                u.LOGIN_NAME.ToUpper() == userName.ToUpper()
                && u.LOGIN_PWD.ToUpper() == password.ToUpper());
            if (query.Any())
            {
                return query.First();
            }

            return null;
        }
    }
}
