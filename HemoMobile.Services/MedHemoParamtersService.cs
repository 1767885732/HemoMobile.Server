/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedConfigService.cs
// 文件功能描述：血液透析治疗参数服务类
// 创建标识：刘超-2014-6-19
// 修改时间：
// 修改人：
// 修改描述：
----------------------------------------------------------------*/
using HemoMobile.Entities;
using HemoMobile.SeedWork.Service;
using HemoMobile.SeedWork.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace HemoMobile.Services
{
    public class MedHemoParamtersService : BaseService<MED_HEMODIALYSIS_PARAMETERS>
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        public MedHemoParamtersService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {

        }
    }
}
