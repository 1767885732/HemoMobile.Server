/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedPatientController.cs
// 文件功能描述：URR|KT/V|TS|MDRD控制器类
// 创建标识：刘配齐-2016-9-20
// 修改时间：
// 修改人：
// 修改描述：
----------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.ModelBinding;
using System.Web.Routing;
using HemoMobile.Entities;
using HemoMobile.SeedWork.Controller;
using HemoMobile.SeedWork.Repository;
using HemoMobile.SeedWork.Service;
using HemoMobile.Services;
using HemoMobile.UnitOfWork;
using System.Data;
using Hemo.IService;
using Hemo.IService.PatientSchedule;
using Hemo.Service;
using Hemo.Model;
using System.Text;
using Hemo.IService.Config;
using System.Configuration;
using Hemo.IService.Permission;
namespace HemoMobile.Server.Controllers
{
    public class MedEstimateSufficiencyController : BaseWebApiController<MED_ESTIMATE_SUFFICIENCY>
    {
        private IPatient _patientService = ServiceManager.Instance.PatientService;
        private MedEstimateSufficiencyService _service = new MedEstimateSufficiencyService(new HemoUnitOfWork());
        private IHemodialysis _hemoService = ServiceManager.Instance.HemodialysisService;
        public override IBaseService<MED_ESTIMATE_SUFFICIENCY> Service
        {
            get
            {
                return _service ?? (_service = new MedEstimateSufficiencyService(new HemoUnitOfWork()));
            }
        }

        /// <summary>
        /// 根据透析单号，评估类型，起止日期,获取评估列表信息
        /// </summary>
        /// <param name="hemoId"></param>
        /// <param name="flag"></param>
        /// <param name="beginDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedEstimateSufficiency/GetListByHemoIdandDate")]
        public string GetListByHemoIdandDate(string hemoId, string flag, string beginDate, string endDate )
        {
            string message = string.Empty;
            bool success = false;
            HemodialysisModel.MED_ESTIMATE_SUFFICIENCYDataTable dtSufficiency = null;
            if (!string.IsNullOrEmpty(beginDate) && string.IsNullOrEmpty(endDate))
            {
                message = "请选择结束日期!";
                success = true;
                return Utility.StringToJsonBySuccess(message,success);
              
            }
            if (string.IsNullOrEmpty(beginDate) && !string.IsNullOrEmpty(endDate))
            {
                message = "请选择开始日期!";
                success = true;
                return Utility.StringToJsonBySuccess(message, success); 
            }

            if (string.IsNullOrEmpty(beginDate) && string.IsNullOrEmpty(endDate))
            {
                dtSufficiency = _hemoService.GetEstimateSufficiencyByHemoId(hemoId, flag.ToString());
                return Utility.DataTableToJsonBySuccess(dtSufficiency);
            }

            if (!string.IsNullOrEmpty(beginDate) && !string.IsNullOrEmpty(endDate))
            {
                dtSufficiency = _hemoService.GetEstimateSufficiencyByHemoIdAndDate(hemoId, flag.ToString(),Utility.CDate(beginDate),Utility.CDate(endDate));
                return Utility.DataTableToJsonBySuccess(dtSufficiency);
            }
            return null;       
        }
        /// <summary>
        /// 根据ID删除评估信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/MedEstimateSufficiency/DeleteMedEstimateSufficiencyById")]
        public string DeleteMedEstimateSufficiencyById(string id)
        {
            int result = _hemoService.DeleteEstimateSufficiencyById(id);
            return Utility.StringToJsonBySuccess(result.ToString(), true);
        }

        /// <summary>
        /// 根据透析单号，评估类型，保存评估信息
        /// </summary>
        /// <param name="flag"></param>
        /// <param name="hemoId"></param>
        /// <param name="estimateSufficiency"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedEstimateSufficiency/SaveData")]
        public string SaveData(string flag, string hemoId, MED_ESTIMATE_SUFFICIENCY estimateSufficiency)
        {
            bool isAdd = false;
            string message = string.Empty;
            if (string.IsNullOrEmpty(estimateSufficiency.ID ))
            {
              isAdd  =true;
            }
            HemodialysisModel.MED_ESTIMATE_SUFFICIENCYDataTable dtSufficiency = null;
            dtSufficiency = new HemodialysisModel.MED_ESTIMATE_SUFFICIENCYDataTable();
            if (isAdd)
            {
                estimateSufficiency.ID = Guid.NewGuid().ToString();
                estimateSufficiency.HEMODIALYSIS_ID = hemoId;
                estimateSufficiency.CREATE_DATE = DateTime.Now;
                estimateSufficiency.IS_DELETE ="0";
                estimateSufficiency.FLAG= flag;         
            }
            if (flag == "0")
            {
                dtSufficiency[0].BEFORE_BLOODUREA = Utility.CDecimal(estimateSufficiency.BEFORE_BLOODUREA);
                dtSufficiency[0].AFTER_BLOODUREA = Utility.CDecimal(estimateSufficiency.AFTER_BLOODUREA);
                dtSufficiency[0].TIME = Utility.CDecimal(estimateSufficiency.TIME);
                dtSufficiency[0].UF = Utility.CDecimal(estimateSufficiency.UF);
                dtSufficiency[0].WEIGHT = Utility.CDecimal(estimateSufficiency.WEIGHT);
                dtSufficiency[0].SPKT_V = Utility.CDecimal(estimateSufficiency.SPKT_V);
                dtSufficiency[0].URR = Utility.CDecimal(estimateSufficiency.URR) / 100;
            }
            else if (flag == "1")
            {
                dtSufficiency[0].SI = Utility.CDecimal(estimateSufficiency.SI);
                dtSufficiency[0].TIBC = Utility.CDecimal(estimateSufficiency.TIBC);
                dtSufficiency[0].TS = Utility.CDecimal(estimateSufficiency.TS) / 100;
            }
            else
            {
                dtSufficiency[0].SCR = Utility.CDecimal(estimateSufficiency.SCR);
                dtSufficiency[0].AGE = Utility.CDecimal(estimateSufficiency.AGE);
                dtSufficiency[0].WEIGHT = Utility.CDecimal(estimateSufficiency.WEIGHT);
                dtSufficiency[0].IS_FEMALE = estimateSufficiency.IS_FEMALE;
                dtSufficiency[0].IS_BLACK = estimateSufficiency.IS_BLACK;
                dtSufficiency[0].GFR = Utility.CDecimal(estimateSufficiency.GFR);
                dtSufficiency[0].CCR = Utility.CDecimal(estimateSufficiency.CCR);
            }
            int result = _hemoService.SaveEstimateSufficiency(dtSufficiency);
            if (result > 0) { message = "成功"; } else { message = "失败"; }
            return Utility.StringToJsonBySuccess(message, true);
        }

    }
}
