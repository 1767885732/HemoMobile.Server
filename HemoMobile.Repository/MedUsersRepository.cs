// 作者：mj.zhou
// 时间：2014-02-17 13:28
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HemoMobile.Entities;
using HemoMobile.SeedWork.Repository;
using HemoMobile.SeedWork.UnitOfWork;

namespace HemoMobile.Repository
{
    public class MedUsersRepository:BaseReposistory<MED_USERS>
    {
        public MedUsersRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
