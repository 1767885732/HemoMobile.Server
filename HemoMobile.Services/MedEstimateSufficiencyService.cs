/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedEstimateSufficiencyService.cs
// 文件功能描述：URR|KT/V|TS|MDRD服务类
// 创建标识：刘配齐-2016-9-26
// 修改时间：
// 修改人：
// 修改描述：
----------------------------------------------------------------*/
using System.Linq;
using HemoMobile.Entities;
using HemoMobile.SeedWork.Service;
using HemoMobile.SeedWork.UnitOfWork;

namespace HemoMobile.Services
{
    public class MedEstimateSufficiencyService : BaseService<MED_ESTIMATE_SUFFICIENCY>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="unitOfWork"></param>
        public MedEstimateSufficiencyService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

    }
}
