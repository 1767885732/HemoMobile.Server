/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedCureDrugController.cs
// 文件功能描述：长期医嘱控制器类
// 创建标识：刘配齐-2016-9-22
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
using HemoMobile.SeedWork.Log;

namespace HemoMobile.Server.Controllers
{
    public class MedCureLongDrugController : BaseWebApiController<MED_CURE_LONGDRUG>
    {
        private IHemodialysis _hemodialysisService = ServiceManager.Instance.HemodialysisService;
        private MedCureLongDrugService _service = new MedCureLongDrugService(new HemoUnitOfWork());
        private IHemodialysis _objHemodialysisService = ServiceManager.Instance.HemodialysisService;
        public override IBaseService<MED_CURE_LONGDRUG> Service
        {
            get
            {
                return _service ?? (_service = new MedCureLongDrugService(new HemoUnitOfWork()));
            }
        }
        /// <summary>
        /// 根据透析单编码获取长期医嘱列表
        /// </summary>
        /// <param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/CureLongDrug/GetCureLongDrugListByHemoId")]
        public string GetCureLongDrugListByHemoId(string hemoId)
        {
            string result = string.Empty;
            HemodialysisModel.MED_CURE_LONGDRUGDataTable longDrugDt = null;
            longDrugDt = _objHemodialysisService.GetLongCureDrugByHemoID(hemoId);
            result = Utility.DataTableToJsonBySuccess(longDrugDt as DataTable);
            return result;
        }

        /// <summary>
        /// 保存长期医嘱
        /// </summary>
        /// <param name="cureLongDrug"></param>
        /// <param name="hemoId"></param>
        /// <param name="patientID"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/CureLongDrug/SaveCureLongDrug")]
        public string SaveCureLongDrug(MED_CURE_LONGDRUG cureLongDrug, string hemoId, string patientID)
        {
            int result = 0;
            bool success = false;
            string message = string.Empty;
            HemodialysisModel.MED_CURE_LONGDRUGDataTable longDrugDtl = null;
            HemodialysisModel.MED_CURE_LONGDRUGDataTable longDrugDt = null;
            DataRow drLongDrug;

            bool isAddDrug = false;
            if (string.IsNullOrEmpty(cureLongDrug.CURE_DRUG_ID))
            {
                isAddDrug = true;
            }

            if (cureLongDrug != null)
            {
                longDrugDtl = _objHemodialysisService.GetLongCureDrugByHemoID(hemoId);
                if (longDrugDtl != null && longDrugDtl.Rows.Count > 0)
                {
                    longDrugDt = Utility.GetSubTable(longDrugDtl as DataTable, "CURE_DRUG_ID=" + cureLongDrug.CURE_DRUG_ID) as HemodialysisModel.MED_CURE_LONGDRUGDataTable;
                }

                if (longDrugDt == null)
                {
                    longDrugDt = new HemodialysisModel.MED_CURE_LONGDRUGDataTable();
                }

                if (longDrugDt != null && longDrugDt.Rows.Count > 0)
                {
                    LogHelper.Logger.LogInfo("执行编辑动作");
                    drLongDrug = longDrugDt[0];
                }
                else
                {
                    LogHelper.Logger.LogInfo("执行新增动作");
                    drLongDrug = longDrugDt.NewRow();
                }

                if (string.IsNullOrEmpty(cureLongDrug.CURE_DRUG_ID))
                {
                    cureLongDrug.CURE_DRUG_ID = System.Guid.NewGuid().ToString();
                }

                drLongDrug["CURE_DRUG_ID"] = cureLongDrug.CURE_DRUG_ID;
                drLongDrug["DRUG_CODE"] = cureLongDrug.DRUG_CODE;
                drLongDrug["DRUG_NAME"] = cureLongDrug.DRUG_NAME;
                drLongDrug["CREATE_DATE"] = cureLongDrug.CREATE_DATE;
                if (string.IsNullOrEmpty(cureLongDrug.HEMODIALYSIS_ID))
                {
                    cureLongDrug.HEMODIALYSIS_ID = hemoId;
                }

                if (string.IsNullOrEmpty(cureLongDrug.PATIENT_ID))
                {
                    cureLongDrug.PATIENT_ID = patientID;
                }
                string com_NO = _objHemodialysisService.GetOrderComNo();
                cureLongDrug.COM_NO = com_NO;
                drLongDrug["HEMODIALYSIS_ID"] = cureLongDrug.HEMODIALYSIS_ID;
                drLongDrug["PATIENT_ID"] = cureLongDrug.PATIENT_ID;
                drLongDrug["COM_NO"] = cureLongDrug.COM_NO;
                drLongDrug["COM_SUB_NO"] = "1";
                drLongDrug["DRUG_TIMES"] = cureLongDrug.DRUG_TIMES;
                drLongDrug["STATUS"] = "0";//临时用药新开立状态
                //隐含的东西
                drLongDrug["DOSAGE"] = cureLongDrug.DOSAGE;
                drLongDrug["DOSAGE_UNITS"] = cureLongDrug.DOSAGE_UNITS;
                drLongDrug["REMARK"] = cureLongDrug.REMARK;
                drLongDrug["DOCTOR_ID"] = cureLongDrug.DOCTOR_ID;
                drLongDrug["DRUG_MODE"] = cureLongDrug.DRUG_MODE;
                drLongDrug["DRUG_TIMETYPE"] = cureLongDrug.DRUG_TIMETYPE;
                drLongDrug["DRUG_DAYS"] = cureLongDrug.DRUG_DAYS;

                if (longDrugDt.Rows.Count == 0)
                {
                    longDrugDt.Rows.Add(drLongDrug);
                }
                result = _objHemodialysisService.SaveCureLongDrug(longDrugDt);

                //长期医嘱保存后
                if (drLongDrug["DRUG_DAYS"].ToString().IndexOf(ConvertWeekToInt(System.DateTime.Now.DayOfWeek.ToString())) > -1 && isAddDrug)
                {
                    DataTable dtshort;
                    dtshort = new DataTable();
                    dtshort.Rows[0]["DRUG_CODE"] = drLongDrug["DRUG_CODE"];
                    dtshort.Rows[0]["DRUG_NAME"] = drLongDrug["DRUG_NAME"];
                    dtshort.Rows[0]["CREATE_DATE"] = drLongDrug["CREATE_DATE"];
                    dtshort.Rows[0]["HEMODIALYSIS_ID"] = drLongDrug["HEMODIALYSIS_ID"];
                    dtshort.Rows[0]["PATIENT_ID"] = drLongDrug["PATIENT_ID"];
                    dtshort.Rows[0]["COM_NO"] = drLongDrug["COM_NO"];
                    dtshort.Rows[0]["COM_SUB_NO"] = drLongDrug["COM_SUB_NO"]; ;
                    dtshort.Rows[0]["STATUS"] = "0";//临时用药新开立状态
                    dtshort.Rows[0]["drug_days"] = string.Empty;
                    result = _objHemodialysisService.SaveCureDrug((HemodialysisModel.MED_CURE_DRUGDataTable)dtshort);
                    //长期医嘱生成临时医嘱后进行存储过程日志生成。确保存储过程不再去生成此条临时医嘱
                    //获取是否已经有生成日志，如果有日志就不再写入不然就要写入。
                    int k = _objHemodialysisService.ExecuteProLogInfos();
                }
            }
            else
            {
                LogHelper.Logger.LogInfo("要保存的长期医嘱信息为空");
            }
            if (result.ToString() == "1")
            {
                message = "长期医嘱信息保存成功";
                success = true;
            }
            else
            {
                message = "长期医嘱信息保存失败";
                success = true;
            }
            return Utility.StringToJsonBySuccess(message, success);
        }


        private string ConvertWeekToInt(string dayofweek)
        {
            string returnStr = string.Empty;
            switch (dayofweek.ToUpper())
            {
                case "MONDAY":
                    returnStr = "1";
                    break;
                case "TUESDAY":
                    returnStr = "2";
                    break;
                case "WENDENSDAY":
                    returnStr = "3";
                    break;
                case "THURSDAY":
                    returnStr = "4";
                    break;
                case "FRIDAY":
                    returnStr = "5";
                    break;
                case "SATURDAY":
                    returnStr = "6";
                    break;
                case "SUNDAY":
                    returnStr = "7";
                    break;
            }
            return returnStr;

        }


       
    }
}
