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

namespace HemoMobile.Server.Controllers
{
    public class MedRecipeController : ApiController
    {
        private IHemodialysis _hemodialysisService = ServiceManager.Instance.HemodialysisService;
        private IPatientSchedule _patientScheduleService = ServiceManager.Instance.PatientSchedule;


        [HttpGet]
        [Route("Api/Recipe/GetRecipeByHemodialysisIDAndDate")]
        public string GetRecipeByHemodialysisIDAndDate(string hemoId, string date, string classes, string area)
        {
            string result = string.Empty;
            DataTable dtRecipt = _hemodialysisService.GetRecipeByHemodialysisIDAndDate(hemoId, Utility.CDate(date));
            string strRecipe = _patientScheduleService.GetPatientScheduleRecipeIDByStartTime(hemoId, Utility.CDate(date));
            dtRecipt = Utility.GetSubTable(dtRecipt, "RECIPE_ID = '" + strRecipe + "'");
            result = Utility.DataTableToJsonBySuccess(dtRecipt);
            return result;
        }

        [HttpGet]
        [Route("Api/Recipe/GetRecipeByRecipeId")]
        public string GetRecipeByRecipeId(string recipeId)
        {
            string result = string.Empty;
            DataTable dt = new DataTable();
            dt = _hemodialysisService.GetRecipeByRecipeID(recipeId) as DataTable;
            if (dt != null && dt.Rows.Count > 0)
            {
                result = Utility.DataTableToJsonBySuccess(dt);
            }
            return result;
        }
    }
}
