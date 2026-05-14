/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：PatientCheckController.cs
// 文件功能描述：患者检查服务类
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
using Hemo.IService.Lab;
using Hemo.Service;
using Hemo.Utilities;
using Hemo.Model;
using System.Text;
using Hemo.IService.Config;
using System.Configuration;
using Hemo.IService.Permission;
using System.Collections;
using HemoMobile.SeedWork.Log;

namespace HemoMobile.Server.Controllers
{
    public class PatientCheckController : ApiController
    {
        private IPatient _patientService = ServiceManager.Instance.PatientService;
        private ILab _labService = ServiceManager.Instance.LabService;

        /// <summary>
        /// 根据患者ID，岂止日期，获取检查记录信息
        /// </summary>
        /// <param name="patientId"></param>
        /// <param name="beaginDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/PatientCheck/GetMainListByPatientIdAndDate")]
        public string GetMainListByPatientIdAndDate(string patientId, string admission_Number, string beaginDate, string endDate)
        {
            string result = string.Empty;
            DataTable _dtPatientLab = new DataTable();
            if (!string.IsNullOrEmpty(beaginDate) && !string.IsNullOrEmpty(endDate))
            {
                _dtPatientLab = _labService.GetPatientLabListByDate(patientId, HemoMobile.Services.Utility.CDate(beaginDate), HemoMobile.Services.Utility.CDate(endDate));
                if (_dtPatientLab == null || _dtPatientLab.Rows.Count == 0)
                {
                    if (admission_Number.Length > 0)
                    {
                        _dtPatientLab = _labService.GetPatientLabListByDate(admission_Number, HemoMobile.Services.Utility.CDate(beaginDate), HemoMobile.Services.Utility.CDate(endDate));
                    }
                }
            }
            else
            {
                _dtPatientLab = _labService.GetPatientLabList(patientId);
                if (_dtPatientLab == null || _dtPatientLab.Rows.Count == 0)
                {
                    if (admission_Number.Length > 0)
                    {
                        _dtPatientLab = _labService.GetPatientLabList(admission_Number);
                    }
                }
            }
            ArrayList al = new ArrayList();
            var groupList = (from r in _dtPatientLab.AsEnumerable()
                             select new
                             {
                                 TEST_NO = r["TEST_NO"].ToString(),
                                 SPECIMEN = r["SPECIMEN"].ToString(),
                                 SUBJECT = r["SUBJECT"].ToString(),
                                 RESULTS_RPT_DATE_TIME = r["RESULTS_RPT_DATE_TIME"].ToString()
                             }).Distinct().ToList();

            var dtTemp = new DataTable();
            dtTemp.Columns.Add("TEST_NO", System.Type.GetType("System.String"));
            dtTemp.Columns.Add("SPECIMEN", System.Type.GetType("System.String"));
            dtTemp.Columns.Add("SUBJECT", System.Type.GetType("System.String"));
            dtTemp.Columns.Add("RESULTS_RPT_DATE_TIME", System.Type.GetType("System.String"));
            for (int i = 0; i < groupList.ToArray().Length; i++)
            {
                var drTemp = dtTemp.NewRow();
                drTemp["TEST_NO"] = groupList[i].TEST_NO.ToString();
                drTemp["SPECIMEN"] = groupList[i].SPECIMEN.ToString();
                drTemp["SUBJECT"] = groupList[i].SUBJECT.ToString();
                drTemp["RESULTS_RPT_DATE_TIME"] = groupList[i].RESULTS_RPT_DATE_TIME.ToString();
                dtTemp.Rows.Add(drTemp);
            }
            result = HemoMobile.Services.Utility.DataTableToJsonBySuccess(dtTemp);
            //if (al.Count > 0)
            //{
            //    ArrayList dt = new ArrayList();
            //    for (int i = 0; i < al.Count; i++)
            //    {
            //        foreach (var item in groupList.ToList())
            //        {
            //            if (al[i].ToString().Contains(item.SUBJECT) || item.SUBJECT.ToString().Contains(al[i].ToString()))
            //            {
            //                dt.Add(item);
            //            }
            //        }
            //    }

            //}
            //else
            //{
            //    //
            //}
            return result;
        }

        /// <summary>
        ///  根据检查记录信息获取检查项目信息
        /// </summary>
        /// <param name="testNo"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/PatientCheck/GetItemListByTestNo")]
        public string GetItemListByTestNo(string testNo, string patientId, string admission_Number, string beaginDate, string endDate)
        {
            LogHelper.Logger.LogInfo("开始调用:GetItemListByTestNo。。。");
            LogHelper.Logger.LogInfo("testNo:" + testNo);

            DataTable _dtPatientLab = new DataTable();
            if (!string.IsNullOrEmpty(beaginDate) && !string.IsNullOrEmpty(endDate))
            {
                _dtPatientLab = _labService.GetPatientLabListByDate(patientId, HemoMobile.Services.Utility.CDate(beaginDate), HemoMobile.Services.Utility.CDate(endDate));
                if (_dtPatientLab == null || _dtPatientLab.Rows.Count == 0)
                {
                    if (admission_Number.Length > 0)
                    {
                        _dtPatientLab = _labService.GetPatientLabListByDate(admission_Number, HemoMobile.Services.Utility.CDate(beaginDate), HemoMobile.Services.Utility.CDate(endDate));
                    }
                }
            }
            else
            {
                _dtPatientLab = _labService.GetPatientLabList(patientId);
                if (_dtPatientLab == null || _dtPatientLab.Rows.Count == 0)
                {
                    if (admission_Number.Length > 0)
                    {
                        _dtPatientLab = _labService.GetPatientLabList(admission_Number);
                    }
                }
            }

            string result = string.Empty;
            var list = (from r in _dtPatientLab.AsEnumerable()
                        where string.Compare(testNo, r["TEST_NO"].ToString(), true) == 0
                        select new
                        {
                            REPORT_ITEM_NAME = r["REPORT_ITEM_NAME"],
                            RESULT = r["RESULT"],
                            UNITS = r["UNITS"],
                            REFER_CONTEXT = r["REFER_CONTEXT"]
                        }).ToList();

            var dtTemp = new DataTable();
            dtTemp.Columns.Add("REPORT_ITEM_NAME", System.Type.GetType("System.String"));
            dtTemp.Columns.Add("RESULT", System.Type.GetType("System.String"));
            dtTemp.Columns.Add("UNITS", System.Type.GetType("System.String"));
            dtTemp.Columns.Add("REFER_CONTEXT", System.Type.GetType("System.String"));
            for (int i = 0; i < list.ToArray().Length; i++)
            {
                var drTemp = dtTemp.NewRow();
                drTemp["REPORT_ITEM_NAME"] = list[i].REPORT_ITEM_NAME.ToString();
                drTemp["RESULT"] = list[i].RESULT.ToString();
                drTemp["UNITS"] = list[i].UNITS.ToString();
                drTemp["REFER_CONTEXT"] = list[i].REFER_CONTEXT.ToString();
                dtTemp.Rows.Add(drTemp);
            }
            result = HemoMobile.Services.Utility.DataTableToJsonBySuccess(dtTemp);
            return result;
        }

        /// <summary>
        /// 同步检验记录
        /// </summary>
        /// <param name="patientId"></param>
        /// <param name="visitId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/PatientCheck/SyncLabInfo")]
        public string SyncLabInfo(string patientId, string visitId)
        {
            string message = string.Empty;
            bool success = false;
            LogHelper.Logger.LogInfo("开始调用：同步检验记录。。。");
            LogHelper.Logger.LogInfo("patientId:" + patientId + "|" + "visitId:" + visitId);
            try
            {
                string visit = string.Empty;
                if (!string.IsNullOrEmpty(visitId))
                {
                    visit = visitId;
                }
                string error = InterfaceUtility.SynchronizeSigleValidation(patientId, HemoMobile.Services.Utility.CInt(visit));
                if (string.IsNullOrEmpty(error))
                {
                    success = true;
                    message = "同步成功";
                }
                else
                {
                    success = true;
                    message = string.Format("新接口（3.0）报错：{0}", error);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Logger.LogInfo("错误信息：" + ex.Message);
            }
            return HemoMobile.Services.Utility.StringToJsonBySuccess(message, success);
        }
    }
}
