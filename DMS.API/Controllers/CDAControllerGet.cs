using DMS.API.Base;
using DMS.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace DMS.API.Controllers
{
    public class CDAController : BaseApiController
    {
        [HttpGet]
        [ActionName("GetCacLanVaoVien")]
        [AllowAnonymous]
        public object GetCacLanVaoVien([FromUri] string MaBenhNhan)
        {
            try
            {
                MedilinkHL7.SDK.CacLanVaoVien result = new MedilinkHL7.SDK.CacLanVaoVien();
                if (MaBenhNhan != null)
                {
                    CommonParam commonParam = new CommonParam();
                    ManagerContainer managerContainer = new ManagerContainer(typeof(CDAGetManager), "Get", new object[] { commonParam }, new object[] { MaBenhNhan });
                    result = managerContainer.Run<MedilinkHL7.SDK.CacLanVaoVien>();
                }
                return result;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ActionName("GetThongTinBenhNhan")]
        [AllowAnonymous]
        public object GetThongTinBenhNhan([FromUri] string IDDotVaoVien, [FromUri] string MaBenhNhan)
        {
            try
            {
                MedilinkHL7.SDK.ThongTinBenhNhan result = new MedilinkHL7.SDK.ThongTinBenhNhan();
                if (IDDotVaoVien != null || MaBenhNhan != null)
                {
                    List<string> param = new List<string>() { IDDotVaoVien, MaBenhNhan };
                    CommonParam commonParam = new CommonParam();
                    ManagerContainer managerContainer = new ManagerContainer(typeof(CDAGetManager), "Get", new object[] { commonParam }, new object[] { param });
                    result = managerContainer.Run<MedilinkHL7.SDK.ThongTinBenhNhan>();
                }
                return result;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
    }
}