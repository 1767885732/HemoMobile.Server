/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedPatientsAssessmentAttrController.cs
// 文件功能描述：平板电脑医生端控制器类
// 创建标识：刘配齐-2016-9-20
// 修改时间：
// 修改人：
// 修改描述：
----------------------------------------------------------------*/

using Hemo.IService;
using Hemo.IService.Config;
using Hemo.IService.PatientSchedule;
using Hemo.Model;
using Hemo.Service;
using HemoMobile.SeedWork.Log;
using HemoMobile.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;

namespace HemoMobile.Server.Controllers
{
    public class DoctorController : ApiController
    {
        private IHemodialysis _hemodialysisService = ServiceManager.Instance.HemodialysisService;
        private IPatient objPatient = ServiceManager.Instance.PatientService;
        private IConfig _configService = ServiceManager.Instance.ConfigService;
        private IPatientSchedule _patientScheduleService = ServiceManager.Instance.PatientSchedule;
        /// <summary>
        /// 获取患者列表
        /// </summary>
        /// <param name="beginDate"></param>
        /// <param name="sickArea"></param>
        /// <param name="banCi"></param>
        /// <param name="patientName"></param>
        /// <param name="recipe">处方状态</param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/Doctor/GetMainList")]
        public string GetMainList(string beginDate, string sickArea, string banCi, string patientName, string recipe)
        {
            string result = string.Empty;
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            DataTable patientDataTable = new DataTable();
            LogHelper.Logger.LogInfo("开始调用:GetMainList...");
            LogHelper.Logger.LogInfo("输入参数：beginDate" + beginDate + "|" + "sickArea:" + sickArea + "|" +
                "banCi:" + banCi + "|" + "patientName:" + patientName);
            LogHelper.Logger.LogInfo("开始生成当日临时处方...");
            int tempresult = _hemodialysisService.CreatePatientRecipeBydate(Utility.CDate(beginDate));
            LogHelper.Logger.LogInfo("当日临时处方生成完毕...");
            if (!string.IsNullOrEmpty(beginDate))
            {
                patientDataTable = GetPaintTable(beginDate, sickArea, banCi, patientName, recipe);
            }
            else
            {
                result = "请选择病人透析排班日期后，查询病人列表信息";
                LogHelper.Logger.LogInfo("请选择病人透析排班日期后，查询病人列表信息...");
                result = serializer.Serialize(result);
                return result;
            };

            patientDataTable.Columns.Add("STATUS_TAG", System.Type.GetType("System.String"));

            foreach (DataRow patientRow in patientDataTable.Rows)
            {

                if (patientRow["purifier_model_id"].ToString().Length == 0)
                {
                    patientRow["STATUS_TAG"] = "处方未确定";
                }
                else
                {
                    patientRow["STATUS_TAG"] = "处方确定";
                }
                if (patientRow["purification_mode_name"].ToString().Length == 0)
                {
                    patientRow["STATUS_TAG"] = "处方未开";
                }
            }


            LogHelper.Logger.LogInfo("开始生成DataTable...");
            DataTable dtSub = patientDataTable.Clone();
            if (patientDataTable != null && patientDataTable.Rows.Count > 0)
            {
                if (recipe == "1")
                {
                    patientDataTable.AsEnumerable().CopyToDataTable(dtSub, LoadOption.PreserveChanges);
                }
                else if (recipe == "2")
                {
                    patientDataTable.AsEnumerable().Where(row => row["STATUS_TAG"].Equals("处方未确定")).CopyToDataTable(dtSub, LoadOption.PreserveChanges);
                }
                else if (recipe == "3")
                {
                    patientDataTable.AsEnumerable().Where(row => row["STATUS_TAG"].Equals("处方确定")).CopyToDataTable(dtSub, LoadOption.PreserveChanges);
                }
                else if (recipe == "4")
                {
                    patientDataTable.AsEnumerable().Where(row => row["STATUS_TAG"].Equals("处方未开")).CopyToDataTable(dtSub, LoadOption.PreserveChanges);
                }
                result = Utility.DataTableToJsonBySuccess(dtSub as DataTable);
            }
            else
            {
                result = "没有返回数据";
                result = serializer.Serialize(result);
            }
            LogHelper.Logger.LogInfo("开始返回最终结果...");
            return result;
        }


        private DataTable GetPaintTable(string beginDate, string sickArea, string banCi, string patientName, string recipe)
        {
            DataTable patientDataTable = new DataTable();
            DateTime startDate = Utility.CDate(beginDate);
            if (string.IsNullOrEmpty(banCi) || banCi == "0")
            {
                banCi = string.Empty;
            }
            if (string.IsNullOrEmpty(sickArea) || sickArea == "c570d95c-76a2-4af4-893a-1357065623bf")
            {
                sickArea = string.Empty;
            }
            if (string.IsNullOrEmpty(patientName))
            {
                patientDataTable = objPatient.GetPatientListBySchedule(startDate, sickArea, banCi);
            }
            else
            {
                patientDataTable = objPatient.GetPatientListBySchedule(patientName, startDate, sickArea, banCi);
            }
            patientDataTable = objPatient.GetPatientListBySchedule(startDate, sickArea, banCi);
            patientDataTable.Columns.Add("PATIENT_HEAD_PORTRAIT", System.Type.GetType("System.Byte[]"));
            patientDataTable.Columns.Add("PATIENT_TAG", System.Type.GetType("System.Byte[]"));
            patientDataTable.Columns.Add("STATUS_TAG", System.Type.GetType("System.Byte[]"));
            return patientDataTable;
        }

        /// <summary>
        ///  确认或者取消病人列表下的全部处方
        /// </summary>
        /// <param name="beginDate"></param>
        /// <param name="sickArea"></param>
        /// <param name="banCi"></param>
        /// <param name="patientName"></param>
        /// <param name="recipe"></param>
        /// <param name="emp_NO"></param>
        /// <param name="pStatus"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/Doctor/RecipeAllConfirmOrCancel")]

        public string RecipeAllConfirmOrCancel(string beginDate, string sickArea, string banCi, string patientName, string recipe, string emp_NO, bool pStatus)
        {
            DataTable patientDataTable = new DataTable();
            string strStautsName = string.Empty;
            if (pStatus)
            {
                strStautsName = "确认";
            }
            else
            {
                strStautsName = "取消";
            }
            if (!string.IsNullOrEmpty(beginDate))
            {
                patientDataTable = GetPaintTable(beginDate, sickArea, banCi, patientName, recipe);
            }
            DataTable dtSub = patientDataTable.Clone();
            if (patientDataTable != null && patientDataTable.Rows.Count > 0)
            {
                patientDataTable.AsEnumerable().CopyToDataTable(dtSub, LoadOption.PreserveChanges);
            }
            DataTable dt = dtSub;
            string HemoID = string.Empty;
            DataTable dtTemp = new DataTable();
            if (dt != null && dt.Rows.Count > 0)
            {

                #region 添加验证传染病与对应透析室关系的逻辑
                string strRoom = string.Empty;
                string strInf = string.Empty;
                string strResult = string.Empty;
                int infCount = 0;
                int intBCount = 0;
                if (sickArea != null)
                {
                    strRoom = sickArea;
                }
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["INFECTIOUS_CHECK_RESULT"] != null)
                    {
                        strInf = dt.Rows[i]["INFECTIOUS_CHECK_RESULT"].ToString();
                        if (strInf.Contains("乙肝") || strInf.Contains("乙型肝炎"))
                        {
                            infCount += 1;
                        }
                        if (strInf.Contains("丙肝") || strInf.Contains("丙型肝炎"))
                        {
                            intBCount += 1;
                        }
                    }
                }

                var rooms = _configService.GetConfigList("", "", "隔离病区", "1");
                if (rooms.Count(wh => wh.ITEM_VALUE == strRoom) > 0)//strRoom == "第五透析室"
                {
                    if (infCount < dt.Rows.Count)
                    {

                        strResult = "该患者是非传染性疾病患者，是否" + strStautsName + "在隔离病区治疗？";
                        return Utility.StringToJsonBySuccess(strResult, true);
                    }
                }
                #endregion

                DateTime startDate = Utility.CDate(beginDate.ToString());
                string strBanCi = string.Empty;
                if (banCi == null || banCi.ToString() == "0")
                {
                    strBanCi = string.Empty;
                }
                else
                {
                    strBanCi = banCi.ToString();
                }
                string strSickArea = string.Empty;
                if (sickArea == null || sickArea.ToString() == "c570d95c-76a2-4af4-893a-1357065623bf")
                {
                    strSickArea = string.Empty;
                }
                else
                {
                    strSickArea = sickArea.ToString();
                }

                PatientScheduleModel.MED_PATIENT_SCHEDULEDataTable patientScheduleDataTable = _patientScheduleService.GetPatientScheduleByParames(startDate, startDate, strBanCi, strSickArea);
                StringBuilder sbRecipeID = new StringBuilder();

                #region 是否加入质控校验相关判断
                //读取系统质控校验选项
                DataTable dtQualityCheck = this._configService.GetConfigList(string.Empty, string.Empty, "质控校验", "1");
                DataTable todayWeight = new DataTable();
                DataTable todayUfR = new DataTable();
                DataTable diagnose = new DataTable();

                if (dtQualityCheck != null && dtQualityCheck.Rows.Count > 0)
                {
                    //读取系统是否需要验证透前体重设置
                    todayWeight = Utility.GetSubTable(dtQualityCheck, "item_name='透前体重' and status='1'");
                    //读取系统是否需要验证诊断设置
                    diagnose = Utility.GetSubTable(dtQualityCheck, "item_name='诊断结果' and status='1'");
                    //读取系统是否需要验证预计脱水设置
                    todayUfR = Utility.GetSubTable(dtQualityCheck, "item_name='预计脱水' and status='1'");
                }


                #endregion

                string pName = string.Empty;
                foreach (PatientScheduleModel.MED_PATIENT_SCHEDULERow rowSchedule in patientScheduleDataTable.Rows)
                {
                    HemoID = rowSchedule["HEMODIALYSIS_ID"].ToString();
                    pName = rowSchedule["NAME"].ToString();
                    //rowSchedule.PATIENTNAME
                    // 2014-03-05 刘超 修改将处方日期通过窗体传入，之前使用的为默认值sysdate，只传入透析号。
                    HemodialysisModel.MED_HEMO_RECIPEDataTable recipeTable = this._hemodialysisService.GetRecipeByHemodialysisIDAndDate(HemoID, startDate);
                    // dtTemp = Utility.GetSubTable(recipeTable, "TRUNC(recipe_date) = TRUNC(" + txtStartDate.EditValue.ToString() + ")") as HemodialysisModel.MED_HEMO_RECIPEDataTable;

                    if (recipeTable != null && recipeTable.Rows.Count > 0)
                    {
                        #region 判断预计脱水、透前体重、诊断是否录入，没有录入强制用户录入否则不能确认处方,达到质控要求。
                        if (diagnose != null && diagnose.Rows.Count > 0)
                        {
                            if (rowSchedule["DIAGNOSE"].ToString().Length == 0)
                            {
                                return Utility.StringToJsonBySuccess("患者【" + pName + "】的诊断未录入，不能确定透析处方。", true);
                            }
                        }

                        if (dtQualityCheck != null && dtQualityCheck.Rows.Count > 0)
                        {
                            if (todayWeight != null && todayWeight.Rows.Count > 0)
                            {
                                if (recipeTable.Rows[0]["TODAY_WEIGHT"].ToString().Length == 0 || recipeTable.Rows[0]["TODAY_WEIGHT"].ToString() == "0")
                                {
                                    return Utility.StringToJsonBySuccess("患者【" + pName + "】的透前体重未测量，不能确定透析处方。", true);
                                }
                            }

                            if (todayUfR != null && todayUfR.Rows.Count > 0)
                            {
                                if (recipeTable.Rows[0]["UFR"].ToString().Length == 0 || recipeTable.Rows[0]["UFR"].ToString() == "0")
                                {
                                    return Utility.StringToJsonBySuccess("患者【" + pName + "】的当日预计脱水量未确定，不能确定透析处方。", true);
                                }
                            }
                        }
                        #endregion

                        sbRecipeID.Append("'").Append(recipeTable.Rows[0]["RECIPE_ID"].ToString()).Append("',");

                        if (pStatus)
                        {
                            rowSchedule["RECIPE_ID"] = recipeTable.Rows[0]["RECIPE_ID"].ToString();
                            rowSchedule["PURIFIER_MODEL_ID"] = recipeTable.Rows[0]["FIRST_PURIFIER_MODEL"].ToString();
                            rowSchedule["PURIFICATION_MODE"] = recipeTable.Rows[0]["PURIFICATION_MODE"].ToString();
                        }
                        else
                        {
                            rowSchedule["RECIPE_ID"] = string.Empty;
                            rowSchedule["PURIFIER_MODEL_ID"] = string.Empty;
                        }
                    }
                    else
                    {
                        return Utility.StringToJsonBySuccess("患者【" + pName + "】的临时透析处方尚未创建,请先创建临时透析处方。", true);
                    }
                }
                int result = _patientScheduleService.SavePatientScheduleInfo(patientScheduleDataTable);

                //更新处方的开放医生为当前登录的医生账号，根据当前排班病人列表
                string strRecipeIDList = string.Empty;
                if (sbRecipeID.ToString().Length > 0)
                {
                    strRecipeIDList = sbRecipeID.ToString().Substring(0, sbRecipeID.ToString().Length - 1);
                }
                result = _hemodialysisService.SaveRecipeUserIDByRecipeIDList(strRecipeIDList, emp_NO);
                if (result > 0)
                {
                    return Utility.StringToJsonBySuccess("当前病人列表中处方信息已经" + strStautsName + "。", true);
                }
            }
            return Utility.StringToJsonBySuccess("确认处方失败", true); ;
        }

        /// <summary>
        /// 确认或者取消单个病人的处方
        /// </summary>
        /// <param name="hemoId"></param>
        /// <param name="beginDate"></param>
        /// <param name="sickArea"></param>
        /// <param name="banCi"></param>
        /// <param name="patientName"></param>
        /// <param name="recipe"></param>
        /// <param name="emp_NO"></param>
        /// <param name="pStatus"></param>
        /// <returns></returns>

        [HttpGet]
        [Route("Api/Doctor/RecipeSingleConfirmOrCancel")]
        public string RecipeSingleConfirmOrCancel(string hemoId, string beginDate, string sickArea, string banCi, string patientName, string recipe, string emp_NO, bool pStatus)
        {

            DataTable patientDataTable = new DataTable();
            if (!string.IsNullOrEmpty(beginDate))
            {
                patientDataTable = GetPaintTable(beginDate, sickArea, banCi, patientName, recipe);
            }
            DataTable dtSub = patientDataTable.Clone();
            if (patientDataTable != null && patientDataTable.Rows.Count > 0)
            {
                patientDataTable.AsEnumerable().CopyToDataTable(dtSub, LoadOption.PreserveChanges);
            }
            DataTable dt = Utility.GetSubTable(dtSub, "HEMODIALYSIS_ID= '" + hemoId + "'  ");
            DataRow row = dt.Rows[0];
            string strStautsName = string.Empty;
            string strRoom = string.Empty;
            string strInf = string.Empty;
            string strResult = string.Empty;

            if (pStatus)
            {
                strStautsName = "确认";
            }
            else
            {
                strStautsName = "取消";
            }

            if (sickArea != null)
            {
                strRoom = sickArea;
            }

            if (row["INFECTIOUS_CHECK_RESULT"] != null)
            {
                strInf = row["INFECTIOUS_CHECK_RESULT"].ToString();
            }
            strResult = CheckArea(strRoom, strInf).Trim();
            if (strResult != "")
            {
                return Utility.StringToJsonBySuccess(strResult, true);
            }

            #region 读取系统质控校验选项
            DataTable dtQualityCheck = this._configService.GetConfigList(string.Empty, string.Empty, "质控校验", "1");
            DataTable todayWeight = new DataTable();
            DataTable todayUfR = new DataTable();
            DataTable diagnose = new DataTable();

            if (dtQualityCheck != null && dtQualityCheck.Rows.Count > 0)
            {
                //读取系统是否需要验证透前体重设置
                todayWeight = Utility.GetSubTable(dtQualityCheck, "item_name='透前体重' and status='1'");
                //读取系统是否需要验证诊断设置
                diagnose = Utility.GetSubTable(dtQualityCheck, "item_name='诊断结果' and status='1'");
                //读取系统是否需要验证预计脱水设置
                todayUfR = Utility.GetSubTable(dtQualityCheck, "item_name='预计脱水' and status='1'");
            }
            #endregion

            DataTable dtTemp = new DataTable();
            int result = 0;
            if (row != null)
            {
                DateTime startDate = Utility.CDate(beginDate.ToString());
                PatientScheduleModel.MED_PATIENT_SCHEDULEDataTable dataTableSchedule = _patientScheduleService.GetPatientScheduleSignle(startDate, row["HEMODIALYSIS_ID"].ToString());
                if (dataTableSchedule != null && dataTableSchedule.Rows.Count > 0)
                {
                    PatientScheduleModel.MED_PATIENT_SCHEDULERow drSchedule = dataTableSchedule.Rows[0] as PatientScheduleModel.MED_PATIENT_SCHEDULERow;
                    //2014-03-05 刘超 修改将处方日期通过窗体传入，之前使用的为默认值sysdate，只传入透析号。
                    //HemodialysisModel.MED_HEMO_RECIPEDataTable recipeTable = this._hemodialysisService.GetRecipeByHemodialysisID(row["HEMODIALYSIS_ID"].ToString());
                    HemodialysisModel.MED_HEMO_RECIPEDataTable recipeTable = this._hemodialysisService.GetRecipeByHemodialysisIDAndDate(row["HEMODIALYSIS_ID"].ToString(), startDate);
                    string strRecipeIDList = string.Empty;
                    string pName = drSchedule.PATIENTNAME;
                    if (recipeTable != null && recipeTable.Rows.Count > 0)
                    {

                        #region 判断预计脱水、透前体重、诊断是否录入，没有录入强制用户录入否则不能确认处方,达到质控要求。
                        if (diagnose != null && diagnose.Rows.Count > 0)
                        {
                            if (drSchedule["DIAGNOSE"].ToString().Length == 0)
                            {
                                return Utility.StringToJsonBySuccess("患者【" + pName + "】的诊断未录入，不能确定透析处方。", true);
                            }
                        }

                        if (dtQualityCheck != null && dtQualityCheck.Rows.Count > 0)
                        {
                            if (todayWeight != null && todayWeight.Rows.Count > 0)
                            {
                                if (recipeTable.Rows[0]["TODAY_WEIGHT"].ToString().Length == 0 || recipeTable.Rows[0]["TODAY_WEIGHT"].ToString() == "0")
                                {
                                    return Utility.StringToJsonBySuccess("患者【" + pName + "】的透前体重未测量，不能确定透析处方。", true);
                                }
                            }

                            if (todayUfR != null && todayUfR.Rows.Count > 0)
                            {
                                if (recipeTable.Rows[0]["UFR"].ToString().Length == 0 || recipeTable.Rows[0]["UFR"].ToString() == "0")
                                {
                                    return Utility.StringToJsonBySuccess("患者【" + pName + "】的当日预计脱水量未确定，不能确定透析处方。", true);
                                }
                            }
                        }
                        #endregion

                        strRecipeIDList = "'" + recipeTable.Rows[0]["RECIPE_ID"].ToString() + "'";
                        if (pStatus)
                        {
                            drSchedule.RECIPE_ID = recipeTable.Rows[0]["RECIPE_ID"].ToString();
                            drSchedule.PURIFIER_MODEL_ID = recipeTable.Rows[0]["FIRST_PURIFIER_MODEL"].ToString();
                            drSchedule.PURIFICATION_MODE = recipeTable.Rows[0]["PURIFICATION_MODE"].ToString();
                        }
                        else
                        {
                            drSchedule.RECIPE_ID = string.Empty;
                            drSchedule.PURIFIER_MODEL_ID = string.Empty;
                        }
                    }
                    else
                    {
                        return Utility.StringToJsonBySuccess("病人透析ID:" + row["HEMODIALYSIS_ID"].ToString() + "的临时处方尚未创建,请先创建临时处方。", true);
                    }

                    //根据处方编号取透析单号，判断患者该处方是否已经执行，如果已经执行不能取消。
                    HemodialysisModel.MED_CURE_MAINDataTable dtCure = this._hemodialysisService.GetMainCureByRecipeId(recipeTable.Rows[0]["RECIPE_ID"].ToString());
                    if (dtCure != null && dtCure.Rows.Count > 0 && strStautsName == "取消")
                    {
                        return Utility.StringToJsonBySuccess("该病人处方已执行不能取消!", true);
                    }

                    result = _patientScheduleService.SavePatientScheduleInfo(dataTableSchedule);
                    result = _hemodialysisService.SaveRecipeUserIDByRecipeIDList(strRecipeIDList, emp_NO);
                    if (result > 0)
                    {
                        return Utility.StringToJsonBySuccess("该病人处方已" + strStautsName + "。", true);
                    }
                }
            }
            else
            {
                return Utility.StringToJsonBySuccess("请先选择一个病人！", true);
            }
            return Utility.StringToJsonBySuccess("处理失败！", true);
        }

        private string CheckArea(string strRoom, string strInf)
        {
            var rooms = _configService.GetConfigList("", "", "隔离病区", "1");
            if (rooms.Count(wh => wh.ITEM_VALUE == strRoom) > 0)//strRoom == "第五透析室"
            {
                if (strInf == "全阴" || string.IsNullOrEmpty(strInf))
                {
                    return "该病人没有标记为【乙肝或丙肝】,是否确认在隔离区域治疗？";

                }
            }
            return "";
        }

    }
}