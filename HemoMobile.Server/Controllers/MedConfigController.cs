/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedConfigController.cs
// 文件功能描述：血液透析配置控制器类
// 创建标识：吕志强-2014-5-23
// 修改时间：
// 修改人：
// 修改描述：
----------------------------------------------------------------*/

using Hemo.IService.Config;
using Hemo.Service;
using HemoMobile.Entities;
using HemoMobile.SeedWork.Controller;
using HemoMobile.SeedWork.Service;
using HemoMobile.Services;
using HemoMobile.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Data;
using Hemo.IService.Machine;


namespace HemoMobile.Server.Controllers
{
    public class MedConfigController : BaseWebApiController<MED_COMMON_ITEMLIST>
    {
        private MedConfigService _service = new MedConfigService(new HemoUnitOfWork());
        private IConfig _configService = ServiceManager.Instance.ConfigService;
        private IMachine _machineService = ServiceManager.Instance.MachineService;

        public override IBaseService<MED_COMMON_ITEMLIST> Service
        {
            get
            {
                return _service ?? (_service = new MedConfigService(new HemoUnitOfWork()));
            }
        }


        /// <summary>
        /// 根据状态和类型得到基础数据Json列表
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/Config/GetConfigList")]
        public string GetConfigList(string type, string status)
        {
            string result = string.Empty;
            DataTable dt = _configService.GetConfigList(string.Empty, string.Empty, type, status);

            //try
            //{
            //    if (type.Equals("透析机"))
            //    {
            //        DataTable dtMachine = _machineService.GetNewMachineList();
            //        if (dtMachine != null && dtMachine.Rows.Count > 0)
            //        {
            //            foreach (DataRow rowMachine in dtMachine.Rows)
            //            {
            //                if (dt.Select(string.Format("ITEM_NAME='{0}'", rowMachine["MACHINE_MODEL"])).Count() == 0)
            //                {
            //                    DataRow newRow = dt.NewRow();
            //                    newRow["ITEM_ID"] = rowMachine["MACHINE_MODEL"];
            //                    newRow["ITEM_NAME"] = rowMachine["MACHINE_MODEL"];
            //                    newRow["ITEM_TYPE"] = "透析机";
            //                    dt.Rows.Add(newRow);
            //                    dt.AcceptChanges();
            //                }
            //            }
            //        }
            //    }
            //}
            //catch { }

            result = Utility.DataTableToJsonBySuccess(dt);
            return result;
        }
    }
}