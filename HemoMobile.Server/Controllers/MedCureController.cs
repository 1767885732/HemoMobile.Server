/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedCureController.cs
// 文件功能描述：血液透析治疗单控制器类
// 创建标识：刘超-2014-7-22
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
    public class MedCureController : BaseWebApiController<MED_CURE_MAIN>
    {
        private IHemodialysis _hemodialysisService = ServiceManager.Instance.HemodialysisService;

        private MedCureService _service = new MedCureService(new HemoUnitOfWork());

        public override IBaseService<MED_CURE_MAIN> Service
        {
            get
            {
                return _service ?? (_service = new MedCureService(new HemoUnitOfWork()));
            }
        }

        /// <summary>
        /// 根据患者ID和治疗日期返回当天透析的治疗单数据
        /// </summary>
        /// <param name="hemoId">透析ID</param>
        /// <param name="date">日期</param>
        /// <returns>治疗单数量</returns>
        [HttpGet]
        [Route("Api/Cure/GetMainCureCount")]
        public string GetMainCureCount(string hemoId, string date)
        {
            int iCureCount = _hemodialysisService.GetMainCureCountByCreateDate(hemoId, Utility.CDate(date));
            return iCureCount > 0 ? Utility.StringToJsonBySuccess(iCureCount.ToString(), true) : Utility.StringToJsonBySuccess(iCureCount.ToString(), false);
        }

        /// <summary>
        /// 得到新生成的治疗单主键ID信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/Cure/GetNewCureID")]
        public string GetNewCureID()
        {
            string data = _hemodialysisService.GetNewCureID();
            return data.Length > 0 ? Utility.StringToJsonBySuccess(data, true) : Utility.StringToJsonBySuccess(data, false);
        }

        /// <summary>
        /// 通过透析ID得到净化次数
        /// </summary>
        /// <param name="hemoId">透析ID</param>
        /// <returns>净化次数</returns>
        [HttpGet]
        [Route("Api/Cure/GetCleanUpTimes")]
        public string GetCleanUpTimes(string hemoId)
        {
            string data = _hemodialysisService.GetCleanUpTimes(hemoId).ToString();
            if (data.Length > 0)
            {
                return "{\"SUCCESS\":\"TRUE\",\"DATA\":\"" + data + "\"}";
            }
            else
            {
                return "{\"SUCCESS\":\"FALSE\"}";
            }
        }

        /// <summary>
        /// 根据处方ID得到治疗单
        /// </summary>
        /// <param name="recipeId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/Cure/GetMainCureByRecipeId")]
        public string GetMainCureByRecipeId(string recipeId)
        {
            string result = string.Empty;
            try
            {
                DataTable dtCure = _hemodialysisService.GetMainCureByRecipeId(recipeId) as DataTable;
                DataTable dt = dtCure.Clone();

                if (dtCure.Rows.Count > 0)
                {
                    DataRow drCure = dtCure.Rows[0];
                    //drCure["DRY_WATER_VALUE"] = (drCure["DRY_WATER_VALUE"] != DBNull.Value && drCure["DRY_WATER_VALUE"].ToString() != "0") ? drCure["DRY_WATER_VALUE"].ToString() : (drCure["AFTER_DRY_WEIGHT"] != DBNull.Value && drCure["AFTER_DRY_WEIGHT"].ToString() != "0" ? (Utility.CDecimal(drCure["BEFORE_DRY_WEIGHT"].ToString()) - Utility.CDecimal(drCure["AFTER_DRY_WEIGHT"].ToString())).ToString() : "0");
                    drCure["MACHINE_ID"] = (drCure["MACHINE_ID"] == DBNull.Value || drCure["MACHINE_ID"].ToString() == string.Empty) ? drCure["MACHINE_NAME"] : drCure["MACHINE_ID"];
                    dt.ImportRow(drCure);
                    result = Utility.DataTableToJsonBySuccess(dt);
                }
                else
                {
                    result = Utility.DataTableToJsonBySuccess(dt);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Logger.LogError("根据处方ID获取治疗单失败", ex);
            }

            return result;
        }

        /// <summary>
        /// 根据治疗单ID得到治疗单
        /// </summary>
        /// <param name="cureId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/Cure/GetMainCureByCureId")]
        public string GetMainCureByCureId(string cureId)
        {
            string result = string.Empty;
            DataTable dt = new DataTable();
            dt = _hemodialysisService.GetMainCureByCureID(cureId) as DataTable;
            if (dt != null && dt.Rows.Count > 0)
            {
                //DataRow drCure = dt.Rows[0];
                //drCure["DRY_WATER_VALUE"] = drCure["DRY_WATER_VALUE"] != DBNull.Value ? drCure["DRY_WATER_VALUE"].ToString() : (drCure["AFTER_DRY_WEIGHT"] != DBNull.Value && drCure["AFTER_DRY_WEIGHT"].ToString() != "0" ? (Utility.CDecimal(drCure["BEFORE_DRY_WEIGHT"].ToString()) - Utility.CDecimal(drCure["AFTER_DRY_WEIGHT"].ToString())).ToString() : "0");
            }
            result = Utility.DataTableToJsonBySuccess(dt);
            return result;
        }

        /// <summary>
        /// 保存治疗单
        /// </summary>
        /// <param name="cureMain"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/Cure/SaveCureMain")]
        public string SaveCureMain(MED_CURE_MAIN cureMain)
        {
            int result = 0;
            bool success = false;
            HemodialysisModel.MED_CURE_MAINDataTable dtCureMain = null;
            DataRow drCureMain = null;

            if (cureMain != null)
            {
                try
                {
                    LogHelper.Logger.LogInfo("输入参数CURE_ID:" + cureMain.CURE_ID);
                    LogHelper.Logger.LogInfo("输入参数RECIPE_ID:" + cureMain.RECIPE_ID);
                    LogHelper.Logger.LogInfo("输入参数CALCIUM_ION:" + cureMain.CALCIUM_ION.ToString());
                    dtCureMain = _hemodialysisService.GetMainCureByCureID(cureMain.CURE_ID);

                    if (dtCureMain == null)
                    {
                        dtCureMain = new HemodialysisModel.MED_CURE_MAINDataTable();
                    }

                    if (dtCureMain.Rows.Count == 0)
                    {
                        drCureMain = dtCureMain.NewRow();
                    }
                    else
                    {
                        drCureMain = dtCureMain.Rows[0];
                    }

                    drCureMain["CURE_ID"] = cureMain.CURE_ID;
                    drCureMain["RECIPE_ID"] = cureMain.RECIPE_ID;
                    drCureMain["HEMODIALYSIS_ID"] = cureMain.HEMODIALYSIS_ID;
                    drCureMain["CALCIUM_ION"] = cureMain.CALCIUM_ION;
                    drCureMain["CURE_STATUS"] = cureMain.CURE_STATUS;
                    drCureMain["BLOOW_FLOW"] = cureMain.BLOOW_FLOW;
                    drCureMain["SODION"] = cureMain.SODION;
                    drCureMain["POTASSIUM_ION"] = cureMain.POTASSIUM_ION;
                    drCureMain["PURIFICATION_MODE"] = cureMain.PURIFICATION_MODE;
                    drCureMain["CLEAN_UP_TIMES"] = cureMain.CLEAN_UP_TIMES;
                    drCureMain["FREQUENCY_HOURS"] = cureMain.FREQUENCY_HOURS;
                    drCureMain["BEFORE_DRY_WEIGHT"] = cureMain.BEFORE_DRY_WEIGHT;
                    drCureMain["DRY_WATER_VALUE"] = cureMain.DRY_WATER_VALUE;
                    drCureMain["PRIMARY_DOCTOR"] = cureMain.PRIMARY_DOCTOR;
                    drCureMain["MACHINE_ID"] = cureMain.MACHINE_ID;
                    drCureMain["VASCULAR_ACCESS_ID"] = cureMain.VASCULAR_ACCESS_ID;
                    drCureMain["HEPARIN_SPECIES"] = cureMain.HEPARIN_SPECIES;
                    drCureMain["FIRST_HEPARIN"] = cureMain.FIRST_HEPARIN;
                    drCureMain["DOSIS_SUSTENTATIVA"] = cureMain.DOSIS_SUSTENTATIVA;
                    drCureMain["MACHINE_TYPE"] = cureMain.MACHINE_TYPE;
                    drCureMain["PURIFIER_NAME"] = cureMain.PURIFIER_NAME;
                    drCureMain["PURIFIER_M2"] = cureMain.PURIFIER_M2;
                    drCureMain["BIRCARBONATE"] = cureMain.BIRCARBONATE;
                    drCureMain["CURE_CREATE_DATE"] = cureMain.CURE_CREATE_DATE;
                    drCureMain["FILTRATION_DISPLACEMENT_LIQUID"] = cureMain.FILTRATION_DISPLACEMENT_LIQUID;
                    drCureMain["FIRST_DRUG_UNIT"] = cureMain.FIRST_DRUG_UNIT;
                    drCureMain["SECOND_DRUG_UNIT"] = cureMain.SECOND_DRUG_UNIT;
                    drCureMain["FREQUENCY_MINUTE"] = cureMain.FREQUENCY_MINUTE;

                    drCureMain["AFTER_DIASTOLIC_PRESSURE"] = cureMain.AFTER_DIASTOLIC_PRESSURE;
                    drCureMain["AFTER_DRY_WEIGHT"] = cureMain.AFTER_DRY_WEIGHT;
                    drCureMain["AFTER_HEART_RATE"] = cureMain.AFTER_HEART_RATE;
                    drCureMain["AFTER_SYSTOLIC_PRESSURE"] = cureMain.AFTER_SYSTOLIC_PRESSURE;
                    drCureMain["AFTER_TEMPERATURE"] = cureMain.AFTER_TEMPERATURE;
                    drCureMain["AMYLACEUM"] = cureMain.AMYLACEUM;
                    drCureMain["BEFORE_DIASTOLIC_PRESSURE"] = cureMain.BEFORE_DIASTOLIC_PRESSURE;
                    drCureMain["BEFORE_HEART_RATE"] = cureMain.BEFORE_HEART_RATE;
                    drCureMain["BEFORE_SYSTOLIC_PRESSURE"] = cureMain.BEFORE_SYSTOLIC_PRESSURE;
                    drCureMain["BEFORE_TEMPERATURE"] = cureMain.BEFORE_TEMPERATURE;
                    drCureMain["DIALYSATE_FLOW"] = cureMain.DIALYSATE_FLOW;
                    drCureMain["DIALYSATE_TEMPERATURE"] = cureMain.DIALYSATE_TEMPERATURE;
                    drCureMain["DISPLACEMENT_LIQUID"] = cureMain.DISPLACEMENT_LIQUID;
                    drCureMain["FILTRATION_PERCOLATE"] = cureMain.FILTRATION_PERCOLATE;
                    drCureMain["LAST_TIME_DRY_WEIGHT"] = cureMain.LAST_TIME_DRY_WEIGHT;
                    drCureMain["PERCOLATE"] = cureMain.PERCOLATE;
                    drCureMain["REUSE_TIMES"] = cureMain.REUSE_TIMES;
                    drCureMain["UFR"] = cureMain.UFR;

                    drCureMain["USE_TYPE"] = cureMain.USE_TYPE;
                    drCureMain["VASCULAR_ACCESS_FIRM"] = cureMain.VASCULAR_ACCESS_FIRM;
                    drCureMain["VASCULAR_ACCESS_GLIDE"] = cureMain.VASCULAR_ACCESS_GLIDE;
                    drCureMain["VASCULAR_ACCESS_SWELLING"] = cureMain.VASCULAR_ACCESS_SWELLING;
                    drCureMain["VASCULAR_ACCESS_ERRHYISIS"] = cureMain.VASCULAR_ACCESS_ERRHYISIS;
                    drCureMain["VASCULAR_ACCESS_THROMBUS"] = cureMain.VASCULAR_ACCESS_THROMBUS;
                    drCureMain["VASCULAR_ACCESS_BLOOD"] = cureMain.VASCULAR_ACCESS_BLOOD;
                    drCureMain["VASCULAR_ACCESS_BLOOD_INFECT"] = cureMain.VASCULAR_ACCESS_BLOOD_INFECT;

                    drCureMain["SUMMARY"] = cureMain.SUMMARY;
                    drCureMain["BLOOD_UP"] = cureMain.BLOOD_UP;
                    drCureMain["BLOOD_TYPE"] = cureMain.BLOOD_TYPE;
                    drCureMain["BLOOD_TRANSFUSION"] = cureMain.BLOOD_TRANSFUSION;
                    drCureMain["COAGULATION_IN_DIALYSER"] = cureMain.COAGULATION_IN_DIALYSER;
                    drCureMain["DOCTOR_ADVICE"] = cureMain.DOCTOR_ADVICE;

                    drCureMain["IN_BASKET_CLEAN"] = cureMain.IN_BASKET_CLEAN;
                    drCureMain["IN_BASKET_RED_HOT"] = cureMain.IN_BASKET_RED_HOT;
                    drCureMain["IN_BASKET_ECCHYMOSIS"] = cureMain.IN_BASKET_ECCHYMOSIS;
                    drCureMain["IN_BASKET_TREMOR"] = cureMain.IN_BASKET_TREMOR;
                    drCureMain["IN_BASKET_NOISE"] = cureMain.IN_BASKET_NOISE;
                    drCureMain["IN_BASKET_VASCULAR_ELASTICITY"] = cureMain.IN_BASKET_VASCULAR_ELASTICITY;
                    drCureMain["IN_BASKET_VASCULAR_OTHER"] = cureMain.IN_BASKET_VASCULAR_OTHER;
                    drCureMain["IN_BASKET_WOUND_ALLERGY"] = cureMain.IN_BASKET_WOUND_ALLERGY;
                    drCureMain["IN_BASKET_PLASTER_ALLERGY"] = cureMain.IN_BASKET_PLASTER_ALLERGY;
                    drCureMain["VASCULAR_ACCESS_TYPE"] = cureMain.VASCULAR_ACCESS_TYPE;

                    drCureMain["AFTER_BP"] = cureMain.AFTER_BP != null ? cureMain.AFTER_BP : 0;
                    drCureMain["BEFORE_BP"] = cureMain.BEFORE_BP != null ? cureMain.BEFORE_BP : 0;
                    drCureMain["MACHINE_STATUS"] = cureMain.MACHINE_STATUS;
                    drCureMain["VASCULAR_ACCESS_STATE"] = cureMain.VASCULAR_ACCESS_STATE;
                    drCureMain["SUBJECTIVE_COMFORT"] = cureMain.SUBJECTIVE_COMFORT;
                    drCureMain["DRY_WEIGHT"] = cureMain.DRY_WEIGHT;
                    drCureMain["DRY_WEIGHT_TAG"] = cureMain.DRY_WEIGHT_TAG;
                    drCureMain["CHECK_NURSE"] = cureMain.CHECK_NURSE;
                    drCureMain["PUNCTURE_NURSE"] = cureMain.PUNCTURE_NURSE;
                    drCureMain["NURSE_ID"] = cureMain.NURSE_ID;
                    drCureMain["PRIMARY_NURSE"] = cureMain.PRIMARY_NURSE;
                    drCureMain["DOCTOR_ID"] = cureMain.DOCTOR_ID;

                    drCureMain["DISPLACEMENT_MODE"] = cureMain.DISPLACEMENT_MODE;
                    drCureMain["DISPLACEMENT_RECIPE"] = cureMain.DISPLACEMENT_RECIPE;
                    drCureMain["DISPLACEMENT_SPECIAL_ADJUST"] = cureMain.DISPLACEMENT_SPECIAL_ADJUST;
                    drCureMain["ANTICOAGULANT_USE"] = cureMain.ANTICOAGULANT_USE;
                    drCureMain["SPECIAL_MATTER"] = cureMain.SPECIAL_MATTER;
                    drCureMain["UFR2"] = cureMain.UFR2;
                    drCureMain["DISPLACEMENT_FLOW"] = cureMain.DISPLACEMENT_FLOW;
                    drCureMain["UF"] = cureMain.UF;
                    drCureMain["SUM_UF"] = cureMain.SUM_UF;
                    drCureMain["FOCUS_LEVEL"] = cureMain.FOCUS_LEVEL;
                    drCureMain["SENSES"] = cureMain.SENSES;
                    drCureMain["ALLERGIC"] = cureMain.ALLERGIC;
                    drCureMain["BR"] = cureMain.BR;
                    drCureMain["AFTERBR"] = cureMain.AFTERBR;
                    drCureMain["IN_BED"] = cureMain.IN_BED;

                    if (dtCureMain.Rows.Count == 0)
                    {
                        dtCureMain.Rows.Add(drCureMain);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Logger.LogError("保存失败", ex);
                }

                try
                {
                    LogHelper.Logger.LogInfo("开始调用SaveCureMain...");
                    LogHelper.Logger.LogInfo("CURE_ID:" + dtCureMain.Rows[0]["CURE_ID"] + "|" + "RECIPE_ID:" + dtCureMain.Rows[0]["RECIPE_ID"]);

                    result = _hemodialysisService.SaveCureMain(dtCureMain);
                    success = true;
                }
                catch (Exception ex)
                {
                    LogHelper.Logger.LogError("保存失败", ex);
                }
            }
            else
            {
                LogHelper.Logger.LogInfo("要保存的治疗单记录是空！");
            }

            return Utility.StringToJsonBySuccess(result.ToString(), success);
        }

        /// <summary>
        /// 根据透析编号得到患者上次透析后体重
        /// </summary>
        /// <param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/Cure/GetLastTimeDryWeightById")]
        public string GetLastTimeDryWeightById(string hemoId, string createDate)
        {
            string data = _hemodialysisService.GetLastTimeCureDataByID(hemoId, Utility.CDate(createDate));
            return data.Length > 0 ? Utility.StringToJsonBySuccess(data, true) : Utility.StringToJsonBySuccess(data, false);
        }
    }
}
