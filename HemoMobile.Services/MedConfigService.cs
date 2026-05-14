/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedConfigService.cs
// 文件功能描述：血液透析配置服务类
// 创建标识：吕志强-2014-5-23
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
    public class MedConfigService : BaseService<MED_COMMON_ITEMLIST>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public MedConfigService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {

        }

        /// <summary>
        /// 获取血透配置数据列表
        /// </summary>
        /// <param name="type"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public List<MED_COMMON_ITEMLIST> GetConfigList(string type, string status)
        {
            var query = base.FindEntities(i => i.ITEM_TYPE == type && i.STATUS == status);
            if (query.Any())
            {
                return query.ToList();
            }
            return null;
        }


       
    }
}
