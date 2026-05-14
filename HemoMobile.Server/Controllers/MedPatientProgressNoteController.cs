/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedPatientProgressNoteController.cs
// 文件功能描述：病程记录控制器类
// 创建标识：刘配齐-2016-9-20
// 修改时间：
// 修改人：
// 修改描述：
----------------------------------------------------------------*/

using Hemo.IService;
using Hemo.IService.Config;
using Hemo.Model;
using Hemo.Service;
using HemoMobile.Entities;
using HemoMobile.SeedWork.Controller;
using HemoMobile.SeedWork.Log;
using HemoMobile.SeedWork.Service;
using HemoMobile.Services;
using HemoMobile.UnitOfWork;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;

namespace HemoMobile.Server.Controllers
{
    public class MedPatientProgressNoteController : BaseWebApiController<MED_PATIENT_PROGRESS_NOTE>
    {
        private MedPatientProgressNoteService _service = new MedPatientProgressNoteService(new HemoUnitOfWork());
        private IHemodialysis _hemodialysisService = ServiceManager.Instance.HemodialysisService;
        public override IBaseService<MED_PATIENT_PROGRESS_NOTE> Service
        {
            get
            {
                return _service ?? (_service = new MedPatientProgressNoteService(new HemoUnitOfWork()));
            }
        }
        /// <summary>
        /// 根据透析编号获取病程记录列表
        /// </summary>
        /// <param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedPatientProgressNote/GetListByHemoId")]
        public string GetListByHemoId(string hemoId)
        {
            LogHelper.Logger.LogInfo("开始调用Api/MedPatientProgressNote/GetListByHemoId...");
            LogHelper.Logger.LogInfo("hemoId:" + hemoId);
            string result = string.Empty;
            HemodialysisModel.MED_PATIENT_PROGRESS_NOTEDataTable progressNodeDataTable;
            progressNodeDataTable = _hemodialysisService.GetPatientProgressNoteByHemoId(hemoId);
            result = Utility.DataTableToJsonBySuccess(progressNodeDataTable as DataTable);
            LogHelper.Logger.LogInfo("调用结束...");
            return result;
        }
        /// <summary>
        /// 根据ID获取病程记录详细信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedPatientProgressNote/GetReportInfoById")]
        public string GetReportInfoById(string id)
        {
            LogHelper.Logger.LogInfo("开始调用Api/MedPatientProgressNote/GetReportInfoById...");
            LogHelper.Logger.LogInfo("id:" + id);
            string result = string.Empty;
            DataTable progressNodeDataTable;
            progressNodeDataTable = new HemodialysisModel.MED_PATIENT_PROGRESS_NOTEDataTable();
            progressNodeDataTable = _hemodialysisService.GetPatientProgressNoteById(id);
            result = Utility.DataTableToJsonBySuccess(progressNodeDataTable as DataTable);
            LogHelper.Logger.LogInfo("调用结束...");
            return result;
        }
        /// <summary>
        /// 根据ID删除病程记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/MedPatientProgressNote/DeleteListById")]
        public string DeleteListById(string id)
        {
            LogHelper.Logger.LogInfo("开始调用Api/MedPatientProgressNote/DeleteListById...");
            LogHelper.Logger.LogInfo("id:" + id);
            int result = 0;
            result = _hemodialysisService.DeletePatientProgressNoteById(id);
            LogHelper.Logger.LogInfo("调用结束...");
            return Utility.StringToJsonBySuccess(result.ToString(), true);
        }
        /// <summary>
        /// 保存病程记录
        /// </summary>
        /// <param name="patientProgressNote"></param>
        /// <param name="hemoId"></param>
        /// <param name="patientId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/MedPatientProgressNote/Save")]
        public string Save(MED_PATIENT_PROGRESS_NOTE patientProgressNote, string hemoId, string patientId)
        {
            LogHelper.Logger.LogInfo("开始调用Api/MedPatientProgressNote/Save...");
            LogHelper.Logger.LogInfo("hemoId:" + hemoId);
            LogHelper.Logger.LogInfo("patientId:" + patientId);
            int result = 0;
            bool success = false;
            if (patientProgressNote != null)
            {
                HemodialysisModel.MED_PATIENT_PROGRESS_NOTEDataTable progressNodeDataTable = null;
                DataRow progressNodeRow;
                progressNodeRow = _hemodialysisService.GetPatientProgressNoteByHemoId(hemoId).FirstOrDefault(r => r.ID == patientProgressNote.ID);

                if (progressNodeRow != null)
                {
                    progressNodeDataTable.Rows.Add(progressNodeRow);
                }

                if (progressNodeDataTable.Rows.Count > 0)
                {
                    LogHelper.Logger.LogInfo("编辑行操作...");
                    progressNodeRow = progressNodeDataTable.Rows[0];
                }
                else
                {
                    LogHelper.Logger.LogInfo("插入行操作...");
                    progressNodeRow = progressNodeDataTable.NewRow();
                }

                if (string.IsNullOrEmpty(patientProgressNote.ID))
                {
                    patientProgressNote.ID = System.Guid.NewGuid().ToString();
                }

                if (string.IsNullOrEmpty(patientProgressNote.IS_DELETE))
                {
                    patientProgressNote.IS_DELETE = "0";
                }
                if (string.IsNullOrEmpty(patientProgressNote.HEMODIALYSIS_ID))
                {
                    patientProgressNote.HEMODIALYSIS_ID = hemoId;
                }
                if (string.IsNullOrEmpty(patientProgressNote.PATIENT_ID))
                {
                    patientProgressNote.PATIENT_ID = patientId;
                }
                progressNodeRow["ID"] = patientProgressNote.ID;
                progressNodeRow["PATIENT_ID"] = patientProgressNote.PATIENT_ID;
                progressNodeRow["HEMODIALYSIS_ID"] = patientProgressNote.HEMODIALYSIS_ID;
                progressNodeRow["PROGRESS_NODE"] = patientProgressNote.PROGRESS_NODE;
                progressNodeRow["DOCTOR_ID"] = patientProgressNote.DOCTOR_ID;
                progressNodeRow["CREATE_DATE"] = patientProgressNote.CREATE_DATE;
                progressNodeRow["IS_DELETE"] = patientProgressNote.IS_DELETE;
                progressNodeRow["COMPLAINTS"] = patientProgressNote.COMPLAINTS;
                progressNodeRow["CAPACITY_CONTROL"] = patientProgressNote.CAPACITY_CONTROL;
                progressNodeRow["DRY_WEIHGT"] = patientProgressNote.DRY_WEIHGT;
                progressNodeRow["MAX_DRY_WEIHGT"] = patientProgressNote.MAX_DRY_WEIHGT;
                progressNodeRow["PERCENT_DRY_WEIGHT"] = patientProgressNote.PERCENT_DRY_WEIGHT;
                progressNodeRow["BLOOD_CONTROL"] = patientProgressNote.BLOOD_CONTROL;
                progressNodeRow["HIGH_BLOOD_PRESSURE"] = patientProgressNote.HIGH_BLOOD_PRESSURE;
                progressNodeRow["LOW_BLOOD_PRESSURE"] = patientProgressNote.LOW_BLOOD_PRESSURE;
                progressNodeRow["VASCULAR_ACCESS"] = patientProgressNote.VASCULAR_ACCESS;
                progressNodeRow["THERAPEUTIC_METHOD"] = patientProgressNote.THERAPEUTIC_METHOD;
                progressNodeRow["ERYTHROPOIETIN"] = patientProgressNote.ERYTHROPOIETIN;
                progressNodeRow["PURIFICATION_MODE"] = patientProgressNote.PURIFICATION_MODE;
                progressNodeRow["COMPLICATION"] = patientProgressNote.COMPLICATION;
                progressNodeRow["VASCULAR_ACCESS_NOTE"] = patientProgressNote.VASCULAR_ACCESS_NOTE;
                progressNodeRow["THERAPEUTIC_METHOD_NOTE"] = patientProgressNote.THERAPEUTIC_METHOD_NOTE;
                progressNodeRow["ANEMIA_CORRECTION"] = patientProgressNote.ANEMIA_CORRECTION;
                progressNodeRow["ANEMIA_CORRECTION_NOTE"] = patientProgressNote.ANEMIA_CORRECTION_NOTE;
                progressNodeRow["ANEMIA_CORRECTION_BAD"] = patientProgressNote.ANEMIA_CORRECTION_BAD;
                progressNodeRow["BONE_MINERAL"] = patientProgressNote.BONE_MINERAL;
                progressNodeRow["BONE_MINERAL_NOTE"] = patientProgressNote.BONE_MINERAL_NOTE;
                progressNodeRow["BONE_MINERAL_BAD"] = patientProgressNote.BONE_MINERAL_BAD;
                progressNodeRow["NUTRITIONAL_STATUS"] = patientProgressNote.NUTRITIONAL_STATUS;
                progressNodeRow["NUTRITIONAL_STATUS_NOTE"] = patientProgressNote.NUTRITIONAL_STATUS_NOTE;
                progressNodeRow["NUTRITIONAL_STATUS_BAD"] = patientProgressNote.NUTRITIONAL_STATUS_BAD;
                progressNodeRow["VASCULAR_ACCESS_CHANGE"] = patientProgressNote.VASCULAR_ACCESS_CHANGE;
                progressNodeRow["THERAPEUTIC_METHOD_CHANGE"] = patientProgressNote.THERAPEUTIC_METHOD_CHANGE;
                progressNodeRow["COMPLAINTS_CONTENT"] = patientProgressNote.COMPLAINTS_CONTENT;
                progressNodeRow["VASCULAR_ACCESS_SUGADJ"] = patientProgressNote.VASCULAR_ACCESS_SUGADJ;
                progressNodeRow["THERAPEUTIC_METHOD_SUGADJ"] = patientProgressNote.THERAPEUTIC_METHOD_SUGADJ;
                progressNodeRow["ANEMIA_CORRECTION_SUGADJ"] = patientProgressNote.ANEMIA_CORRECTION_SUGADJ;
                progressNodeRow["BONE_MINERAL_SUGADJ"] = patientProgressNote.BONE_MINERAL_SUGADJ;
                progressNodeRow["NUTRITIONAL_STATUS_SUGADJ"] = patientProgressNote.NUTRITIONAL_STATUS_SUGADJ;

                if (progressNodeDataTable.Rows.Count == 0)
                {

                    progressNodeDataTable.Rows.Add(progressNodeRow);
                }
                result = _hemodialysisService.SavePatientProgressNoteInfo(progressNodeDataTable);
                success = true;
            }
            else
            {
                success = true;
                LogHelper.Logger.LogInfo("要保存的数据为空");
            }
            LogHelper.Logger.LogInfo("调用结束...");
            return Utility.StringToJsonBySuccess(result.ToString(), success);
        }
    }
}