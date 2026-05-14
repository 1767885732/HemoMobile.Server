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
using HemoMobile.SeedWork.Log;
using Hemo.IService.Dict;
using HemoMobile.Server.Models;
using System.Web.Script.Serialization;

namespace HemoMobile.Server.Controllers
{
    public class MedUserController : BaseWebApiController<MED_USER>
    {
        private MedUserService _service = new MedUserService(new HemoUnitOfWork());
        private IPatientSchedule _patientScheduleService = ServiceManager.Instance.PatientSchedule;
        private IHemodialysis _hemodialysisService = ServiceManager.Instance.HemodialysisService;
        private IUser _userService = ServiceManager.Instance.UserService;
        private IStaffDict _staffDictService = ServiceManager.Instance.StaffDictService;

        public override IBaseService<MED_USER> Service
        {
            get
            {
                return _service ?? (_service = new MedUserService(new HemoUnitOfWork()));
            }
        }

        [HttpGet]
        public string Login(string userName, string password)
        {
            string result = string.Empty;
            LogHelper.Logger.LogInfo("Login输入参数userName:" + userName.Trim().ToUpper() + "|" + "password:" + password.ToUpper());
            PermissionModel.MED_USERSDataTable loginUser = _userService.VerifyUserLogin(userName.Trim().ToUpper(),
                  password.ToUpper());
            result = Utility.DataTableToJsonBySuccess(loginUser as DataTable);
            LogHelper.Logger.LogInfo("Login返回结果:" + result);
            return result;
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("api/meduser/LoginNew")]
        public string LoginNew(string userName, string password)
        {
            string result = string.Empty;
            LogHelper.Logger.LogInfo("Login输入参数userName:" + userName.Trim().ToUpper() + "|" + "password:" + password.ToUpper());
            PermissionModel.MED_USERSDataTable loginUser = _userService.VerifyUserLogin(userName.Trim().ToUpper(),
                  Utility.Encrypto(password.ToUpper()));
            result = Utility.DataTableToJsonBySuccess(loginUser as DataTable);
            LogHelper.Logger.LogInfo("Login返回结果:" + result);
            return result;
        }




        ///// <summary>
        ///// login
        ///// </summary>
        ///// <param name="userName"></param>
        ///// <param name="password"></param>
        ///// <returns></returns>
        //[HttpGet]
        //public MedUser Login(string userName, string password)
        //{
        //    return _service.Login(userName, password);
        //}

        [HttpGet]
        [Route("api/meduser/test")]
        public string Test(string str)
        {
            return str;
        }

        /// <summary>
        /// 测试引用Winform项目中的逻辑，看返回值得内容
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("api/schedule/test")]
        public string GetPatientScheduleList()
        {
            DataTable _cureTable = _hemodialysisService.GetCureList("2014/6/6 0:00:00", "", "", "10000285");
            return Utility.DataTableToJson(_cureTable);
        }

        /// <summary>
        /// 测试返回json数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("api/datatable/test")]
        public string GetTestDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("a");
            dt.Columns.Add("b");
            DataRow dr = dt.NewRow();
            dr[0] = "1";
            dr[1] = "测试";
            dt.Rows.Add(dr);
            return Utility.DataTableToJson(dt);
        }

        /// <summary>
        /// 获取护士列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedUser/GetStaffDictList")]
        public string GetStaffDictList()
        {
            DataTable dtStaff = _staffDictService.GetStaffDictList();
            DataTable dtNurse = Utility.GetSubTable(dtStaff, "ZYNAME='护士'", "name");
            return Utility.DataTableToJsonBySuccess(dtNurse);
        }

        /// <summary>
        /// 获取医生列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Api/MedUser/GetDoctorList")]
        public string GetDoctorList()
        {
            DataTable dtStaff = _staffDictService.GetStaffDictList();
            DataTable dtNurse = Utility.GetSubTable(dtStaff, "ZYNAME='医生'", "name");
            return Utility.DataTableToJsonBySuccess(dtNurse);
        }

        [HttpGet]
        [Route("Api/MedUser/GetNewVersion")]
        public string GetNewVersion()
        {
            LogHelper.Logger.LogInfo("开始调用GetNewVersion...");
            NewVersion newVersion = new NewVersion()
            {
                apkUrl = ConfigurationManager.AppSettings["ApkUrl"],
                content = ConfigurationManager.AppSettings["Content"],
                title = ConfigurationManager.AppSettings["Title"],
                type = int.Parse(ConfigurationManager.AppSettings["Type"]),
                versionCode = ConfigurationManager.AppSettings["InnerVersion"]
            };

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string result = serializer.Serialize(newVersion);
            LogHelper.Logger.LogInfo("GetNewVersion返回结果：" + result);
            return result;
        }
    }
}