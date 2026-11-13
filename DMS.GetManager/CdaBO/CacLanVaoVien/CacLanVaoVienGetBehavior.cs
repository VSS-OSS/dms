using DMS.ApiConsumerManager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using MedilinkHL7.SDK;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.GetManager.CdaBO.CacLanVaoVien
{
    class CacLanVaoVienGetBehavior : BusinessBase, IGet
    {
        private string filter;

        internal CacLanVaoVienGetBehavior(string code)
            : base()
        {
            this.filter = code;
        }

        internal CacLanVaoVienGetBehavior(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            MedilinkHL7.SDK.CacLanVaoVien result = null;
            try
            {
                // MedilinkHL7.SDK.CacLanVaoVien
                if (!String.IsNullOrWhiteSpace(filter))
                {
                    CommonParam paramPatient = new CommonParam();
                    var curPatient = HIS.HisPatient.GetPatientByCode(filter);
                    if (curPatient != null)
                    {
                        result = new MedilinkHL7.SDK.CacLanVaoVien();
                        ThongTinHanhChanh patient = new ThongTinHanhChanh();

                        patient.HoTen = curPatient.VIR_PATIENT_NAME;
                        patient.Ma = curPatient.PATIENT_CODE;
                        patient.NamSinh = Inventec.Common.TypeConvert.Parse.ToInt32(curPatient.DOB.ToString().Substring(0, 4));
                        patient.NgaySinh = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(curPatient.DOB).Value;

                        if (curPatient.GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE) patient.GioiTinh = 0;
                        else if (curPatient.GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE) patient.GioiTinh = 1;

                        ThongTinDiaChi diaChi = new ThongTinDiaChi();
                        diaChi.DiaChiDuongPho = curPatient.COMMUNE_NAME + " " + curPatient.ADDRESS;
                        diaChi.QuanHuyen = curPatient.DISTRICT_NAME;
                        diaChi.TinhThanh = curPatient.PROVINCE_NAME;
                        diaChi.QuocGia = curPatient.NATIONAL_NAME;

                        List<V_HIS_TREATMENT> listTreatment = HIS.HisTreatment.GetTreatmentByPatientId(curPatient.ID);

                        if (listTreatment != null && listTreatment.Count > 0)
                        {
                            result.DSCacLanVaoVien = new List<ThongTinDieuTri>();
                            foreach (var item in listTreatment)
                            {
                                result.DSCacLanVaoVien.Add(ProcessThongTinDieuTri(item));
                            }
                        }

                        patient.DiaChi = new List<ThongTinDiaChi>() { diaChi };

                        result.ThongTinBenhNhan = patient;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        private ThongTinDieuTri ProcessThongTinDieuTri(V_HIS_TREATMENT treatment)
        {
            ThongTinDieuTri result = new ThongTinDieuTri();
            try
            {
                if (treatment != null)
                {
                    result.IDDotVaoVaoVien = treatment.TREATMENT_CODE;
                    result.KetQuaDieuTri = treatment.TREATMENT_RESULT_NAME;
                    result.MaBenh = treatment.ICD_CODE;
                    result.TenBenh = treatment.ICD_NAME;
                    var inTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(treatment.IN_TIME);
                    result.NgayVaoVien = inTime != null ? inTime.Value : DateTime.MinValue;
                    if (treatment.OUT_TIME.HasValue)
                    {
                        result.NgayRaVien = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(treatment.OUT_TIME.Value).Value;
                    }

                    result.SoVaoVien = treatment.IN_CODE;
                    result.LyDoVaoVien = treatment.HOSPITALIZATION_REASON;
                    result.BacSiDieuTri = new List<ThongTinHanhChanh>() { Base.LocalData.GetDiaChiBacSi(treatment) };
                    result.TomTatLamSang = treatment.CLINICAL_NOTE;

                    if (treatment.END_ROOM_ID.HasValue)
                    {
                        result.MaKhoaPhong = treatment.END_ROOM_CODE;
                        result.TenKhoaPhong = treatment.END_ROOM_NAME;
                    }

                    ProcessKetQuaKham(treatment, ref result);
                }
            }
            catch (Exception ex)
            {
                result = new ThongTinDieuTri();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private void ProcessKetQuaKham(V_HIS_TREATMENT treatment, ref ThongTinDieuTri result)
        {
            try
            {
                if (treatment != null)
                {
                    CommonParam param = new CommonParam();
                    MOS.Filter.HisServiceReqViewFilter filter = new MOS.Filter.HisServiceReqViewFilter();
                    filter.TREATMENT_ID = treatment.ID;
                    filter.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;
                    var listServiceReq = HIS.HisServiceReq.GetServiceReqByFilter(filter);
                    if (listServiceReq != null && listServiceReq.Count > 0)
                    {
                        result.KhamCoXuongKhop = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_MUSCLE_BONE).Distinct().ToList());
                        result.KhamHoHap = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_RESPIRATORY).Distinct().ToList());
                        result.KhamMat = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_EYE).Distinct().ToList());
                        result.KhamNoiTiet = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_OEND).Distinct().ToList());//
                        result.KhamRangHamMat = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_STOMATOLOGY).Distinct().ToList());
                        result.KhamSanPhuKhoa = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_OBSTETRIC).Distinct().ToList());
                        result.KhamTaiMuiHong = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_ENT).Distinct().ToList());
                        result.KhamTamThan = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_MENTAL).Distinct().ToList());
                        result.KhamTieuHoa = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_DIGESTION).Distinct().ToList());
                        result.KhamToanThan = string.Join(",", listServiceReq.Select(s => s.FULL_EXAM).Distinct().ToList());
                        result.KhamTuanHoan = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_CIRCULATION).Distinct().ToList());
                        result.KhamThanKinh = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_NEUROLOGICAL).Distinct().ToList());
                        result.KhamThanTietNieu = string.Join(",", listServiceReq.Select(s => s.PART_EXAM_KIDNEY_UROLOGY).Distinct().ToList());
                        result.QuaTrinhBenhLy = string.Join(",", listServiceReq.Select(s => s.PATHOLOGICAL_PROCESS).Distinct().ToList());
                        result.TomTatCanLamSang = listServiceReq.Select(s => s.SUBCLINICAL).Distinct().ToList();

                        if (String.IsNullOrWhiteSpace(result.MaKhoaPhong))
                        {
                            var reqMain = listServiceReq.OrderBy(o => o.CREATE_TIME).FirstOrDefault();
                            result.MaKhoaPhong = reqMain.REQUEST_ROOM_CODE;
                            result.TenKhoaPhong = reqMain.REQUEST_ROOM_NAME;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
