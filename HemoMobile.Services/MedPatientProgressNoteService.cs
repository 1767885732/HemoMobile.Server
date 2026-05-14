/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedPatientProgressNoteService.cs
// 文件功能描述：病程记录单服务类
// 创建标识：刘配齐-2016-9-20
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
    public class MedPatientProgressNoteService : BaseService<MED_PATIENT_PROGRESS_NOTE>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public MedPatientProgressNoteService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {

        }
    }
}
