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
using Hemo.DataAccess;
using Hemo.Business;

namespace HemoMobile.Server.Controllers
{

    public class MedPatientScheduleController : ApiController
    {
        private IPatientSchedule scheduleService = ServiceManager.Instance.PatientSchedule;

        private IHemodialysis hemoService = ServiceManager.Instance.HemodialysisService;

        private IConfig configService = ServiceManager.Instance.ConfigService;

        private IPatient patientService = ServiceManager.Instance.PatientService;

        /// <summary>
        /// 根据透析日期和透析编号获取排班信息
        /// </summary>
        /// <param name="date"></param>
        /// <param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/Schedule/GetPatientScheduleByDateAndHemoId")]
        public string GetPatientScheduleByDateAndHemoId(string date, string hemoId)
        {
            string result = string.Empty;
            try
            {
                PatientScheduleModel.MED_PATIENT_SCHEDULEDataTable dtSchedule = scheduleService.GetPatientScheduleSignle(Utility.CDate(date), hemoId);
                if (dtSchedule != null && dtSchedule.Rows.Count > 0)
                {
                    result = Utility.DataTableToJsonBySuccess(dtSchedule);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Logger.LogError("根据透析日期和透析编号获取排班信息失败", ex);
            }

            return result;
        }

        /// <summary>
        /// 根据透析日期、用户id、班次、透析室返回当前所在透析室的人员列表
        /// </summary>
        /// <param name="treamentDate">透析时间</param>
        /// <param name="userId">用户id</param>
        /// <param name="classes">班次</param>
        /// <param name="area">病区</param>
        /// <returns>返回当前班次的JSON数据</returns>
        [HttpGet]
        [Route("Api/Schedule/GetPatientScheduleList")]
        public string GetPatientScheduleList(string treamentDate, string userId, string classes, string area)
        {
            string result = string.Empty;
            DateTime treDate = new DateTime();
            DataTable dtSchedule = null;
            DataTable dtCheckIn = null;

            ConfigModel.MED_COMMON_ITEMLISTDataTable dtPurifier = configService.GetConfigList(string.Empty, string.Empty, "净化器类型", "1");

            try
            {
                if (treamentDate.Length > 0)
                {
                    treDate = Utility.CDate(treamentDate);
                }

                LogHelper.Logger.LogDebug("获取排班信息" + treamentDate + "," + treDate + "," + classes + "," + area + "," + userId);

                DataTable scheduletable = scheduleService.GetPatientScheduleList(userId, treDate, treDate, classes);
                
                if (scheduletable != null)
                {
                    LogHelper.Logger.LogDebug("datable" + scheduletable.Rows.Count);
                }
                else
                {
                    LogHelper.Logger.LogDebug("datable is null ");
                }
                dtSchedule = Utility.GetSubTable(scheduletable, string.Format("DIALYSIS_ROOM_ID = '{0}'", area)) as DataTable;

                LogHelper.Logger.LogDebug("获取到的数据条数" + dtSchedule.Rows.Count);

                dtCheckIn = scheduleService.GetSchedulePatientCheck(treDate, classes);

                if (!dtSchedule.Columns.Contains("PURIFICATION_MODE"))
                {
                    dtSchedule.Columns.Add(new DataColumn("PURIFICATION_MODE", Type.GetType("System.String")));
                }
                if (!dtSchedule.Columns.Contains("MODEL_NAME"))
                {
                    dtSchedule.Columns.Add(new DataColumn("MODEL_NAME", Type.GetType("System.String")));
                }
                if (!dtSchedule.Columns.Contains("FREQUENCY_HOURS"))
                {
                    dtSchedule.Columns.Add(new DataColumn("FREQUENCY_HOURS", Type.GetType("System.Decimal")));
                }
                if (!dtSchedule.Columns.Contains("CHECK_NUM"))
                {
                    dtSchedule.Columns.Add(new DataColumn("CHECK_NUM", Type.GetType("System.String")));
                }
                if (!dtSchedule.Columns.Contains("CHECK_DATE"))
                {
                    dtSchedule.Columns.Add(new DataColumn("CHECK_DATE", Type.GetType("System.String")));
                }
                if (!dtSchedule.Columns.Contains("PAT_PIC"))
                {
                    dtSchedule.Columns.Add(new DataColumn("PAT_PIC", Type.GetType("System.String")));
                }

                if (dtSchedule.Rows.Count > 0)
                {
                    foreach (DataRow row in dtSchedule.Rows)
                    {
                        LogHelper.Logger.LogDebug("1");

                        HemodialysisModel.MED_CURE_MAINDataTable dtCureMain = null;
                        HemodialysisModel.MED_HEMO_RECIPEDataTable dtRecipe = null;
                        PatientModel.MED_PATIENTS_PICDataTable dtPic = null;
                        HemodialysisModel.MED_CURE_MAINRow drCureMain = null;
                        HemodialysisModel.MED_HEMO_RECIPERow drRecipe = null;
                        PatientModel.MED_PATIENTS_PICRow drPic = null;
                        ConfigModel.MED_COMMON_ITEMLISTRow drPurifier = null;

                        if (!string.IsNullOrEmpty(row["RECIPE_ID"].ToString()))
                        {
                            dtCureMain = hemoService.GetMainCureByRecipeId(row["RECIPE_ID"].ToString());
                            dtRecipe = hemoService.GetRecipeByRecipeID(row["RECIPE_ID"].ToString());
                        }

                        if (!string.IsNullOrEmpty(row["HEMODIALYSIS_ID"].ToString()))
                        {
                            dtPic = patientService.GetPatientPicByHemoId(row["HEMODIALYSIS_ID"].ToString());
                        }

                        if (dtCureMain != null && dtCureMain.Rows.Count > 0)
                        {
                            drCureMain = dtCureMain.Rows[0] as HemodialysisModel.MED_CURE_MAINRow;
                        }

                        if (dtRecipe != null && dtRecipe.Rows.Count > 0)
                        {
                            drRecipe = dtRecipe.Rows[0] as HemodialysisModel.MED_HEMO_RECIPERow;
                        }

                        if (dtPic != null && dtPic.Rows.Count > 0)
                        {
                            drPic = dtPic.Rows[0] as PatientModel.MED_PATIENTS_PICRow;
                        }

                        if (!string.IsNullOrEmpty(row["PURIFIER_MODEL_ID"].ToString()))
                        {
                            drPurifier = dtPurifier.FindByITEM_ID(row["PURIFIER_MODEL_ID"].ToString());
                        }

                        if (drCureMain != null)
                        {
                            row["PURIFICATION_MODE"] = drCureMain["PURIFICATION_MODE_NAME"].ToString();
                            row["FREQUENCY_HOURS"] = Utility.CDecimal(drCureMain["FREQUENCY_HOURS"].ToString());
                        }
                        else
                        {
                            if (drRecipe != null)
                            {
                                row["PURIFICATION_MODE"] = drRecipe["PURIFICATION_MODE_NAME"].ToString();
                                row["FREQUENCY_HOURS"] = Utility.CDecimal(drRecipe["FREQUENCY_HOURS"].ToString());
                            }
                        }

                        if (drPic != null)
                        {
                            row["PAT_PIC"] = drPic["PAT_PIC"] != DBNull.Value ? Convert.ToBase64String(drPic.PAT_PIC) : string.Empty;
                        }

                        if (drPurifier != null)
                        {
                            row["MODEL_NAME"] = drPurifier["ITEM_NAME"].ToString();
                        }

                        if (dtCheckIn != null && dtCheckIn.Rows.Count > 0)
                        {
                            var findrow = (from check in dtCheckIn.AsEnumerable()
                                           where check.Field<string>("HEMODIALYSIS_ID") == row.Field<string>("HEMODIALYSIS_ID")
                                           && check.Field<DateTime>("CHECKDATE").ToShortDateString() == row.Field<DateTime>("DIALYSIS_DATE").ToShortDateString()
                                           select check).FirstOrDefault();
                            row["CHECK_NUM"] = findrow != null ? findrow.Field<decimal>("RANKER").ToString() : null;
                            row["CHECK_DATE"] = findrow != null ? findrow.Field<DateTime>("CHECKDATE").ToString() : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.Logger.LogError("获取患者排班列表失败", ex);
            }
            LogHelper.Logger.LogDebug("2");
            string json = Utility.DataTableToJsonBySuccess(dtSchedule);
            LogHelper.Logger.LogDebug(json);

            return json;
        }

        /// <summary>
        /// 更新患者排班表记录
        /// </summary>
        /// <param name="patientSchedule"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/Schedule/SavePatientSchedule")]
        public string SavePatientSchedule(MED_PATIENT_SCHEDULE patientSchedule)
        {
            int result = 0;
            bool success = false;

            try
            {
                if (patientSchedule != null)
                {
                    PatientScheduleModel.MED_PATIENT_SCHEDULEDataTable dtSchedule = scheduleService.GetPatientScheduleSignle((DateTime)patientSchedule.DIALYSIS_DATE, patientSchedule.HEMODIALYSIS_ID);
                    if (dtSchedule != null)
                    {
                        dtSchedule.Rows[0]["STATUS"] = patientSchedule.STATUS;
                        dtSchedule.Rows[0]["START_TIME"] = patientSchedule.START_TIME;
                        dtSchedule.Rows[0]["END_TIME"] = patientSchedule.END_TIME;

                        LogHelper.Logger.LogInfo("开始调用SavePatientSchedule...");
                        LogHelper.Logger.LogInfo("PATIENT_SCHEDULE_ID:" + dtSchedule.Rows[0]["PATIENT_SCHEDULE_ID"] + "|" + "PATIENT_ID:" + dtSchedule.Rows[0]["PATIENT_ID"] + "|" + "STATUS:" + dtSchedule.Rows[0]["STATUS"]);

                        result = scheduleService.SavePatientScheduleInfo(dtSchedule);
                        //结束治疗，开始时间设置为第一条透析参数的时间，结束时间设置为临床表现为“返血0.9%NS 300ml”透析参数的时间
                        if (patientSchedule.STATUS.Equals("2") || patientSchedule.END_TIME != null)
                        {
                            var dtCure = hemoService.GetMainCureByHemoIDAndDate(patientSchedule.HEMODIALYSIS_ID, (DateTime)patientSchedule.DIALYSIS_DATE, (DateTime)patientSchedule.DIALYSIS_DATE);
                            if (dtCure != null && dtCure.Rows.Count > 0) 
                            {
                                var dtParam = hemoService.GetHemoParametersByCureID(dtCure[0].CURE_ID);
                                if (dtParam != null && dtParam.Rows.Count > 0)
                                {
                                    var param = dtParam.OrderBy(row => row.CREATE_DATE).ElementAt(0);
                                    var param2 = dtParam.Where(row => row["CLINICAL_MANIFESTATION"].ToString().Contains("返血0.9%NS 300ml")).OrderByDescending(row => row.CREATE_DATE).ElementAt(0);
                                    dtSchedule.Rows[0]["START_TIME"] = (param["CREATE_DATE"] != DBNull.Value) ? param.CREATE_DATE : dtSchedule.Rows[0]["START_TIME"];
                                    dtSchedule.Rows[0]["END_TIME"] = (param2 != null && param2["CREATE_DATE"] != DBNull.Value) ? param2.CREATE_DATE : dtSchedule.Rows[0]["END_TIME"];
                                    scheduleService.SavePatientScheduleInfo(dtSchedule);
                                }
                            }
                        }

                        //结束治疗，患者透后血压用透析参数最后一条记录的血压写入
                        //if (patientSchedule.STATUS.Equals("2") || patientSchedule.END_TIME != null)
                        //{
                        //    var dtCure = hemoService.GetMainCureByHemoIDAndDate(patientSchedule.HEMODIALYSIS_ID, (DateTime)patientSchedule.DIALYSIS_DATE, (DateTime)patientSchedule.DIALYSIS_DATE);
                        //    if (dtCure != null && dtCure.Rows.Count > 0)
                        //    {
                        //        var dtParam = hemoService.GetHemoParametersByCureID(dtCure[0].CURE_ID);
                        //        if (dtParam != null && dtParam.Rows.Count > 0)
                        //        {
                        //            var param = dtParam.OrderByDescending(row => row.CREATE_DATE).ElementAt(0);
                        //            var param2=dtParam.OrderByDescending(row => row.CREATE_DATE).ElementAt(1);
                        //            dtCure[0].AFTER_SYSTOLIC_PRESSURE = (param["SYSTOLIC_PRESSURE"] != DBNull.Value && param.SYSTOLIC_PRESSURE != 0) ? Utility.CDouble(param.SYSTOLIC_PRESSURE.ToString()) : Utility.CDouble(param2.SYSTOLIC_PRESSURE.ToString());
                        //            dtCure[0].AFTER_DIASTOLIC_PRESSURE = (param["DIASTOLIC_PRESSURE"] != DBNull.Value && param.DIASTOLIC_PRESSURE != 0) ? Utility.CDouble(param.DIASTOLIC_PRESSURE.ToString()) : Utility.CDouble(param2.DIASTOLIC_PRESSURE.ToString());
                        //            dtCure[0].AFTER_BP = (param["CARDIOTACH"] != DBNull.Value && param.CARDIOTACH != 0) ? Utility.CInt(param.CARDIOTACH.ToString()) : Utility.CInt(param2.CARDIOTACH.ToString());
                        //            hemoService.SaveCureMain(dtCure);
                        //        }
                        //    }
                        //}
                        success = true;
                    }
                    else
                    {
                        LogHelper.Logger.LogInfo("要更新的患者排班记录不存在！");
                    }
                }
                else
                {
                    LogHelper.Logger.LogInfo("传入的患者排班记录是空！");
                }
            }
            catch (Exception ex)
            {
                LogHelper.Logger.LogError("更新失败", ex);
            }

            return Utility.StringToJsonBySuccess(result.ToString(), success);
        }

        /// <summary>
        /// 开始治疗
        /// </summary>
        /// <param name="hemoId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/Schedule/StartCure")]
        public string StartCure(string hemoId, string date)
        {
            bool success = false;
            string message = string.Empty;

            using (DbWrapTransaction trans = BaseClass.IDatabase.CreateDbTransaction())
            {
                try
                {
                    LogHelper.Logger.LogInfo("开始调用StartCure...");
                    LogHelper.Logger.LogInfo("输入参数hemoId:" + hemoId + "|" + "date:" + date);

                    int count = hemoService.GetMainCureCountByCreateDate(hemoId, Utility.CDate(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));

                    if (count <= 0)
                    {
                        PatientScheduleModel.MED_PATIENT_SCHEDULEDataTable dtSchedule = scheduleService.GetPatientScheduleSignle(Utility.CDate(date), hemoId);
                        if (dtSchedule != null && dtSchedule.Rows.Count > 0)
                        {
                            LogHelper.Logger.LogInfo("开始调用GetRecipeByHemodialysisIDAndDate...");
                            DataTable dtRecipe = hemoService.GetRecipeByHemodialysisIDAndDate(hemoId, Utility.CDate(date));
                            DataTable dtPatient = patientService.GetPatientListByParams(string.Empty, hemoId);
                            string checkResult = (dtPatient != null && dtPatient.Rows.Count > 0) ? dtPatient.Rows[0]["INFECTIOUS_CHECK_RESULT"].ToString() : string.Empty;
                            string department = (dtPatient != null && dtPatient.Rows.Count > 0) ? dtPatient.Rows[0]["WHAT_DEPARTMENT_IN"].ToString() : string.Empty;

                            if (dtRecipe != null && dtRecipe.Rows.Count > 0)
                            {
                                dtSchedule.Rows[0]["RECIPE_ID"] = dtRecipe.Rows[0]["RECIPE_ID"].ToString();
                                dtSchedule.Rows[0]["START_TIME"] = Utility.CDate(Utility.CDate(date).ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + ":" + DateTime.Now.Second.ToString());
                                scheduleService.SavePatientScheduleInfo(dtSchedule);

                                string strRecipe = scheduleService.GetPatientScheduleRecipeIDByStartTime(hemoId, Utility.CDate(date));
                                dtRecipe = Utility.GetSubTable(dtRecipe, "RECIPE_ID = '" + strRecipe + "'");

                                if (dtRecipe != null && dtRecipe.Rows.Count > 0)
                                {
                                    LogHelper.Logger.LogInfo("开始调用GetMainCureByCureID...");
                                    HemodialysisModel.MED_CURE_MAINDataTable dtCureMain = null;
                                    DataRow drCureMain = null;
                                    string cureId = hemoService.GetNewCureID();

                                    dtCureMain = hemoService.GetMainCureByCureID(cureId);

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

                                    drCureMain["CURE_ID"] = cureId;
                                    drCureMain["RECIPE_ID"] = dtRecipe.Rows[0]["RECIPE_ID"].ToString();
                                    drCureMain["HEMODIALYSIS_ID"] = dtRecipe.Rows[0]["HEMODIALYSIS_ID"].ToString();
                                    drCureMain["CURE_STATUS"] = "3";
                                    drCureMain["PURIFICATION_MODE"] = dtRecipe.Rows[0]["PURIFICATION_MODE"] == DBNull.Value ? "9c01f053-ad09-4873-b68f-b96d03b8572f" : dtRecipe.Rows[0]["PURIFICATION_MODE"].ToString();
                                    drCureMain["CLEAN_UP_TIMES"] = (short)hemoService.GetCleanUpTimes(dtRecipe.Rows[0]["HEMODIALYSIS_ID"].ToString());
                                    drCureMain["VASCULAR_ACCESS_ID"] = dtRecipe.Rows[0]["VASCULAR_ACCESS_ID"].ToString();
                                    drCureMain["MACHINE_TYPE"] = dtRecipe.Rows[0]["FIRST_PURIFIER_MODEL"].ToString();
                                    drCureMain["PURIFIER_NAME"] = dtRecipe.Rows[0]["FIRST_PURIFIER_NAME"].ToString();
                                    drCureMain["CURE_CREATE_DATE"] = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                                    drCureMain["MACHINE_ID"] = dtRecipe.Rows[0]["MACHINE_ID"].ToString();
                                    drCureMain["HEPARIN_SPECIES"] = dtRecipe.Rows[0]["THERAPEUTIC_METHOD"].ToString();
                                    drCureMain["FIRST_DRUG_UNIT"] = dtRecipe.Rows[0]["FIRST_DRUG_UNIT"].ToString();
                                    drCureMain["SECOND_DRUG_UNIT"] = dtRecipe.Rows[0]["SECOND_DRUG_UNIT"].ToString();
                                    drCureMain["PRIMARY_DOCTOR"] = dtRecipe.Rows[0]["USER_ID"].ToString();
                                    drCureMain["VASCULAR_ACCESS_TYPE"] = dtRecipe.Rows[0]["REMARK"].ToString();
                                    drCureMain["DRY_WEIGHT_TAG"] = dtRecipe.Rows[0]["DRY_WEIGHT_REMARK"].ToString();
                                    drCureMain["INFECTIOUS_CHECK_RESULT"] = checkResult;
                                    drCureMain["WHAT_DEPARTMENT_IN"] = department;
                                    drCureMain["DISPLACEMENT_MODE"] = dtRecipe.Rows[0]["DISPLACEMENT_MODE"].ToString();
                                    drCureMain["DISPLACEMENT_RECIPE"] = dtRecipe.Rows[0]["DISPLACEMENT_RECIPE"].ToString();
                                    drCureMain["DISPLACEMENT_SPECIAL_ADJUST"] = dtRecipe.Rows[0]["DISPLACEMENT_SPECIAL_ADJUST"].ToString();
                                    drCureMain["ANTICOAGULANT_USE"] = dtRecipe.Rows[0]["ANTICOAGULANT_USE"].ToString();
                                    drCureMain["SPECIAL_MATTER"] = dtRecipe.Rows[0]["SPECIAL_MATTER"].ToString();
                                    drCureMain["FOCUS_LEVEL"] = dtRecipe.Rows[0]["FOCUS_LEVEL"].ToString();
                                    drCureMain["SENSES"] = dtRecipe.Rows[0]["SENSES"].ToString();
                                    drCureMain["ALLERGIC"] = dtRecipe.Rows[0]["ALLERGIC"].ToString();
                                    drCureMain["BR"] = dtRecipe.Rows[0]["BR"].ToString();

                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["CALCIUM_ION"].ToString()))
                                    {
                                        drCureMain["CALCIUM_ION"] = Utility.CDecimal(dtRecipe.Rows[0]["CALCIUM_ION"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["BLOOW_FLOW"].ToString()))
                                    {
                                        drCureMain["BLOOW_FLOW"] = Utility.CDecimal(dtRecipe.Rows[0]["BLOOW_FLOW"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["DIALYSATE_FLOW"].ToString()))
                                    {
                                        drCureMain["DIALYSATE_FLOW"] = Utility.CDecimal(dtRecipe.Rows[0]["DIALYSATE_FLOW"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["SODION"].ToString()))
                                    {
                                        drCureMain["SODION"] = Utility.CDecimal(dtRecipe.Rows[0]["SODION"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["POTASSIUM_ION"].ToString()))
                                    {
                                        drCureMain["POTASSIUM_ION"] = Utility.CDecimal(dtRecipe.Rows[0]["POTASSIUM_ION"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["FREQUENCY_HOURS"].ToString()))
                                    {
                                        drCureMain["FREQUENCY_HOURS"] = Utility.CDecimal(dtRecipe.Rows[0]["FREQUENCY_HOURS"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["DRY_WEIGHT"].ToString()))
                                    {
                                        drCureMain["DRY_WEIGHT"] = Utility.CDecimal(dtRecipe.Rows[0]["DRY_WEIGHT"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["TODAY_WEIGHT"].ToString()))
                                    {
                                        drCureMain["BEFORE_DRY_WEIGHT"] = Utility.CDecimal(dtRecipe.Rows[0]["TODAY_WEIGHT"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["UFR"].ToString()))
                                    {
                                        drCureMain["UFR"] = Utility.CDecimal(dtRecipe.Rows[0]["UFR"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["FIRST_DRUG_DOSAGE"].ToString()))
                                    {
                                        drCureMain["FIRST_HEPARIN"] = Utility.CDecimal(dtRecipe.Rows[0]["FIRST_DRUG_DOSAGE"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["SECOND_DRUG_DOSAGE"].ToString()))
                                    {
                                        drCureMain["DOSIS_SUSTENTATIVA"] = Utility.CDecimal(dtRecipe.Rows[0]["SECOND_DRUG_DOSAGE"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["FIRST_PURIFIER_M2"].ToString()))
                                    {
                                        drCureMain["PURIFIER_M2"] = Utility.CDecimal(dtRecipe.Rows[0]["FIRST_PURIFIER_M2"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["BICARBONATE_RADICAL"].ToString()))
                                    {
                                        drCureMain["BIRCARBONATE"] = Utility.CDecimal(dtRecipe.Rows[0]["BICARBONATE_RADICAL"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["DISPLACEMENT_LIQUID"].ToString()))
                                    {
                                        drCureMain["FILTRATION_DISPLACEMENT_LIQUID"] = Utility.CDecimal(dtRecipe.Rows[0]["DISPLACEMENT_LIQUID"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["TODAY_BLOODA"].ToString()))
                                    {
                                        drCureMain["BEFORE_SYSTOLIC_PRESSURE"] = Utility.CDecimal(dtRecipe.Rows[0]["TODAY_BLOODA"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["TODAY_BLOODB"].ToString()))
                                    {
                                        drCureMain["BEFORE_DIASTOLIC_PRESSURE"] = Utility.CDecimal(dtRecipe.Rows[0]["TODAY_BLOODB"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["TODAY_BLOODP"].ToString()))
                                    {
                                        drCureMain["BEFORE_BP"] = Utility.CDecimal(dtRecipe.Rows[0]["TODAY_BLOODP"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["FREQUENCY_MINUTE"].ToString()))
                                    {
                                        drCureMain["FREQUENCY_MINUTE"] = Utility.CDecimal(dtRecipe.Rows[0]["FREQUENCY_MINUTE"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["DISPLACEMENT_FLOW"].ToString()))
                                    {
                                        drCureMain["DISPLACEMENT_FLOW"] = Utility.CDecimal(dtRecipe.Rows[0]["DISPLACEMENT_FLOW"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["UFR2"].ToString()))
                                    {
                                        drCureMain["UFR2"] = Utility.CDecimal(dtRecipe.Rows[0]["UFR2"].ToString());
                                    }
                                    if (!string.IsNullOrEmpty(dtRecipe.Rows[0]["BEFORE_TEMPERATURE"].ToString()))
                                    {
                                        drCureMain["BEFORE_TEMPERATURE"] = Utility.CDecimal(dtRecipe.Rows[0]["BEFORE_TEMPERATURE"].ToString());
                                    }

                                    if (dtCureMain.Rows.Count == 0)
                                    {
                                        dtCureMain.Rows.Add(drCureMain);
                                    }

                                    LogHelper.Logger.LogInfo("开始调用SaveCureMain...");
                                    LogHelper.Logger.LogInfo("CURE_ID:" + cureId);
                                    hemoService.SaveCureMain(dtCureMain);

                                    dtSchedule.Rows[0]["STATUS"] = "1";
                                    scheduleService.SavePatientScheduleInfo(dtSchedule);

                                    trans.Commit();
                                    success = true;
                                    message = string.Empty;
                                    LogHelper.Logger.LogInfo("调用StartCure结束...");
                                }
                            }
                        }
                        else
                        {
                            success = true;
                            message = "患者排班记录不存在，请核对！";
                            LogHelper.Logger.LogInfo("患者排班记录不存在...");
                        }
                    }
                    else
                    {
                        success = true;
                        message = "当前日期对应治疗单记录已经存在，请核对！";
                        LogHelper.Logger.LogInfo("当前日期对应治疗单记录已经存在...");
                    }
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    LogHelper.Logger.LogError("开始治疗操作失败", ex);
                }
                finally
                {
                    trans.Dispose();
                }
            }
            return Utility.StringToJsonBySuccess(message, success);
        }

    }
}
