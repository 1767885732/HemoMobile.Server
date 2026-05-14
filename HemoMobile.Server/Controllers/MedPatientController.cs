/*----------------------------------------------------------------
// Copyright (C) 2005 麦迪斯顿(北京)医疗科技发展有限公司
// 文件名：MedPatientController.cs
// 文件功能描述：患者信息控制类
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
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Drawing.Imaging;
using System.Drawing;
using HemoMobile.SeedWork.Log;
namespace HemoMobile.Server.Controllers
{
    public class MedPatientController : BaseWebApiController<MED_PATIENTS>
    {
        private IPatient _patientService = ServiceManager.Instance.PatientService;
        private MedPatientService _service = new MedPatientService(new HemoUnitOfWork());

        public override IBaseService<MED_PATIENTS> Service
        {
            get
            {
                return _service ?? (_service = new MedPatientService(new HemoUnitOfWork()));
            }
        }

        /// <summary>
        /// 根据姓名或者透析号得到患者基本信息
        /// </summary>
        /// <param name="Name">姓名</param>
        /// <param name="HemoID">透析号</param>
        /// <returns>返回患者基本信息</returns>
        [HttpGet]
        [Route("Api/MedPatient/GetPatientListByParams")]
        public string GetPatientListByParams(string Name, string HemoID)
        {
            string result = string.Empty;
            PatientModel.MED_PATIENTSDataTable _patientDataTable = _patientService.GetPatientListByParams(Name, HemoID);
            result = Utility.DataTableToJsonBySuccess(_patientDataTable as DataTable);
            return result;
        }

        /// <summary>
        /// 根据透析编号得到患者照片
        /// </summary>
        /// <param name="hemoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedPatient/GetPatientPicByHemoId")]
        public string GetPatientPicByHemoId(string hemoId)
        {
            string result = string.Empty;
            PatientModel.MED_PATIENTS_PICDataTable dtPic = _patientService.GetPatientPicByHemoId(hemoId);
            if (dtPic != null && dtPic.Rows.Count > 0)
            {
                byte[] pic = dtPic[0].PAT_PIC;
                result = Convert.ToBase64String(pic);
            }
            return result.Length > 0 ? Utility.StringToJsonBySuccess(result, true) : Utility.StringToJsonBySuccess(result, false);
        }
        /// <summary>
        /// 根据透析编码删除病人基本信息
        /// </summary>
        /// <param name="hemoId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/MedPatient/DeletePatientByHemoId")]
        public string DeletePatientByHemoId(string hemoId)
        {
            int result = 0;
            bool success = false;
            result = _patientService.DeletePatientByPatient_id(hemoId);
            success = true;
            return Utility.StringToJsonBySuccess(result.ToString(), success);
        }
        /// <summary>
        /// 保存患者的基本信息
        /// </summary>
        /// <param name="patients"></param>
        /// <returns></returns>

        [HttpPost]
        [Route("Api/MedPatient/SavePatients")]
        public string SavePatients(MED_PATIENTS patients)
        {
            string result = string.Empty;
            string message = string.Empty;
            bool success = false;
            PatientModel.MED_PATIENTSDataTable allPatients;
            PatientModel.MED_PATIENTSDataTable dtPatients;
            dtPatients = new PatientModel.MED_PATIENTSDataTable();
            allPatients = new PatientModel.MED_PATIENTSDataTable();
            DataRow rowPatients;

            allPatients = _patientService.GetPatientList();
            IsDataValidate(patients, out success, out message, allPatients);
            if (success)
            {
                rowPatients = dtPatients.NewRow();
                rowPatients["HEMODIALYSIS_ID"] = patients.HEMODIALYSIS_ID;
                rowPatients["PATIENT_ID"] = patients.PATIENT_ID;
                rowPatients["NAME"] = patients.NAME;
                rowPatients["SEX"] = patients.SEX;
                rowPatients["BIRTHDAY"] = patients.BIRTHDAY;
                rowPatients["AGE"] = patients.AGE;
                rowPatients["NATIVEPLACE"] = patients.NATIVEPLACE;
                rowPatients["JOB"] = patients.JOB;
                rowPatients["MARITAL"] = patients.MARITAL;
                rowPatients["CREDENTIALS_TYPE"] = patients.CREDENTIALS_TYPE;
                rowPatients["CREDENTIALS_NUMBER"] = patients.CREDENTIALS_NUMBER;
                rowPatients["EDUCATION"] = patients.EDUCATION;
                rowPatients["NATION"] = patients.NATION;
                rowPatients["WORK_TELEPHONE"] = patients.WORK_TELEPHONE;
                rowPatients["ADDRESS"] = patients.ADDRESS;
                rowPatients["MEDICAL_TYPE"] = patients.MEDICAL_TYPE;
                rowPatients["TELEPHONE"] = patients.TELEPHONE;
                rowPatients["TIME_TYPE"] = patients.TIME_TYPE;
                rowPatients["SPECIFIC_TIME"] = patients.SPECIFIC_TIME;
                rowPatients["ADMISSION_NUMBER"] = patients.ADMISSION_NUMBER;
                rowPatients["IS_NEW"] = patients.IS_NEW;
                rowPatients["WHAT_HOSPITAL_IN"] = patients.WHAT_HOSPITAL_IN;
                rowPatients["WHAT_DEPARTMENT_IN"] = patients.WHAT_DEPARTMENT_IN;
                rowPatients["FIRST_VISIT"] = patients.FIRST_VISIT;
                rowPatients["DIAGNOSE"] = patients.DIAGNOSE;
                rowPatients["LEAVE_HOSPITAL_TIME"] = patients.LEAVE_HOSPITAL_TIME;
                rowPatients["INFECTIOUS_CHECK_RESULT"] = patients.INFECTIOUS_CHECK_RESULT;
                rowPatients["INPUT_CODE"] = patients.INPUT_CODE;
                rowPatients["VISIT_ID"] = patients.VISIT_ID;
                rowPatients["WARD_CODE"] = patients.WARD_CODE;
                rowPatients["BED_NO"] = patients.BED_NO;
                rowPatients["CREATE_DATE"] = patients.CREATE_DATE;
                rowPatients["IS_DELETE"] = patients.IS_DELETE;
                if (dtPatients.Rows.Count == 0)
                {
                    dtPatients.Rows.Add(rowPatients);
                }
                //制卡信息先保留

                if (_patientService.SavePatientAndCardInfo(dtPatients, null) > 0)
                {
                    message = "保存成功";
                    success = true;
                }
            }
            else
            {
                message = "保存失败";
                success = false;
            }
            return Utility.StringToJsonBySuccess(message, success);
        }

        private void IsDataValidate(MED_PATIENTS patients, out bool result, out string message, PatientModel.MED_PATIENTSDataTable allPatients)
        {
            result = true;
            message = string.Empty;
            int iDate = 0;
            if (patients.BIRTHDAY != null)
            {
                iDate = Utility.CDate(patients.BIRTHDAY.ToString()).CompareTo(System.DateTime.Now);
                if (iDate > 0)
                {
                    message = "请输入正确的出生日期";
                    result = false;
                    return;
                }
            }

            if (Utility.CInt(patients.AGE.ToString()) <= 0)
            {
                message = "请输入正确的出生日期";
                result = false;
                return;
            }
            //验证患者Patient_ID必填
            if (patients.PATIENT_ID.Length == 0 &&patients.ADMISSION_NUMBER.Length == 0)
            {
                message = "请输入患者门诊号或住院号。";
                result = false;
                return;
            }


            if (patients.BIRTHDAY != null && patients.SPECIFIC_TIME != null)
            {

                iDate = Utility.CDate(patients.BIRTHDAY.ToString()).CompareTo(Utility.CDate(patients.SPECIFIC_TIME.ToString()));
                if (iDate > 0)
                {
                    message = "请输入正确的入院时间。";
                    result = false;
                    return;
                }
            }
            if (patients.NAME.Length == 0)
            {
                message = "请输入病人姓名。";
                result = false;
                return;
            }

            if (patients.SEX.Length == 0)
            {
                message = "请输入病人性别。";
                result = false;
                return;
            }

            if (patients.AGE != null)
            {
                if (!Utility.IsInt(patients.AGE.ToString()))
                {
                    message = "请输入正确的年龄。";
                    result = false;
                    return;
                }              
            }

            if (patients.CREDENTIALS_TYPE == "居民身份证")
            {
                if (!Utility.IsIDCard(patients.CREDENTIALS_NUMBER))
               {
                   message = "请输入正确的身份证号码。";
                   result = false;
                   return;
               }           
            }

            if (string.IsNullOrEmpty(patients.CREDENTIALS_TYPE))
            {
                message = "必须先把证件类型。";
                result = false;
                return;
            }

            if (string.IsNullOrEmpty(patients.CREDENTIALS_NUMBER))
            {
                message = "必须录入证件号码。";
                result = false;
                return;
            }

            var havingPatient = allPatients.Count(i => (i.NAME.Trim() == patients.NAME) && i.HEMODIALYSIS_ID.Trim() != patients.HEMODIALYSIS_ID);
            if (havingPatient > 0)
            {
                message = string.Format("{0}患者已存在是否继续添加？", patients.NAME);
                result = false;
                return;
            }

            var havingPatienta = allPatients.Count(i => i.CREDENTIALS_NUMBER.Trim() == patients.CREDENTIALS_NUMBER && i.HEMODIALYSIS_ID.Trim() != patients.HEMODIALYSIS_ID);
            if (havingPatienta > 0)
            {
                message = string.Format("身份证号为{0}\r\n的患者已存在请确认患者，避免重复添加。", patients.CREDENTIALS_NUMBER);
                result = false;
                return;
            }

            if (string.IsNullOrEmpty(patients.INFECTIOUS_CHECK_RESULT))
            {
                message = "请选择传染病及化验结果。";
                result = false;
                return;
            }

        }

        /// <summary>
        /// 上传患者照片
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Api/MedPatient/UploadPatientPhoto")]
        public async Task<string> UploadPatientPhoto()
        {
            int result = 0;
            string message = string.Empty;
            bool success = false;

            try
            {
                LogHelper.Logger.LogInfo("开始调用UploadPatientPhoto...");
                string filePath = "~\\UploadFiles\\Photo";
                string dir = HttpContext.Current.Server.MapPath(filePath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                if (!Request.Content.IsMimeMultipartContent("form-data"))
                {
                    throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
                }

                string fileFullName = string.Empty;
                var provider = new CustomMultipartFormDataStreamProvider(dir);
                await Request.Content.ReadAsMultipartAsync(provider);
                string hemoId = provider.FormData.Get("hemoId");
                MultipartFileData file = provider.FileData.FirstOrDefault();
                if (file != null) { fileFullName = dir + file.LocalFileName.Substring(file.LocalFileName.LastIndexOf("\\")); }

                var imageCodecInfoList = ImageCodecInfo.GetImageEncoders();
                string mimeType = "image/jpeg";
                ImageCodecInfo myImageCodec = null;
                foreach (var imgCodec in imageCodecInfoList)
                {
                    if (imgCodec.MimeType == mimeType)
                    {
                        myImageCodec = imgCodec;
                        break;
                    }
                }

                if (myImageCodec == null)
                    return null;

                EncoderParameters encoderParams = new EncoderParameters(1);
                System.Drawing.Imaging.Encoder myCompressQuanlityEncoder = System.Drawing.Imaging.Encoder.Quality;
                EncoderParameter myCompressQualityParam = new EncoderParameter(myCompressQuanlityEncoder, 80L);
                encoderParams.Param[0] = myCompressQualityParam;
                byte[] tempImage;

                using (Bitmap bmpPic = new Bitmap(fileFullName))
                {
                    using (MemoryStream msPicture = new MemoryStream())
                    {
                        bmpPic.Save(msPicture, myImageCodec, encoderParams);
                        tempImage = msPicture.ToArray();
                    }
                }

                PatientModel.MED_PATIENTS_PICDataTable dtPic = _patientService.GetPatientPicByHemoId(hemoId);
                if (dtPic != null && dtPic.Rows.Count > 0)
                {
                    dtPic[0].PAT_PIC = tempImage;
                }
                else
                {
                    var row = dtPic.NewMED_PATIENTS_PICRow();
                    row.HEMODIALYSIS_ID = hemoId;
                    row.PAT_PIC = tempImage;
                    dtPic.AddMED_PATIENTS_PICRow(row);
                }
                result = _patientService.SavePatientPic(dtPic);
                success = true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                LogHelper.Logger.LogError("上传患者照片失败", ex);
            }

            return Utility.StringToJsonBySuccess(message, success);
        }
    }

    public class CustomMultipartFormDataStreamProvider : MultipartFormDataStreamProvider
    {
        public CustomMultipartFormDataStreamProvider(string path)
            : base(path)
        {

        }

        public override string GetLocalFileName(System.Net.Http.Headers.HttpContentHeaders headers)
        {
            string fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
            return fileName + "_" + headers.ContentDisposition.FileName.Replace("\"", string.Empty);
        }
    }
}
