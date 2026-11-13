using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.GetManager.Base
{
    class LocalData
    {
        private static Dictionary<string, MedilinkHL7.SDK.ThongTinHanhChanh> DiaChiBacSi { get; set; }

        public static MedilinkHL7.SDK.ThongTinHanhChanh GetDiaChiBacSi(V_HIS_TREATMENT treatment)
        {
            MedilinkHL7.SDK.ThongTinHanhChanh result = null;
            try
            {
                if (treatment != null)
                {
                    result = CheckDiaChiBacSi(treatment.DOCTOR_LOGINNAME, treatment.DOCTOR_USERNAME);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        public static MedilinkHL7.SDK.ThongTinHanhChanh GetDiaChiBacSiYeuCau(V_HIS_SERE_SERV_2 sereServ)
        {
            MedilinkHL7.SDK.ThongTinHanhChanh result = null;
            try
            {
                if (sereServ != null)
                {
                    result = CheckDiaChiBacSi(sereServ.REQUEST_LOGINNAME, sereServ.REQUEST_USERNAME);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        public static MedilinkHL7.SDK.ThongTinHanhChanh GetDiaChiBacSiThucHien(V_HIS_SERE_SERV_2 sereServ)
        {
            MedilinkHL7.SDK.ThongTinHanhChanh result = null;
            try
            {
                if (sereServ != null)
                {
                    result = CheckDiaChiBacSi(sereServ.EXECUTE_LOGINNAME, sereServ.EXECUTE_USERNAME);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        public static MedilinkHL7.SDK.ThongTinHanhChanh CheckDiaChiBacSi(string loginname, string username)
        {
            MedilinkHL7.SDK.ThongTinHanhChanh result = null;
            try
            {
                if (!String.IsNullOrWhiteSpace(loginname))
                {
                    if (DiaChiBacSi == null) DiaChiBacSi = new Dictionary<string, MedilinkHL7.SDK.ThongTinHanhChanh>();

                    if (!String.IsNullOrWhiteSpace(loginname))
                    {
                        if (!DiaChiBacSi.ContainsKey(loginname))
                        {
                            DiaChiBacSi[loginname] = new MedilinkHL7.SDK.ThongTinHanhChanh() { HoTen = username, Ma = loginname };
                        }

                        result = DiaChiBacSi[loginname];
                    }
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static MedilinkHL7.SDK.ChuyenKhoa GetChuyenKhoaKhamByDepartmentId(long departmentId)
        {
            MedilinkHL7.SDK.ChuyenKhoa result = MedilinkHL7.SDK.ChuyenKhoa.TongQuat;
            try
            {
                if (departmentId > 0)
                {
                    var department = HIS.HisDepartment.GetById(departmentId);
                    if (department != null)
                    {
                        if (department.DEPARTMENT_NAME.ToLower().Contains("bỏng".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.Bong;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("da liễu".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.DaLieu;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("Y học cổ truyền".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.DongY;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("lao".ToLower()) || department.DEPARTMENT_NAME.ToLower().Contains("phổi".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.Lao;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("mắt".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.Mat;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("nội tổng".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.Noi;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("nội cơ xương khớp".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.NoiCoXuongKhop;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("nội tiết".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.NoiTiet;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("nội tiêu hóa".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.NoiTieuHoa;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("nội tim mạch".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.NoiTimMach;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("nội thận tiết niệu".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.NoiThanTietNieu;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("ngoại".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.Ngoai;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("Răng".ToLower()) && department.DEPARTMENT_NAME.ToLower().Contains("Hàm".ToLower()) && department.DEPARTMENT_NAME.ToLower().Contains("Mặt".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.RangHamMat;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("sản".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.SanPhuKhoa;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("Tai".ToLower()) && department.DEPARTMENT_NAME.ToLower().Contains("Mũi".ToLower()) && department.DEPARTMENT_NAME.ToLower().Contains("Họng".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.TaiMuiHong;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("tâm thần".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.TamThan;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("thần kinh".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.ThanKinh;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("Truyền nhiễm".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.TruyenNhiem;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("Vật lý trị liệu".ToLower()) || department.DEPARTMENT_NAME.ToLower().Contains("phục hồi".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.VatLyTriLieu;
                        }
                        else if (department.DEPARTMENT_NAME.ToLower().Contains("hạt nhân".ToLower()))
                        {
                            result = MedilinkHL7.SDK.ChuyenKhoa.YhocHatNhan;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result = MedilinkHL7.SDK.ChuyenKhoa.TongQuat;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
            throw new NotImplementedException();
        }
    }
}
