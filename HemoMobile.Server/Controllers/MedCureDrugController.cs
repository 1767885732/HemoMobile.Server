/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedCureDrugController.cs
// 文件功能描述：血液透析治疗单给药控制器类
// 创建标识：刘超-2014-7-22
// 修改时间：2016-9-25
// 修改人：刘配齐
// 修改描述：增加保存临时医嘱的方法>SaveCureDrug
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
    public class MedCureDrugController : BaseWebApiController<MED_CURE_DRUG>
    {
        private IHemodialysis _hemodialysisService = ServiceManager.Instance.HemodialysisService;
        private MedCureDrugService _service = new MedCureDrugService(new HemoUnitOfWork());
        private IHemodialysis _objHemodialysisService = ServiceManager.Instance.HemodialysisService;
        public override IBaseService<MED_CURE_DRUG> Service
        {
            get
            {
                return _service ?? (_service = new MedCureDrugService(new HemoUnitOfWork()));
            }
        }

        /// <summary>
        /// 根据透析编号得到当天病人的用药数据
        /// </summary>
        /// <param name="hemoId">透析ID</param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/CureDrug/GetValidCureDrugByHemoId")]
        public string GetValidCureDrugByHemoId(string hemoId)
        {
            string result = string.Empty;
            HemodialysisModel.MED_CURE_DRUGDataTable _CureDrugDatatable = _hemodialysisService.GetValidCureDrugByHemoID(hemoId, DateTime.Now);
            result = Utility.DataTableToJsonBySuccess(_CureDrugDatatable as DataTable);
            return result;
        }
        /// <summary>
        /// 根据透析单号获取临时医嘱列表信息
        /// </summary>
        /// <param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/CureDrug/GetCureDrugByHemoID")]
        public string GetCureDrugByHemoID(string hemoId)
        {
            string result = string.Empty;
            HemodialysisModel.MED_CURE_DRUGDataTable drugDt = null;
            drugDt = _objHemodialysisService.GetCureDrugByHemoID(hemoId, DateTime.Now);
            result = Utility.DataTableToJsonBySuccess(drugDt as DataTable);
            return result;
        }




        /// <summary>
        /// 根据透析编号得到病人的长期用药数据
        /// </summary>
        /// <param name="hemoId">透析ID</param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/CureDrug/GetLongCureDrugByHemoID")]
        public string GetLongCureDrugByHemoID(string hemoId)
        {
            string result = string.Empty;
            HemodialysisModel.MED_CURE_LONGDRUGDataTable _CureDrugDatatable = _hemodialysisService.GetLongCureDrugByHemoID(hemoId);
            result = Utility.DataTableToJsonBySuccess(_CureDrugDatatable as DataTable);
            return result;
        }

        /// <summary>
        /// 更新临时医嘱用药记录状态
        /// </summary>
        /// <param name="state"></param>
        /// <param name="hemoId"></param>
        /// <param name="comNo"></param>
        /// <param name="createDate"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/CureDrug/UpdateCureDrugStateByParma")]
        public string UpdateCureDrugStateByParma(string state, string hemoId, string comNo, string createDate, string cureId, string recipeId)
        {
            int result = 0;
            bool success = false;

            try
            {
                LogHelper.Logger.LogInfo("开始调用UpdateCureDrugStateByParma...");
                result = _hemodialysisService.UpdataCureDrugStateByParma(state, hemoId, comNo, Utility.CDate(createDate), cureId, recipeId, DateTime.Now, string.Empty);
                success = true;
            }
            catch (Exception ex)
            {
                LogHelper.Logger.LogError("更新失败", ex);
            }

            return Utility.StringToJsonBySuccess(result.ToString(), success);
        }

        /// <summary>
        /// 保存临时医嘱
        /// </summary>
        /// <param name="cureDrug"></param>
        /// <param name="cureId"></param>
        /// <param name="recipeId"></param>
        /// <param name="execNurse"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/CureDrug/SaveCureDrug")]
        public string SaveCureDrug(MED_CURE_DRUG cureDrug, string cureId, string recipeId, string execNurse, string state)
        {
            int result = 0;
            bool success = false;
            HemodialysisModel.MED_CURE_DRUGDataTable dtCureDrug = null;

            if (cureDrug != null)
            {
                try
                {
                    LogHelper.Logger.LogInfo("开始调用SaveCureDrug...");
                    LogHelper.Logger.LogInfo("CureId:" + cureId + " RecipeId:" + recipeId + " HemoId:" + cureDrug.HEMODIALYSIS_ID + " ExecNurse:" + execNurse + " State:" + state + " ComNo:" + cureDrug.COM_NO);

                    dtCureDrug = _hemodialysisService.GetValidCureDrugByHemoID(cureDrug.HEMODIALYSIS_ID, DateTime.Now);
                    var dtExecDrug = Utility.GetSubTable(dtCureDrug, "CURE_DRUG_ID='" + cureDrug.CURE_DRUG_ID + "'") as HemodialysisModel.MED_CURE_DRUGDataTable;

                    if (dtExecDrug != null && dtExecDrug.Rows.Count > 0)
                    {
                        dtExecDrug.Rows[0]["CURE_ID"] = cureId;
                        dtExecDrug.Rows[0]["RECIPE_ID"] = recipeId;
                        dtExecDrug.Rows[0]["DRUG_NURSE_ID"] = execNurse;
                        dtExecDrug.Rows[0]["EXEC_DATE"] = DateTime.Now;
                        result = _hemodialysisService.SaveCureDrug(dtExecDrug);

                        if (result > 0)
                        {
                            if (state.Equals("2"))
                            {
                                //退回操作，单个医嘱|组合医嘱均单个退回，执行时间|执行护士清空
                                result = _hemodialysisService.UpdataCureDrugStateByParma(state, cureDrug.HEMODIALYSIS_ID, cureDrug.COM_NO, cureDrug.COM_SUB_NO, (DateTime)cureDrug.CREATE_DATE, cureId, recipeId, DateTime.Now, string.Empty);
                            }
                            else
                            {
                                result = _hemodialysisService.UpdataCureDrugStateByParma(state, cureDrug.HEMODIALYSIS_ID, cureDrug.COM_NO, (DateTime)cureDrug.CREATE_DATE, cureId, recipeId, DateTime.Now, execNurse);
                                //医嘱执行后，添加到医生记录及医嘱
                                var dtCure = _hemodialysisService.GetMainCureByCureID(cureId);
                                if (dtCure != null && dtCure.Rows.Count > 0)
                                {
                                    StringBuilder sbDrug = new StringBuilder();
                                    var dtComDrug = dtCureDrug.Where(d => d.COM_NO.Equals(dtExecDrug.Rows[0]["COM_NO"].ToString())).ToList();
                                    foreach (HemodialysisModel.MED_CURE_DRUGRow d in dtComDrug)
                                    {
                                        sbDrug.Append(d["DRUG_NAME"].ToString());
                                        sbDrug.Append(d["DOSAGE"].ToString());
                                        sbDrug.Append(d["UNIT_NAME"].ToString());
                                        sbDrug.Append(d["DRUG_MODE_NAME"].ToString());
                                        sbDrug.Append("；");
                                    }

                                    if (dtCure[0].IsDOCTOR_ADVICENull() || dtCure[0].DOCTOR_ADVICE.Equals(string.Empty))
                                    {
                                        dtCure[0].DOCTOR_ADVICE = sbDrug.ToString();
                                    }
                                    else
                                    {
                                        if (dtCure[0].DOCTOR_ADVICE.Last().Equals('；'))
                                        {
                                            dtCure[0].DOCTOR_ADVICE += sbDrug.ToString();
                                        }
                                        else
                                        {
                                            dtCure[0].DOCTOR_ADVICE += "；" + sbDrug.ToString();
                                        }
                                    }
                                    _hemodialysisService.SaveCureMain(dtCure);
                                }
                            }
                            success = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Logger.LogError("保存临时医嘱失败", ex);
                }
            }
            else
            {
                LogHelper.Logger.LogInfo("要保存的临时医嘱记录是空！");
            }

            return Utility.StringToJsonBySuccess(result.ToString(), success);
        }
    }
}
