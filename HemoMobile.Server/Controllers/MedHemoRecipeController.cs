/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedHemoRecipeController.cs
// 文件功能描述：透析方案控制器类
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
    public class MedHemoRecipeController : BaseWebApiController<MED_HEMO_RECIPE>
    {
        private MedHemoRecipeService _service = new MedHemoRecipeService(new HemoUnitOfWork());
        private IHemodialysis _objHemodialysisService = ServiceManager.Instance.HemodialysisService;
        private IVascuarAccess _vascuarAccess = ServiceManager.Instance.VascuarAccessService;
        private IPatientSchedule _patientScheduleService = ServiceManager.Instance.PatientSchedule;
        private IConfig _configService = ServiceManager.Instance.ConfigService;

        public override IBaseService<MED_HEMO_RECIPE> Service
        {
            get
            {
                return _service ?? (_service = new MedHemoRecipeService(new HemoUnitOfWork()));
            }
        }

        /// <summary>
        /// 根据透析编码获取透析长期透析方案
        /// </summary>
        /// <param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/GetRecipeListByHemoId")]
        public string GetRecipeListByHemoId(string hemoId)
        {
            DataTable dt = _objHemodialysisService.GetMainCureListByHemoID(hemoId);
            return Utility.DataTableToJsonBySuccess(dt);
        }

        /// <summary>
        /// 根据id获取透析方案详细信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/GetRecipeById")]
        public string GetRecipeById(string id)
        {
            return Utility.DataTableToJsonBySuccess(_objHemodialysisService.GetRecipeByRecipeID(id));
        }

        /// <summary>
        /// 获取透析方案列表
        /// </summary>
        /// <param name="hemoId"></param>
        /// <param name="purification_Mode"></param>
        /// <param name="therapeutic_method"></param>
        /// <param name="beginDate"></param>
        /// <param name="endDate"></param>
        /// <param name="Status"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/GetLongRecipeList")]
        public string GetLongRecipeList(string hemoId, string purification_Mode, string therapeutic_method, string beginDate, string endDate, string Status)
        {
            DataTable dt = null;
            dt = _objHemodialysisService.GetQueryRecipeList(hemoId);
            StringBuilder strSqlQuery = new StringBuilder();
            strSqlQuery.Append("1=1");

            if (Status != null)
            {
                if (Status == "3")
                {
                    strSqlQuery.Append(" and cure_status ='3'");
                }
            }

            if (purification_Mode != null && purification_Mode.Length > 0)
            {
                strSqlQuery.Append(" and PURIFICATION_MODE = " + purification_Mode);
            }

            if (therapeutic_method != null && therapeutic_method.Length > 0)
            {
                strSqlQuery.Append(" and therapeutic_method = " + therapeutic_method);
            }
            strSqlQuery.Append(" and (status='0') and recipe_type ='0'");

            if (beginDate != null && beginDate.Length > 0)
            {
                strSqlQuery.Append(" and recipe_date >='" + beginDate + "'");
            }

            if (endDate != null && endDate.Length > 0)
            {
                strSqlQuery.Append(" and recipe_date <='" + endDate + "'");
            }
            dt = Utility.GetSubTable(dt, strSqlQuery.ToString(), "recipe_date desc");

            return Utility.DataTableToJsonBySuccess(dt);
        }

        /// <summary>
        /// 保存透析方案信息
        /// </summary>
        /// <param name="hemoRecipe"></param>
        /// <param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/SaveMedHemoRecipe")]
        public string SaveMedHemoRecipe(MED_HEMO_RECIPE hemoRecipe, string hemoId)
        {
            bool success = false;
            string message = string.Empty;
            bool isAdd = false;
            HemodialysisModel.MED_HEMO_RECIPEDataTable _recipeDatatable = null;
            _recipeDatatable = _objHemodialysisService.GetRecipeByRecipeID(hemoRecipe.RECIPE_ID);
            if (_recipeDatatable == null)
            {
                _recipeDatatable = new HemodialysisModel.MED_HEMO_RECIPEDataTable();
            }

            if (hemoRecipe != null)
            {

               if (string.IsNullOrEmpty(hemoRecipe.RECIPE_ID) )
               {
               isAdd =true;
               }

               if (IsDataValidate(isAdd, true, out message, hemoRecipe))
                {
                    if (SaveData(hemoRecipe, out message, hemoId, _recipeDatatable) > 0)
                    {
                        //插入临时医嘱信息
                        insertPatientTodayRecipe(hemoRecipe.RECIPE_TYPE, hemoRecipe.HEMODIALYSIS_ID);
                        success = true;
                        message = "已成功保存透析方案";
                    }
                    else
                    {
                        success = true;
                        message = "保存透析方案失败";
                    }
                }
            }
            else
            {
                LogHelper.Logger.LogInfo("无透析方案信息，保存失败");
            }
            return Utility.StringToJsonBySuccess(message,success);
        }
        /// <summary>
        /// 获取净化器类型
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/GetPurifierModel")]
        public string GetPurifierModel()
        {
            return Utility.DataTableToJsonBySuccess(_configService.GetConfigList(string.Empty, string.Empty, "净化器类型", "1") as DataTable);
        }

        /// <summary>
        /// 获取透析膜
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/GetPurifierName")]
        public string GetPurifierName()
        {
            return Utility.DataTableToJsonBySuccess(_configService.GetConfigList(string.Empty, string.Empty, "透析膜", "1") as DataTable);
        }

        /// <summary>
        /// 获取治疗方法
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/GetTheRapeuticMethod")]
        public string GetTheRapeuticMethod()
        {
            return Utility.DataTableToJsonBySuccess(_configService.GetConfigList(string.Empty, string.Empty, "治疗方法", "1") as DataTable);
        }

        /// <summary>
        /// 获取药品单位
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/GetDrugUnit")]
        public string GetDrugUnit()
        {
            return Utility.DataTableToJsonBySuccess(_configService.GetConfigList(string.Empty, string.Empty, "药品单位", "1") as DataTable);
        }

        /// <summary>
        /// 获取注射方式
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/GetDrugModel")]
        public string GetDrugModel()
        {
            return Utility.DataTableToJsonBySuccess(_configService.GetConfigList(string.Empty, string.Empty, "注射方式", "1") as DataTable);
        }

        /// <summary>
        /// 获取血管通路
        /// </summary>
        ///<param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/GetVasularAccessIdByHemoId")]
        public string GetVasularAccessIdByHemoId(string hemoId)
        {
            return Utility.DataTableToJsonBySuccess(_objHemodialysisService.GetItemListByHemoIDandItemType(hemoId, "血管通路") as DataTable);
        }

        /// <summary>
        /// 获取历次干体重
        /// </summary>
        ///<param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedHemoRecipe/GetDryWeightByHemoId")]
        public string GetDryWeightByHemoId(string hemoId)
        {
            return Utility.DataTableToJsonBySuccess(_objHemodialysisService.GetDryWeightListByHemoID(hemoId) as DataTable);
        }
        

        /// <summary>
        /// 根据当前患者排班患者插入当天的处方数据
        /// </summary>
        private void insertPatientTodayRecipe(string recipe_Type,string hemoId)
        {
            DateTime date = Utility.CDate(_patientScheduleService.GetServerDate()).Date;
            DateTime startWeek = Utility.GetMonday(date).Date;
            DateTime endWeek = startWeek.AddDays(6).Date;
            DateTime dt = new DateTime();
            if (recipe_Type.ToString() == "1")
            {
                dt = date;
                _objHemodialysisService.DeleteUnExcuteRecipeByHemoID(hemoId, dt);
                for (int i = 0; i < 14; i++)
                {
                    if (date <= startWeek.AddDays(i))
                        _objHemodialysisService.CreatePatientRecipeBydate(startWeek.AddDays(i));
                }
            }
        }


        private bool IsDataValidate(bool isAdd,bool result, out string message, MED_HEMO_RECIPE hemoRecipe)
        {
            result = true;
            message = string.Empty;
            if (string.IsNullOrEmpty(hemoRecipe.PURIFICATION_MODE))
            {
                result = false;
                message = "请选择净化方式。";
                return false;
            }
            if (hemoRecipe.RECIPE_DATE == null)
            {
                result = false;
                message = "请输入处方日期。";
                return false;
            }
            if (string.IsNullOrEmpty(hemoRecipe.FIRST_PURIFIER_MODEL ))
            {
                result = false;
                message = "请选择净化器型号。";
                return false;
            }
            decimal dTemp = 0;
            //钠	135~145
            dTemp = Utility.CDecimal(hemoRecipe.SODION.ToString());
            if (dTemp > 145 || dTemp < 135)
            {
                result = false;
                message = "钠离子的值正常范围在135~145之间。";
                return false;
            }

            //钾	0~4
            dTemp = Utility.CDecimal(hemoRecipe.POTASSIUM_ION.ToString());
            if (dTemp > 4 || dTemp < 0)
            {
                result = false;
                message = "钾离子的值正常范围在0~4之间。";
                return false;
            }

            //钙	1.25~1.75
            dTemp = Utility.CDecimal(hemoRecipe.CALCIUM_ION.ToString());
            if (double.Parse(dTemp.ToString()) < 1.25 || double.Parse(dTemp.ToString()) > 1.75)
            {
                result = false;
                message = "钙离子的值正常范围在1.25~1.75之间。";
                return false;
            }

            //碳酸氢根	30~40
            dTemp = Utility.CDecimal(hemoRecipe.BICARBONATE_RADICAL.ToString());
            if (dTemp < 30 || dTemp > 40)
            {
                result = false;
                message = "碳酸氢根的值正常范围在30~40之间。";
                return false;
            }

            //验证血管通路是否存在
            HemoModel.MED_VASCULAR_ACCESSDataTable vTable = _vascuarAccess.GetVascularAccessListByHEMODIALYSIS_ID(hemoRecipe.HEMODIALYSIS_ID);
            if (vTable == null || vTable.Rows.Count <= 0)
            {
                result = false;
                message = "选择的血管通路类型尚未建立，请先建立病人的血管通路信息。";
                return false;
            }


            string strVASCULAR_ACCESS_ID = hemoRecipe.VASCULAR_ACCESS_ID.ToString();
            if (strVASCULAR_ACCESS_ID.Length == 0)
            {
                result = false;
                message = "请选择病人血管通路。";
                return false;
            }
            else
            {
                if (vTable != null && vTable.Rows.Count > 0)
                {
                    DataTable tmpTable = Utility.GetSubTable((DataTable)vTable, "VASCULAR_ACCESS_TYPE='" + strVASCULAR_ACCESS_ID + "'");
                    if (tmpTable.Rows.Count == 0)
                    {
                        result = false;
                        message = "选择的血管通路类型尚未建立，请先建立病人的血管通路信息。";
                        return false;
                    }
                }
            }

            //判断透析处方有效的状态数量--界面上启用处方不显示，所以该卡点可能作废
            //dTemp = _objHemodialysisService.GetRecipeStatusCountByHemoID(hemoRecipe.HEMODIALYSIS_ID);
            //if (dTemp == 0 && chkStatus.Checked == false)
            //{
            //    result = false;
            //    message = "请设置一张启用的透析处方。";
            //    return false;
            //}

            DataTable dt = _objHemodialysisService.GetMainCureListByHemoID(hemoRecipe.HEMODIALYSIS_ID);
            if (dt != null && dt.Rows.Count > 0)
            {
                if (dt.Rows.Count >= 1)
                {
                    if (isAdd)  //新增时
                    {
                        result = false;
                        message = "已存在一条长期医嘱，请先停用当前长期医嘱。";
                        return false;
                    }
                }
            }
            return true;
        }

        private int SaveData(MED_HEMO_RECIPE hemoRecipe,out string message,string hemoId,HemodialysisModel.MED_HEMO_RECIPEDataTable _recipeDatatable)
        {
            int rCount = 0;
            DataRow dr;
            int result = 0;
            _recipeDatatable.Rows[0]["BICARBONATE_RADICAL"] = hemoRecipe.BICARBONATE_RADICAL;
            _recipeDatatable.Rows[0]["BLOOD_DISPLACEMENT"] = hemoRecipe.BLOOD_DISPLACEMENT;
            _recipeDatatable.Rows[0]["BLOOW_FLOW"] = hemoRecipe.BLOOW_FLOW;
            _recipeDatatable.Rows[0]["CALCIUM_ION"] = hemoRecipe.CALCIUM_ION;
            _recipeDatatable.Rows[0]["DIALYSATE_FLOW"] = hemoRecipe.DIALYSATE_FLOW;
            _recipeDatatable.Rows[0]["DIALYSATE_TEMPERATURE"] = hemoRecipe.DIALYSATE_TEMPERATURE;
            _recipeDatatable.Rows[0]["DISPLACEMENT_LIQUID"] = hemoRecipe.DISPLACEMENT_LIQUID;
            _recipeDatatable.Rows[0]["DRY_WEIGHT"] = hemoRecipe.DRY_WEIGHT;
            _recipeDatatable.Rows[0]["FIRST_DRUG_DOSAGE"] = hemoRecipe.FIRST_DRUG_DOSAGE;
            _recipeDatatable.Rows[0]["FIRST_DRUG_MODE"] = hemoRecipe.FIRST_DRUG_MODE;
            _recipeDatatable.Rows[0]["FIRST_DRUG_NAME"] = hemoRecipe.FIRST_DRUG_NAME;
            _recipeDatatable.Rows[0]["FIRST_DRUG_UNIT"] = hemoRecipe.FIRST_DRUG_UNIT;
            _recipeDatatable.Rows[0]["FIRST_PURIFIER_KOA"] = hemoRecipe.FIRST_PURIFIER_KOA;
            _recipeDatatable.Rows[0]["FIRST_PURIFIER_KUF"] = hemoRecipe.FIRST_PURIFIER_KUF;
            _recipeDatatable.Rows[0]["FIRST_PURIFIER_M2"] = hemoRecipe.FIRST_PURIFIER_M2;
            _recipeDatatable.Rows[0]["FIRST_PURIFIER_MODEL"] = hemoRecipe.FIRST_PURIFIER_MODEL;
            _recipeDatatable.Rows[0]["FIRST_PURIFIER_NAME"] = hemoRecipe.FIRST_PURIFIER_NAME;
            _recipeDatatable.Rows[0]["FREQUENCY_HOURS"] = hemoRecipe.FREQUENCY_HOURS;
            _recipeDatatable.Rows[0]["FREQUENCY_TIMES"] = hemoRecipe.FREQUENCY_TIMES;
            _recipeDatatable.Rows[0]["FREQUENCY_WEEK"] = hemoRecipe.FREQUENCY_WEEK;
            _recipeDatatable.Rows[0]["HEMODIALYSIS_ID"] = hemoRecipe.HEMODIALYSIS_ID;
            _recipeDatatable.Rows[0]["PATIENT_ID"] = hemoRecipe.PATIENT_ID;
            _recipeDatatable.Rows[0]["POTASSIUM_ION"] = hemoRecipe.POTASSIUM_ION;
            _recipeDatatable.Rows[0]["PURIFICATION_MODE"] = hemoRecipe.PURIFICATION_MODE;
            _recipeDatatable.Rows[0]["RECIPE_DATE"] = hemoRecipe.RECIPE_DATE;
            _recipeDatatable.Rows[0]["RECIPE_ID"] = hemoRecipe.RECIPE_ID;
            _recipeDatatable.Rows[0]["RECIPE_TYPE"] = hemoRecipe.RECIPE_TYPE;
            _recipeDatatable.Rows[0]["REMARK"] = hemoRecipe.REMARK;
            _recipeDatatable.Rows[0]["SECOND_DRUG_DOSAGE"] = hemoRecipe.SECOND_DRUG_DOSAGE;
            _recipeDatatable.Rows[0]["SECOND_DRUG_MODE"] = hemoRecipe.SECOND_DRUG_MODE;
            _recipeDatatable.Rows[0]["SECOND_DRUG_NAME"] = hemoRecipe.SECOND_DRUG_NAME;
            _recipeDatatable.Rows[0]["SECOND_DRUG_UNIT"] = hemoRecipe.SECOND_DRUG_UNIT;
            _recipeDatatable.Rows[0]["SECOND_PURIFIER_KOA"] = hemoRecipe.SECOND_PURIFIER_KOA;
            _recipeDatatable.Rows[0]["SECOND_PURIFIER_KUF"] = hemoRecipe.SECOND_PURIFIER_KUF;
            _recipeDatatable.Rows[0]["SECOND_PURIFIER_M2"] = hemoRecipe.SECOND_PURIFIER_M2;
            _recipeDatatable.Rows[0]["SECOND_PURIFIER_MODEL"] = hemoRecipe.SECOND_PURIFIER_MODEL;
            _recipeDatatable.Rows[0]["SECOND_PURIFIER_NAME"] = hemoRecipe.SECOND_PURIFIER_NAME;
            _recipeDatatable.Rows[0]["SODION"] = hemoRecipe.SODION;
            _recipeDatatable.Rows[0]["SPKT_V"] = hemoRecipe.SPKT_V;
            _recipeDatatable.Rows[0]["STATUS"] = hemoRecipe.STATUS;
            _recipeDatatable.Rows[0]["THERAPEUTIC_METHOD"] = hemoRecipe.THERAPEUTIC_METHOD;
            _recipeDatatable.Rows[0]["TODAY_BLOODA"] = hemoRecipe.TODAY_BLOODA;
            _recipeDatatable.Rows[0]["TODAY_BLOODB"] = hemoRecipe.TODAY_BLOODB;
            _recipeDatatable.Rows[0]["TODAY_BLOODP"] = hemoRecipe.TODAY_BLOODP;
            _recipeDatatable.Rows[0]["TODAY_WEIGHT"] = hemoRecipe.TODAY_WEIGHT;
            _recipeDatatable.Rows[0]["UFR"] = hemoRecipe.UFR;
            _recipeDatatable.Rows[0]["URR"] = hemoRecipe.URR;
            _recipeDatatable.Rows[0]["USER_ID"] = hemoRecipe.USER_ID;
            _recipeDatatable.Rows[0]["VASCULAR_ACCESS_ID"] = hemoRecipe.VASCULAR_ACCESS_ID;
            DataTable dt = _recipeDatatable;
            message = string.Empty;
            if (hemoRecipe.RECIPE_ID.Length == 0)
            {
                if (hemoRecipe.RECIPE_TYPE == "1")
                {
                    rCount = _objHemodialysisService.GetRecipeCountByPurificationMode(hemoRecipe.HEMODIALYSIS_ID, "");

                    if (rCount >= 1)
                    {
                        message ="已经存一张长期医嘱，请先停止在开立新的医嘱。";
                        return 0;
                    }
                }
                else
                {
                    rCount = _objHemodialysisService.GetTempRecipeCountByDate(hemoRecipe.HEMODIALYSIS_ID, Utility.CDate(hemoRecipe.RECIPE_DATE.ToString()));
                    if (rCount >= 1)
                    {
                        message = "已经存一张当天的临时医嘱，请作废后重开临时医嘱。";
                        return 0;
                    }
                }

                hemoRecipe.RECIPE_ID = _objHemodialysisService.GetNewRecipeID();
                _recipeDatatable = new HemodialysisModel.MED_HEMO_RECIPEDataTable();
                dr = _recipeDatatable.NewRow();
                dr["RECIPE_ID"] = hemoRecipe.RECIPE_ID;
                dr["HEMODIALYSIS_ID"] = hemoId;
                dr["USER_ID"] = hemoRecipe.USER_ID;
                dr["DRY_WEIGHT"] = hemoRecipe.DRY_WEIGHT;
                dr["UFR"] = hemoRecipe.UFR;
                dr["STATUS"] = "1";
                dr["REMARK"] = hemoRecipe.REMARK;
                dr["RECIPE_TYPE"] = hemoRecipe.RECIPE_TYPE;//处方类型：0：临时 1：长期
                if (hemoRecipe.RECIPE_DATE != null) //RECIPE_DATE
                {
                    dr["RECIPE_DATE"] = Utility.CDate(hemoRecipe.RECIPE_DATE.ToString()).ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + ":" + DateTime.Now.Second;
                }
                else
                {
                    dr["RECIPE_DATE"] = System.DateTime.Now;
                }
                _recipeDatatable.Rows.Add(dr);
            }
            else
            {
                //判断该处方是否被执行如果已经被执行则不能修改保存
                int cCount = _objHemodialysisService.GetRecipeCountInCureList(hemoRecipe.RECIPE_ID);
                if (cCount >= 1)
                {
                    message = "该处方已经被执行，不能修改处方。";
                    return 0;
                }
                //2015-08-28 刘超 判断处方是否已经确定，如果确定不能修改
                cCount = 0;
                if (hemoRecipe.RECIPE_DATE != null) 
                {
                    _recipeDatatable.Rows[0]["RECIPE_DATE"] = Utility.CDate(hemoRecipe.RECIPE_DATE.ToString()).ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + ":" + DateTime.Now.Second;
                }
                else
                {
                    _recipeDatatable.Rows[0]["RECIPE_DATE"] = System.DateTime.Now;
                }
                _recipeDatatable.Rows[0]["DRY_WEIGHT"] = hemoRecipe.DRY_WEIGHT;
                _recipeDatatable.Rows[0]["UFR"] = hemoRecipe.UFR;
            }

  
            dt = _recipeDatatable;
            if (hemoRecipe.RECIPE_DATE != null) 
            {
                dt.Rows[0]["RECIPE_DATE"] = Utility.CDate(hemoRecipe.RECIPE_DATE.ToString()).ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + ":" + DateTime.Now.Second;
            }
            else
            {
                dt.Rows[0]["RECIPE_DATE"] = System.DateTime.Now;
            }

            if (dt != null && dt.Rows.Count > 0)
            {
                result = _objHemodialysisService.SaveRecipe((HemodialysisModel.MED_HEMO_RECIPEDataTable)dt);
            }
            return result;
        }





    }
}
