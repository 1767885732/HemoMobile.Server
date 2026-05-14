/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedConfigController.cs
// 文件功能描述：血液透析参数录入控制器类
// 创建标识：刘超-2014-07-22
// 修改时间：
// 修改人：
// 修改描述：
----------------------------------------------------------------*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Hemo.IService.Config;
using Hemo.Service;
using HemoMobile.Entities;
using HemoMobile.SeedWork.Controller;
using HemoMobile.SeedWork.Service;
using HemoMobile.Services;
using HemoMobile.UnitOfWork;
using Hemo.Model;
using System.Data;
using HemoMobile.SeedWork.Log;


namespace HemoMobile.Server.Controllers
{
    public class MedHemodialysisParametersController : BaseWebApiController<MED_HEMODIALYSIS_PARAMETERS>
    {
        private MedHemoParamtersService _service = new MedHemoParamtersService(new HemoUnitOfWork());
        private IHemodialysis _hemoService = ServiceManager.Instance.HemodialysisService;

        public override IBaseService<MED_HEMODIALYSIS_PARAMETERS> Service
        {
            get
            {
                return _service ?? (_service = new MedHemoParamtersService(new HemoUnitOfWork()));
            }
        }

        /// <summary>
        /// 根据治疗单的编号得到对应的治疗单透析参数数列表数据
        /// </summary>
        /// <param name="cureId">治疗单编号</param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemodialysisParameters/GetHemoParametersByCureId")]
        public string GetHemoParametersByCureId(string cureId)
        {
            string result = string.Empty;

            try
            {
                LogHelper.Logger.LogInfo("开始调用GetHemoParametersByCureId...");
                HemodialysisModel.MED_HEMODIALYSIS_PARAMETERSDataTable _HemoialysisParamterDatatable = _hemoService.GetHemoParametersByCureID(cureId);

                if (_HemoialysisParamterDatatable == null || _HemoialysisParamterDatatable.Rows.Count == 0)
                {
                    LogHelper.Logger.LogInfo("获取透析参数列表为空");
                }

                //result = Utility.DataTableToJsonBySuccess(_HemoialysisParamterDatatable as DataTable);
                result = Utility.DataTableToJsonBySuccess(_HemoialysisParamterDatatable as DataTable, true);
            }
            catch (Exception ex)
            {
                LogHelper.Logger.LogError("获取透析参数列表失败", ex);
            }
            //LogHelper.Logger.LogDebug(result);
            return result;
        }

        /// <summary>
        /// 保存透析参数
        /// </summary>
        /// <param name="dtHemoParameter"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/MedHemodialysisParameters/SaveHemoParameters")]
        public string SaveHemoParameters(MED_HEMODIALYSIS_PARAMETERS hemoParameter)
        {
            int result = 0;
            bool success = false;
            HemodialysisModel.MED_HEMODIALYSIS_PARAMETERSDataTable dtHemoParameter = null;
            DataRow drHemoParameter = null;

            if (hemoParameter != null)
            {
                try
                {
                    if (string.IsNullOrEmpty(hemoParameter.HEMODIALYSIS_PARAMETERS_ID))
                    {
                        hemoParameter.HEMODIALYSIS_PARAMETERS_ID = System.Guid.NewGuid().ToString();
                    }

                    LogHelper.Logger.LogInfo("输入参数HEMODIALYSIS_PARAMETERS_ID:" + hemoParameter.HEMODIALYSIS_PARAMETERS_ID + "|" + "CURE_ID:" + hemoParameter.CURE_ID + "|" + "RECIPE_ID:" + hemoParameter.RECIPE_ID);
                    dtHemoParameter = _hemoService.GetHemoParametersByHemoParamId(hemoParameter.HEMODIALYSIS_PARAMETERS_ID);

                    if (dtHemoParameter == null)
                    {
                        dtHemoParameter = new HemodialysisModel.MED_HEMODIALYSIS_PARAMETERSDataTable();
                    }

                    if (dtHemoParameter.Rows.Count == 0)
                    {
                        LogHelper.Logger.LogInfo("插入行操作...");
                        drHemoParameter = dtHemoParameter.NewRow();
                    }
                    else
                    {
                        LogHelper.Logger.LogInfo("编辑行操作...");
                        drHemoParameter = dtHemoParameter.Rows[0];
                    }

                    drHemoParameter["HEMODIALYSIS_PARAMETERS_ID"] = hemoParameter.HEMODIALYSIS_PARAMETERS_ID;
                    drHemoParameter["CURE_ID"] = hemoParameter.CURE_ID;
                    drHemoParameter["RECIPE_ID"] = hemoParameter.RECIPE_ID;
                    if (hemoParameter.CREATE_DATE != null) { drHemoParameter["CREATE_DATE"] = hemoParameter.CREATE_DATE; }
                    drHemoParameter["VENOUS_PRESSURE"] = hemoParameter.VENOUS_PRESSURE;
                    drHemoParameter["TRANSMEMBRANE_PRESSURE"] = hemoParameter.TRANSMEMBRANE_PRESSURE;
                    drHemoParameter["TEMPERATURE"] = hemoParameter.TEMPERATURE;
                    drHemoParameter["SYSTOLIC_PRESSURE"] = hemoParameter.SYSTOLIC_PRESSURE;
                    drHemoParameter["DIASTOLIC_PRESSURE"] = hemoParameter.DIASTOLIC_PRESSURE;
                    drHemoParameter["CARDIOTACH"] = hemoParameter.CARDIOTACH;
                    drHemoParameter["BREATH"] = hemoParameter.BREATH;
                    drHemoParameter["KT_V"] = hemoParameter.KT_V;
                    drHemoParameter["CURE_MODE"] = hemoParameter.CURE_MODE;
                    drHemoParameter["CLINICAL_MANIFESTATION"] = hemoParameter.CLINICAL_MANIFESTATION;
                    drHemoParameter["BLOOD_FLOW"] = hemoParameter.BLOOD_FLOW;
                    drHemoParameter["SODIUM_ION"] = hemoParameter.SODIUM_ION;
                    drHemoParameter["DIALYSATE_RATE"] = hemoParameter.DIALYSATE_RATE;
                    drHemoParameter["URF"] = hemoParameter.URF;
                    drHemoParameter["CONDUCTIVITY"] = hemoParameter.CONDUCTIVITY;
                    drHemoParameter["NURSE_ID"] = hemoParameter.NURSE_ID;
                    drHemoParameter["DISPLACEMENT"] = hemoParameter.DISPLACEMENT;
                    drHemoParameter["VASCULAR_ACCESS_ERRHYISIS"] = hemoParameter.VASCULAR_ACCESS_ERRHYISIS;
                    drHemoParameter["VASCULAR_ACCESS_GLIDE"] = hemoParameter.VASCULAR_ACCESS_GLIDE;
                    drHemoParameter["EXTENDED_FIELD_1"] = hemoParameter.EXTENDED_FIELD_1;
                    drHemoParameter["EXTENDED_FIELD_2"] = hemoParameter.EXTENDED_FIELD_2;
                    drHemoParameter["EXTENDED_FIELD_3"] = hemoParameter.EXTENDED_FIELD_3;
                    drHemoParameter["EXTENDED_FIELD_4"] = hemoParameter.EXTENDED_FIELD_4;
                    drHemoParameter["EXTENDED_FIELD_5"] = hemoParameter.EXTENDED_FIELD_5;
                    drHemoParameter["ANTICOAGULANT"] = hemoParameter.ANTICOAGULANT;
                    drHemoParameter["VENOUS_PRESSURE_UNIT"] = hemoParameter.VENOUS_PRESSURE_UNIT;
                    drHemoParameter["ARTERY_PRESSURE"] = hemoParameter.ARTERY_PRESSURE == null ? 0 : hemoParameter.ARTERY_PRESSURE;
                    drHemoParameter["CRRT_CLASS"] = hemoParameter.CRRT_CLASS;
                    drHemoParameter["ONLINE_CLEARANCE_RATE"] = hemoParameter.ONLINE_CLEARANCE_RATE;

                    if (dtHemoParameter.Rows.Count == 0)
                    {
                        dtHemoParameter.Rows.Add(drHemoParameter);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Logger.LogError("保存失败", ex);
                }

                try
                {
                    LogHelper.Logger.LogInfo("开始调用SaveHemoParameters...");
                    LogHelper.Logger.LogInfo("HEMODIALYSIS_PARAMETERS_ID:" + dtHemoParameter.Rows[0]["HEMODIALYSIS_PARAMETERS_ID"] + "|" + "CURE_ID:" + dtHemoParameter.Rows[0]["CURE_ID"] + "|" + "RECIPE_ID:" + dtHemoParameter.Rows[0]["RECIPE_ID"]);

                    result = _hemoService.SaveCureMainSaveHemoParameters(dtHemoParameter);
                    success = true;
                }
                catch (Exception ex)
                {
                    LogHelper.Logger.LogError("保存失败", ex);
                }
            }
            else
            {
                LogHelper.Logger.LogInfo("要保存的透析参数记录是空！");
            }

            return Utility.StringToJsonBySuccess(result.ToString(), success);
        }

        /// <summary>
        /// 根据透析参数编号删除透析参数
        /// </summary>
        /// <param name="paramId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/MedHemodialysisParameters/DeleteHemoParametersById")]
        public string DeleteHemoParametersById(string paramId)
        {
            int result = 0;
            bool success = false;

            try
            {
                LogHelper.Logger.LogInfo("开始调用DeleteHemoParametersById...");
                result = _hemoService.DeleteHemodialysisParametersByID(paramId);
                success = true;
            }
            catch (Exception ex)
            {
                LogHelper.Logger.LogError("删除失败", ex);
            }

            return Utility.StringToJsonBySuccess(result.ToString(), success);
        }

        /// <summary>
        /// 获取新的透析参数编号
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemodialysisParameters/GetNewHemoParameterId")]
        public string GetNewHemoParameterId()
        {
            return Utility.StringToJsonBySuccess(System.Guid.NewGuid().ToString(), true);
        }
    }
}
