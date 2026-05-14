using Hemo.IService.Config;
using Hemo.Service;
using Hemo.Utilities;
using HemoMobile.SeedWork.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HemoMobile.Server.Controllers
{
    public class MedVascularAccessController : ApiController
    {
        private IHemodialysis hemoService = ServiceManager.Instance.HemodialysisService;

        /// <summary>
        /// 根据透析编号获取患者血管通路
        /// </summary>
        /// <param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/VascularAccess/GetPatientVasularAccessByHemoId")]
        public string GetPatientVasularAccessByHemoId(string hemoId)
        {
            string result = string.Empty;

            try
            {
                LogHelper.Logger.LogInfo("开始调用GetPatientVasularAccessByHemoId...");
                Hemo.Model.HemoModel.MED_VASCULAR_ACCESSDataTable dtResult = hemoService.GetPatientVasular_AccessDt(hemoId);

                if (dtResult == null || dtResult.Rows.Count == 0)
                {
                    LogHelper.Logger.LogInfo("获取患者血管通路为空");
                }

                result = Utility.DataTableToJsonBySuccess(dtResult);
            }
            catch (Exception ex)
            {
                LogHelper.Logger.LogError("获取患者血管通路失败", ex);
            }

            return result;
        }
    }
}
