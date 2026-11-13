using Inventec.Backend.MANAGER;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.GetManager.CdaBO.ThongTinBenhNhan
{
    class ThongTinBenhNhanGetBehavior : BusinessBase, IGet
    {
        private List<string> filter;
        private List<V_HIS_SERVICE_REQ> ListServiceReq;
        private List<V_HIS_SERE_SERV_2> ListSereServ;

        internal ThongTinBenhNhanGetBehavior(List<string> code)
            : base()
        {
            this.filter = code;
        }

        internal ThongTinBenhNhanGetBehavior(CommonParam param, List<string> code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            MedilinkHL7.SDK.ThongTinBenhNhan result = null;
            try
            {
                // MedilinkHL7.SDK.CacLanVaoVien
                if (filter != null && filter.Count == 2)
                {
                    string IDDotVaoVien = filter[0];
                    string MaBenhNhan = filter[1];

                    result = new MedilinkHL7.SDK.ThongTinBenhNhan();

                    if (!String.IsNullOrWhiteSpace(IDDotVaoVien))
                    {
                        result = ProcessGetThongTinBenhNhan(IDDotVaoVien);
                    }
                    else if (!String.IsNullOrWhiteSpace(MaBenhNhan))
                    {
                        var curPatient = HIS.HisPatient.GetPatientByCode(MaBenhNhan);
                        if (curPatient != null)
                        {
                            List<V_HIS_TREATMENT> listTreatment = HIS.HisTreatment.GetTreatmentByPatientId(curPatient.ID);
                            if (listTreatment != null && listTreatment.Count > 0)
                            {
                                listTreatment = listTreatment.OrderByDescending(o => o.IN_TIME).ToList();
                                foreach (var item in listTreatment)
                                {
                                    var ttbn = ProcessGetThongTinBenhNhan(item.TREATMENT_CODE);
                                    if (ttbn != null)
                                    {
                                        if (result.thongTinBenhVien == null)
                                        {
                                            result.thongTinBenhVien = ttbn.thongTinBenhVien;
                                        }

                                        if (result.dauSinhTon == null) result.dauSinhTon = ttbn.dauSinhTon;

                                        if (result.thongTinDieuTri == null) result.thongTinDieuTri = ttbn.thongTinDieuTri;

                                        if (result.thongTinHanhChanh == null) result.thongTinHanhChanh = ttbn.thongTinHanhChanh;

                                        if (ttbn.keHoachDieuTri != null && ttbn.keHoachDieuTri.Count > 0)
                                        {
                                            if (result.keHoachDieuTri == null) result.keHoachDieuTri = new List<MedilinkHL7.SDK.KeHoachDieuTri>();
                                            result.keHoachDieuTri.AddRange(ttbn.keHoachDieuTri);
                                        }

                                        if (ttbn.ketQuaDieuTriDanhGia != null && ttbn.ketQuaDieuTriDanhGia.Count > 0)
                                        {
                                            if (result.ketQuaDieuTriDanhGia == null) result.ketQuaDieuTriDanhGia = new List<MedilinkHL7.SDK.KetQuaDieuTriDanhGia>();
                                            result.ketQuaDieuTriDanhGia.AddRange(ttbn.ketQuaDieuTriDanhGia);
                                        }

                                        if (ttbn.lichSuKhamChuaBenh != null && ttbn.lichSuKhamChuaBenh.Count > 0)
                                        {
                                            if (result.lichSuKhamChuaBenh == null) result.lichSuKhamChuaBenh = new List<MedilinkHL7.SDK.LichSuKhamChuaBenh>();
                                            result.lichSuKhamChuaBenh.AddRange(ttbn.lichSuKhamChuaBenh);
                                        }

                                        if (ttbn.lichSuNgoaiXaHoi != null && ttbn.lichSuNgoaiXaHoi.Count > 0)
                                        {
                                            if (result.lichSuNgoaiXaHoi == null) result.lichSuNgoaiXaHoi = new List<MedilinkHL7.SDK.LichSuNgoaiXaHoi>();
                                            result.lichSuNgoaiXaHoi.AddRange(ttbn.lichSuNgoaiXaHoi);
                                        }

                                        if (ttbn.tienSuBenh != null && ttbn.tienSuBenh.Count > 0)
                                        {
                                            if (result.tienSuBenh == null) result.tienSuBenh = new List<string>();
                                            result.tienSuBenh.AddRange(ttbn.tienSuBenh);
                                        }

                                        if (ttbn.tienSuGiaDinh != null && ttbn.tienSuGiaDinh.Count > 0)
                                        {
                                            if (result.tienSuGiaDinh == null) result.tienSuGiaDinh = new List<MedilinkHL7.SDK.TienSuGiaDinh>();
                                            result.tienSuGiaDinh.AddRange(ttbn.tienSuGiaDinh);
                                        }

                                        if (ttbn.thongTinCanLamSang != null && ttbn.thongTinCanLamSang.Count > 0)
                                        {
                                            if (result.thongTinCanLamSang == null) result.thongTinCanLamSang = new List<MedilinkHL7.SDK.ThongTinCanLamSang>();
                                            result.thongTinCanLamSang.AddRange(ttbn.thongTinCanLamSang);
                                        }

                                        if (ttbn.thongTinDiUng != null && ttbn.thongTinDiUng.Count > 0)
                                        {
                                            if (result.thongTinDiUng == null) result.thongTinDiUng = new List<MedilinkHL7.SDK.ThongTinDiUng>();
                                            result.thongTinDiUng.AddRange(ttbn.thongTinDiUng);
                                        }

                                        if (ttbn.thongTinNguoiThan != null && ttbn.thongTinNguoiThan.Count > 0)
                                        {
                                            if (result.thongTinNguoiThan == null) result.thongTinNguoiThan = new List<MedilinkHL7.SDK.ThongTinHanhChanh>();
                                            result.thongTinNguoiThan.AddRange(ttbn.thongTinNguoiThan);
                                        }

                                        if (ttbn.thongTinPTTT != null && ttbn.thongTinPTTT.Count > 0)
                                        {
                                            if (result.thongTinPTTT == null) result.thongTinPTTT = new List<MedilinkHL7.SDK.ThongTinPTTT>();
                                            result.thongTinPTTT.AddRange(ttbn.thongTinPTTT);
                                        }

                                        if (ttbn.thuocSuDung != null && ttbn.thuocSuDung.Count > 0)
                                        {
                                            if (result.thuocSuDung == null) result.thuocSuDung = new List<MedilinkHL7.SDK.ThuocSuDung>();
                                            result.thuocSuDung.AddRange(ttbn.thuocSuDung);
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (result != null)
                    {
                        if (result.keHoachDieuTri != null && result.keHoachDieuTri.Count > 0) result.keHoachDieuTri = result.keHoachDieuTri.Distinct().ToList();
                        if (result.ketQuaDieuTriDanhGia != null && result.ketQuaDieuTriDanhGia.Count > 0) result.ketQuaDieuTriDanhGia = result.ketQuaDieuTriDanhGia.Distinct().ToList();
                        if (result.lichSuKhamChuaBenh != null && result.lichSuKhamChuaBenh.Count > 0) result.lichSuKhamChuaBenh = result.lichSuKhamChuaBenh.Distinct().ToList();
                        if (result.lichSuNgoaiXaHoi != null && result.lichSuNgoaiXaHoi.Count > 0) result.lichSuNgoaiXaHoi = result.lichSuNgoaiXaHoi.Distinct().ToList();
                        if (result.tienSuBenh != null && result.tienSuBenh.Count > 0) result.tienSuBenh = result.tienSuBenh.Distinct().ToList();
                        if (result.tienSuGiaDinh != null && result.tienSuGiaDinh.Count > 0) result.tienSuGiaDinh = result.tienSuGiaDinh.Distinct().ToList();
                        if (result.thongTinCanLamSang != null && result.thongTinCanLamSang.Count > 0) result.thongTinCanLamSang = result.thongTinCanLamSang.Distinct().ToList();
                        if (result.thongTinDiUng != null && result.thongTinDiUng.Count > 0) result.thongTinDiUng = result.thongTinDiUng.Distinct().ToList();
                        if (result.thongTinNguoiThan != null && result.thongTinNguoiThan.Count > 0) result.thongTinNguoiThan = result.thongTinNguoiThan.Distinct().ToList();
                        if (result.thongTinPTTT != null && result.thongTinPTTT.Count > 0) result.thongTinPTTT = result.thongTinPTTT.Distinct().ToList();
                        if (result.thuocSuDung != null && result.thuocSuDung.Count > 0) result.thuocSuDung = result.thuocSuDung.Distinct().ToList();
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

        private MedilinkHL7.SDK.ThongTinBenhNhan ProcessGetThongTinBenhNhan(string IDDotVaoVien)
        {
            MedilinkHL7.SDK.ThongTinBenhNhan result = null;
            try
            {
                V_HIS_TREATMENT treatment = HIS.HisTreatment.GetTreatmentByCode(IDDotVaoVien);
                if (treatment != null)
                {
                    ListServiceReq = HIS.HisServiceReq.GetServiceReqByTreatmentId(treatment.ID);
                    ListSereServ = HIS.HisSereServ.GetSereServ2ByTreatmentId(treatment.ID);
                    result = new MedilinkHL7.SDK.ThongTinBenhNhan();
                    result.thongTinBenhVien = ProcessThongTinBenhVien(treatment);
                    result.dauSinhTon = ProcessDauSinhTon(treatment);
                    result.keHoachDieuTri = ProcessKeHoachDieuTri(treatment);
                    result.ketQuaDieuTriDanhGia = ProcessKetQuaDieuTriDanhGia(treatment);
                    result.lichSuKhamChuaBenh = ProcessLichSuKhamChuaBenh(treatment);
                    result.lichSuNgoaiXaHoi = ProcessLichSuNgoaiXaHoi(treatment);
                    //result.nguoiChungThucHopPhap = ProcessNguoiChungThucHopPhap(treatment);
                    result.tienSuBenh = ProcessTienSuBenh(treatment);
                    result.tienSuGiaDinh = ProcessTienSuGiaDinh(treatment);
                    //result.tienSuYKhoa = ProcessTienSuYKhoa(treatment);
                    result.thongTinCanLamSang = ProcessThongTinCanLamSang(treatment);
                    result.thongTinDieuTri = ProcessThongTinDieuTri(treatment);
                    result.thongTinDiUng = ProcessThongTinDiUng(treatment);
                    result.thongTinHanhChanh = ProcessThongTinHanhChanh(treatment);
                    result.thongTinNguoiThan = ProcessThongTinNguoiThan(treatment);
                    result.thongTinPTTT = ProcessThongTinPTTT(treatment);
                    result.thuocSuDung = ProcessThuocSuDung(treatment);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        //chưa có (hút chích ma túy, cờ bạc, đá gà, ...)
        private List<MedilinkHL7.SDK.LichSuNgoaiXaHoi> ProcessLichSuNgoaiXaHoi(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.LichSuNgoaiXaHoi> result = null;
            try
            {
                if (treatment != null)
                {

                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private List<MedilinkHL7.SDK.KeHoachDieuTri> ProcessKeHoachDieuTri(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.KeHoachDieuTri> result = null;
            try
            {
                if (treatment != null)
                {

                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private List<MedilinkHL7.SDK.KetQuaDieuTriDanhGia> ProcessKetQuaDieuTriDanhGia(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.KetQuaDieuTriDanhGia> result = null;
            try
            {
                if (treatment != null)
                {

                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        // lấy tóm tắt các thông tin hồ sơ của bn tạo trước hồ sơ này
        private List<MedilinkHL7.SDK.LichSuKhamChuaBenh> ProcessLichSuKhamChuaBenh(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.LichSuKhamChuaBenh> result = null;
            try
            {
                if (treatment != null)
                {
                    var listTreatment = HIS.HisTreatment.GetTreatmentByPatientId(treatment.PATIENT_ID);
                    if (listTreatment != null && listTreatment.Count > 0)
                    {
                        var previousTreatment = listTreatment.Where(o => o.IN_TIME < treatment.IN_TIME).ToList();
                        if (previousTreatment != null && previousTreatment.Count > 0)
                        {
                            result = new List<MedilinkHL7.SDK.LichSuKhamChuaBenh>();
                            foreach (var treat in previousTreatment)
                            {
                                MedilinkHL7.SDK.LichSuKhamChuaBenh lskcb = new MedilinkHL7.SDK.LichSuKhamChuaBenh();
                                lskcb.BacSiDieuTri = new List<MedilinkHL7.SDK.ThongTinHanhChanh>() { Base.LocalData.GetDiaChiBacSi(treat) };
                                lskcb.MaBenh = treat.ICD_CODE;
                                lskcb.TenBenh = treat.ICD_NAME;
                                lskcb.TinhTrang = treat.TREATMENT_RESULT_NAME;
                                lskcb.MaDieuTri = treat.TREATMENT_CODE;
                                lskcb.NoiDung = treat.ADVISE;
                                lskcb.PhuongPhapDieuTri = treat.TREATMENT_METHOD;
                                lskcb.ChuyenKhoaKham = Base.LocalData.GetChuyenKhoaKhamByDepartmentId(treat.END_DEPARTMENT_ID ?? 0);
                            }
                        }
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

        private MedilinkHL7.SDK.DauSinhTon ProcessDauSinhTon(V_HIS_TREATMENT treatment)
        {
            MedilinkHL7.SDK.DauSinhTon result = null;
            try
            {
                if (treatment != null)
                {
                    var listDhst = HIS.HisDhst.GetByTreatmentId(treatment.ID);
                    if (listDhst != null && listDhst.Count > 0)
                    {
                        result = new MedilinkHL7.SDK.DauSinhTon();
                        listDhst = listDhst.OrderByDescending(o => o.EXECUTE_TIME ?? 0).ThenByDescending(o => o.ID).ToList();

                        long maxCreateTime = listDhst.Max(o => o.CREATE_TIME ?? 0);
                        long maxExecuteTime = listDhst.Max(o => o.EXECUTE_TIME ?? 0);

                        long maxTime = (new List<long>() { maxCreateTime, maxExecuteTime }).Max(o => o);

                        var dtMaxTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(maxTime);
                        if (dtMaxTime.HasValue) result.Ngay = dtMaxTime.Value;

                        result.ThongTinDauSinTon = new List<MedilinkHL7.SDK.DauSinhTon.ThongTinTheoDoi>();
                        foreach (var dhst in listDhst)
                        {
                            if (!result.BSA.HasValue) result.BSA = dhst.VIR_BODY_SURFACE_AREA;
                            if (!result.CanNang.HasValue) result.CanNang = dhst.WEIGHT;
                            if (!result.ChieuCao.HasValue) result.ChieuCao = dhst.HEIGHT;

                            MedilinkHL7.SDK.DauSinhTon.ThongTinTheoDoi tttd = new MedilinkHL7.SDK.DauSinhTon.ThongTinTheoDoi();
                            tttd.Mach = dhst.PULSE;
                            tttd.NhietDo = dhst.TEMPERATURE;

                            if (dhst.BLOOD_PRESSURE_MIN.HasValue || dhst.BLOOD_PRESSURE_MAX.HasValue) tttd.huyetAp = dhst.BLOOD_PRESSURE_MIN + "/" + dhst.BLOOD_PRESSURE_MAX;

                            if (dhst.PULSE.HasValue) tttd.NhipTim = dhst.PULSE + "lần/phút";

                            if (dhst.BREATH_RATE.HasValue) tttd.HoHap = dhst.BREATH_RATE + "lần/phút";

                            if (dhst.EXECUTE_TIME.HasValue)
                            {
                                var executeTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(dhst.EXECUTE_TIME.Value);
                                if (executeTime.HasValue) tttd.Ngay = executeTime.Value;
                            }

                            result.ThongTinDauSinTon.Add(tttd);
                        }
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

        private List<MedilinkHL7.SDK.ThongTinPTTT> ProcessThongTinPTTT(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.ThongTinPTTT> result = null;
            try
            {
                if (treatment != null)
                {
                    if (ListSereServ != null && ListSereServ.Count > 0)
                    {
                        var ssPttt = ListSereServ.Where(o => o.TDL_SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT || o.TDL_SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT).ToList();
                        if (ssPttt != null && ssPttt.Count > 0)
                        {
                            result = new List<MedilinkHL7.SDK.ThongTinPTTT>();
                            var ekipUser = HIS.HisEkipUser.GetByEkipIds(ssPttt.Select(s => s.EKIP_ID ?? 0).Distinct().ToList());
                            var listHisSsPttt = HIS.HisSereServPttt.GetBySereServIds(ssPttt.Select(s => s.ID).ToList());
                            foreach (var pttt in ssPttt)
                            {
                                MedilinkHL7.SDK.ThongTinPTTT ttPttt = new MedilinkHL7.SDK.ThongTinPTTT();

                                if (pttt.EKIP_ID.HasValue)
                                {
                                    var ekip = ekipUser != null ? ekipUser.Where(o => o.EKIP_ID == pttt.EKIP_ID.Value).ToList() : null;
                                    if (ekip != null && ekip.Count > 0)
                                    {
                                        ttPttt.Ekip = new List<MedilinkHL7.SDK.ThongTinHanhChanh>();
                                        foreach (var item in ekip)
                                        {
                                            ttPttt.Ekip.Add(Base.LocalData.CheckDiaChiBacSi(item.LOGINNAME, item.USERNAME));
                                        }
                                    }
                                }

                                ttPttt.NoiDung = pttt.DESCRIPTION;

                                var beginTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(pttt.BEGIN_TIME ?? pttt.INTRUCTION_TIME);
                                if (beginTime.HasValue) ttPttt.Ngay = beginTime.Value;
                                if (pttt.END_TIME.HasValue)
                                {
                                    var endTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(pttt.END_TIME.Value);
                                    if (endTime.HasValue) ttPttt.NgayGioKetThuc = endTime.Value;
                                }

                                var ptttRoom = HIS.HisRoom.GetById(pttt.TDL_EXECUTE_ROOM_ID);

                                ttPttt.PhongMo = ptttRoom != null ? ptttRoom.ROOM_NAME : "";
                                var hisSsPttt = listHisSsPttt.FirstOrDefault(o => o.SERE_SERV_ID == pttt.ID);
                                if (hisSsPttt != null)
                                {
                                    ttPttt.TinhTrang = hisSsPttt.PTTT_CONDITION_NAME;
                                    ttPttt.TuongTrinh = hisSsPttt.MANNER;
                                }

                                result.Add(ttPttt);
                            }
                        }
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

        private List<MedilinkHL7.SDK.ThongTinDiUng> ProcessThongTinDiUng(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.ThongTinDiUng> result = null;
            try
            {
                if (treatment != null)
                {
                    var allergyCard = HIS.HisAllergyCard.GetByTreatmentId(treatment.ID);
                    if (allergyCard != null && allergyCard.Count > 0)
                    {
                        result = new List<MedilinkHL7.SDK.ThongTinDiUng>();
                        var allergenic = HIS.HisAllergenic.GetByCardIds(allergyCard.Select(s => s.ID).ToList());

                        foreach (var item in allergyCard)
                        {
                            MedilinkHL7.SDK.ThongTinDiUng du = new MedilinkHL7.SDK.ThongTinDiUng();
                            du.BacSiXuTri = new List<MedilinkHL7.SDK.ThongTinHanhChanh>() { Base.LocalData.CheckDiaChiBacSi(item.DIAGNOSE_LOGINNAME, item.DIAGNOSE_USERNAME) };
                            var duTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(item.ISSUE_TIME);
                            if (duTime.HasValue)
                            {
                                du.NgayPhatHienDiUng = duTime.Value;
                            }
                            var aller = allergenic != null ? allergenic.Where(o => o.ALLERGY_CARD_ID == item.ID).ToList() : null;

                            if (aller != null && aller.Count > 0)
                            {
                                foreach (var al in aller)
                                {
                                    du.BieuHienTinhTrang = al.CLINICAL_EXPRESSION;
                                    du.TacNhanDiUng = al.ALLERGENIC_NAME;
                                    result.Add(du);
                                }
                            }
                        }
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

        private List<MedilinkHL7.SDK.ThongTinCanLamSang> ProcessThongTinCanLamSang(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.ThongTinCanLamSang> result = null;
            try
            {
                if (treatment != null)
                {
                    if (ListSereServ != null && ListSereServ.Count > 0)
                    {
                        result = new List<MedilinkHL7.SDK.ThongTinCanLamSang>();

                        var lstSereServTein = HIS.HisSereServTein.GetBySereServIds(ListSereServ.Select(s => s.ID).ToList());
                        foreach (var sereServ in ListSereServ)
                        {
                            MedilinkHL7.SDK.ThongTinCanLamSang cls = new MedilinkHL7.SDK.ThongTinCanLamSang();

                            cls.DVT = sereServ.SERVICE_UNIT_NAME;
                            cls.IDChiDinh = sereServ.ID;
                            cls.KetLuan = sereServ.CONCLUDE;
                            cls.Ma = sereServ.TDL_HEIN_SERVICE_BHYT_CODE ?? sereServ.TDL_SERVICE_CODE;
                            cls.NoiDung = sereServ.TDL_HEIN_SERVICE_BHYT_NAME ?? sereServ.TDL_SERVICE_NAME;
                            var intructionTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(sereServ.TDL_INTRUCTION_TIME);
                            if (intructionTime.HasValue) cls.Ngay = intructionTime.Value;
                            if (sereServ.FINISH_TIME.HasValue)
                            {
                                var finishTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(sereServ.FINISH_TIME.Value);
                                if (finishTime.HasValue) cls.NgayKetQua = finishTime.Value;
                            }
                            cls.SoLuong = sereServ.AMOUNT;
                            cls.LoaiCanLamSang = PMS.Access.NhomBHYT.Khac;

                            if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.HasValue)
                            {
                                if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__CDHA)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.ChanDoanHinhAnh;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__DVKTC)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.DVKTThanhToanTheoTyLe;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__GI_NT)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.GiuongNoiTru;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__GI_NGT)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.GiuongNgoaiTru;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__KH)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.KhamBenh;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__MAU)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.MauChePhamMau;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__PTTT)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.ThuThuatPhauThuat;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__TDCN)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.ThamDoChucNang;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__TH_UT)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.ThuocDieuTriUngThuChongThaiGhep;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__TH_TDM)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.ThuocTrongDanhMucBHYT;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__TH_TL)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.ThuocThanhToanTheoTyLe;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__VC)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.VanChuyen;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__VT_TL)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.VTYTThanhToanTheoTyLe;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__VT_TDM)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.VTYTTrongDanhMucBHYT;
                                }
                                else if (sereServ.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__XN)
                                {
                                    cls.LoaiCanLamSang = PMS.Access.NhomBHYT.XetNghiem;
                                }
                            }

                            cls.KetQua = ProcessKetQuaXetNghiem(sereServ, lstSereServTein);

                            result.Add(cls);
                        }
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

        private List<MedilinkHL7.SDK.KetQuaXetNghiem> ProcessKetQuaXetNghiem(V_HIS_SERE_SERV_2 sereServ, List<V_HIS_SERE_SERV_TEIN> lstSereServTein)
        {
            List<MedilinkHL7.SDK.KetQuaXetNghiem> result = null;
            try
            {
                if (sereServ != null && lstSereServTein != null && lstSereServTein.Count > 0)
                {
                    var ssTein = lstSereServTein.Where(o => o.SERE_SERV_ID == sereServ.ID).ToList();
                    if (ssTein != null && ssTein.Count > 0)
                    {
                        result = new List<MedilinkHL7.SDK.KetQuaXetNghiem>();
                        foreach (var item in ssTein)
                        {
                            MedilinkHL7.SDK.KetQuaXetNghiem kq = new MedilinkHL7.SDK.KetQuaXetNghiem();

                            kq.KetQua = item.VALUE;
                            kq.MaThongSoKetQua = item.TEST_INDEX_CODE;
                            kq.TenThongSoKetQua = item.TEST_INDEX_NAME;
                            kq.DVT = item.TEST_INDEX_UNIT_NAME;

                            if (HIS.HisSereServTein.TestIndexRange != null && HIS.HisSereServTein.TestIndexRange.Count > 0)
                            {
                                var range = HIS.HisSereServTein.TestIndexRange.FirstOrDefault(o => o.TEST_INDEX_ID == item.TEST_INDEX_ID);
                                if (range != null)
                                {
                                    kq.Max = range.MAX_VALUE;
                                    kq.Min = range.MIN_VALUE;
                                }
                            }
                            result.Add(kq);
                        }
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

        private List<MedilinkHL7.SDK.ThuocSuDung> ProcessThuocSuDung(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.ThuocSuDung> result = null;
            try
            {
                if (treatment != null)
                {
                    if (ListSereServ != null && ListSereServ.Count > 0)
                    {
                        var listThuoc = ListSereServ.Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC).ToList();
                        var listVatTu = ListSereServ.Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT).ToList();
                        var listMau = ListSereServ.Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU).ToList();

                        if (listThuoc != null && listThuoc.Count > 0)
                        {
                            if (result == null) result = new List<MedilinkHL7.SDK.ThuocSuDung>();

                            foreach (var thuoc in listThuoc)
                            {
                                MedilinkHL7.SDK.ThuocSuDung ado = new MedilinkHL7.SDK.ThuocSuDung();

                                ado.BacSiChoYLenh = Base.LocalData.GetDiaChiBacSiYeuCau(thuoc);
                                ado.CachDung = thuoc.TUTORIAL;
                                ado.DVT = thuoc.SERVICE_UNIT_NAME;
                                ado.HamLuong = thuoc.CONCENTRA;
                                ado.LoSanXuat = thuoc.TDL_MEDICINE_PACKAGE_NUMBER;
                                var intructionTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(thuoc.TDL_INTRUCTION_TIME);
                                if (intructionTime.HasValue) ado.NgayYLenh = intructionTime.Value;
                                ado.TenDuongDung = thuoc.MEDICINE_USE_FORM_CODE;
                                ado.MaThuoc = thuoc.ACTIVE_INGR_BHYT_CODE ?? thuoc.TDL_SERVICE_CODE;
                                ado.TenThuoc = thuoc.ACTIVE_INGR_BHYT_NAME ?? thuoc.TDL_SERVICE_NAME;
                                ado.SoLuong1LanDung = thuoc.AMOUNT;

                                result.Add(ado);
                            }
                        }

                        if (listVatTu != null && listVatTu.Count > 0)
                        {
                            if (result == null) result = new List<MedilinkHL7.SDK.ThuocSuDung>();

                            foreach (var vatTu in listVatTu)
                            {
                                MedilinkHL7.SDK.ThuocSuDung ado = new MedilinkHL7.SDK.ThuocSuDung();

                                ado.BacSiChoYLenh = Base.LocalData.GetDiaChiBacSiYeuCau(vatTu);
                                ado.CachDung = vatTu.TUTORIAL;
                                ado.DVT = vatTu.SERVICE_UNIT_NAME;
                                ado.HamLuong = vatTu.CONCENTRA;
                                //ado.LoSanXuat = vatTu.TDL_MEDICINE_PACKAGE_NUMBER;
                                var intructionTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(vatTu.TDL_INTRUCTION_TIME);
                                if (intructionTime.HasValue) ado.NgayYLenh = intructionTime.Value;

                                ado.MaThuoc = vatTu.TDL_HEIN_SERVICE_BHYT_CODE ?? vatTu.TDL_SERVICE_CODE;
                                ado.TenThuoc = vatTu.TDL_HEIN_SERVICE_BHYT_NAME ?? vatTu.TDL_SERVICE_NAME;
                                ado.SoLuong1LanDung = vatTu.AMOUNT;

                                result.Add(ado);
                            }
                        }

                        if (listMau != null && listMau.Count > 0)
                        {
                            if (result == null) result = new List<MedilinkHL7.SDK.ThuocSuDung>();

                            foreach (var mau in listMau)
                            {
                                MedilinkHL7.SDK.ThuocSuDung ado = new MedilinkHL7.SDK.ThuocSuDung();

                                ado.BacSiChoYLenh = Base.LocalData.GetDiaChiBacSiYeuCau(mau);
                                ado.CachDung = mau.TUTORIAL;
                                ado.DVT = mau.SERVICE_UNIT_NAME;
                                ado.HamLuong = mau.CONCENTRA;
                                //ado.LoSanXuat = vatTu.TDL_MEDICINE_PACKAGE_NUMBER;
                                var intructionTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(mau.TDL_INTRUCTION_TIME);
                                if (intructionTime.HasValue) ado.NgayYLenh = intructionTime.Value;

                                ado.MaThuoc = mau.TDL_HEIN_SERVICE_BHYT_CODE ?? mau.TDL_SERVICE_CODE;
                                ado.TenThuoc = mau.TDL_HEIN_SERVICE_BHYT_NAME ?? mau.TDL_SERVICE_NAME;
                                ado.SoLuong1LanDung = mau.AMOUNT;

                                result.Add(ado);
                            }
                        }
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

        private MedilinkHL7.SDK.ThongTinHanhChanh ProcessThongTinHanhChanh(V_HIS_TREATMENT treatment)
        {
            MedilinkHL7.SDK.ThongTinHanhChanh result = null;
            try
            {
                if (treatment != null)
                {
                    result = new MedilinkHL7.SDK.ThongTinHanhChanh();

                    result.HoTen = treatment.TDL_PATIENT_NAME;
                    result.Ma = treatment.TDL_PATIENT_CODE;
                    result.NamSinh = Inventec.Common.TypeConvert.Parse.ToInt32(treatment.TDL_PATIENT_DOB.ToString().Substring(0, 4));
                    result.NgaySinh = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(treatment.TDL_PATIENT_DOB).Value;

                    if (treatment.TDL_PATIENT_GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE) result.GioiTinh = 0;
                    else if (treatment.TDL_PATIENT_GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE) result.GioiTinh = 1;

                    var patient = HIS.HisPatient.GetPatientById(treatment.PATIENT_ID);
                    if (patient != null)
                    {
                        MedilinkHL7.SDK.ThongTinDiaChi diaChi = new MedilinkHL7.SDK.ThongTinDiaChi();
                        diaChi.DiaChiDuongPho = patient.COMMUNE_NAME + " " + patient.ADDRESS;
                        diaChi.QuanHuyen = patient.DISTRICT_NAME;
                        diaChi.TinhThanh = patient.PROVINCE_NAME;
                        diaChi.QuocGia = patient.NATIONAL_NAME;
                        result.DiaChi = new List<MedilinkHL7.SDK.ThongTinDiaChi>() { diaChi };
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

        private List<MedilinkHL7.SDK.ThongTinHanhChanh> ProcessThongTinNguoiThan(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.ThongTinHanhChanh> result = null;
            try
            {
                if (treatment != null)
                {
                    var patient = HIS.HisPatient.GetPatientById(treatment.PATIENT_ID);
                    if (patient != null)
                    {
                        if (!String.IsNullOrWhiteSpace(patient.RELATIVE_NAME))
                        {
                            MedilinkHL7.SDK.ThongTinHanhChanh tthc = new MedilinkHL7.SDK.ThongTinHanhChanh();

                            tthc.HoTen = patient.RELATIVE_NAME;
                            if (!String.IsNullOrWhiteSpace(patient.RELATIVE_ADDRESS))
                            {
                                MedilinkHL7.SDK.ThongTinDiaChi diaChi = new MedilinkHL7.SDK.ThongTinDiaChi();
                                diaChi.DiaChiDuongPho = patient.RELATIVE_ADDRESS;
                                tthc.DiaChi = new List<MedilinkHL7.SDK.ThongTinDiaChi>() { diaChi };
                            }

                            if (!String.IsNullOrWhiteSpace(patient.RELATIVE_CMND_NUMBER))
                            {
                                if (tthc.ThongTinLienLac == null) tthc.ThongTinLienLac = new List<string>();
                                tthc.ThongTinLienLac.Add(patient.RELATIVE_CMND_NUMBER);
                            }

                            if (!String.IsNullOrWhiteSpace(patient.RELATIVE_MOBILE))
                            {
                                if (tthc.ThongTinLienLac == null) tthc.ThongTinLienLac = new List<string>();
                                tthc.ThongTinLienLac.Add(patient.RELATIVE_MOBILE);
                            }

                            if (!String.IsNullOrWhiteSpace(patient.RELATIVE_PHONE))
                            {
                                if (tthc.ThongTinLienLac == null) tthc.ThongTinLienLac = new List<string>();
                                tthc.ThongTinLienLac.Add(patient.RELATIVE_PHONE);
                            }

                            if (result == null) result = new List<MedilinkHL7.SDK.ThongTinHanhChanh>();
                            result.Add(tthc);
                        }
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

        //khong co bo qua
        private List<MedilinkHL7.SDK.TienSuYKhoa> ProcessTienSuYKhoa(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.TienSuYKhoa> result = null;
            try
            {
                if (treatment != null)
                {
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private List<MedilinkHL7.SDK.TienSuGiaDinh> ProcessTienSuGiaDinh(V_HIS_TREATMENT treatment)
        {
            List<MedilinkHL7.SDK.TienSuGiaDinh> result = null;
            try
            {
                if (treatment != null && ListServiceReq != null && ListServiceReq.Count > 0)
                {
                    var exam = ListServiceReq.Where(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH).ToList();
                    if (exam != null && exam.Count > 0)
                    {
                        foreach (var item in exam)
                        {
                            if (!string.IsNullOrWhiteSpace(item.PATHOLOGICAL_HISTORY_FAMILY))
                            {
                                MedilinkHL7.SDK.TienSuGiaDinh giadinh = new MedilinkHL7.SDK.TienSuGiaDinh();
                                giadinh.TienSu = item.PATHOLOGICAL_HISTORY_FAMILY;

                                if (result == null) result = new List<MedilinkHL7.SDK.TienSuGiaDinh>();
                                result.Add(giadinh);
                            }
                        }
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

        private List<string> ProcessTienSuBenh(V_HIS_TREATMENT treatment)
        {
            List<string> result = null;
            try
            {
                if (treatment != null && ListServiceReq != null && ListServiceReq.Count > 0)
                {
                    var exam = ListServiceReq.Where(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH).ToList();
                    if (exam != null && exam.Count > 0)
                    {
                        result = exam.Select(s => s.PATHOLOGICAL_HISTORY).Distinct().ToList();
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

        private MedilinkHL7.SDK.ThongTinDieuTri ProcessThongTinDieuTri(V_HIS_TREATMENT treatment)
        {
            MedilinkHL7.SDK.ThongTinDieuTri result = null;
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
                    result.BacSiDieuTri = new List<MedilinkHL7.SDK.ThongTinHanhChanh>() { Base.LocalData.GetDiaChiBacSi(treatment) };
                    result.TomTatLamSang = treatment.CLINICAL_NOTE;

                    if (treatment.END_ROOM_ID.HasValue)
                    {
                        result.MaKhoaPhong = treatment.END_ROOM_CODE;
                        result.TenKhoaPhong = treatment.END_ROOM_NAME;
                    }

                    if (ListServiceReq != null && ListServiceReq.Count > 0)
                    {
                        var exam = ListServiceReq.Where(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH).ToList();
                        if (exam != null && exam.Count > 0)
                        {
                            result.KhamCoXuongKhop = string.Join(",", exam.Select(s => s.PART_EXAM_MUSCLE_BONE).Distinct().ToList());
                            result.KhamHoHap = string.Join(",", exam.Select(s => s.PART_EXAM_RESPIRATORY).Distinct().ToList());
                            result.KhamMat = string.Join(",", exam.Select(s => s.PART_EXAM_EYE).Distinct().ToList());
                            result.KhamNoiTiet = string.Join(",", exam.Select(s => s.PART_EXAM_OEND).Distinct().ToList());//
                            result.KhamRangHamMat = string.Join(",", exam.Select(s => s.PART_EXAM_STOMATOLOGY).Distinct().ToList());
                            result.KhamSanPhuKhoa = string.Join(",", exam.Select(s => s.PART_EXAM_OBSTETRIC).Distinct().ToList());
                            result.KhamTaiMuiHong = string.Join(",", exam.Select(s => s.PART_EXAM_ENT).Distinct().ToList());
                            result.KhamTamThan = string.Join(",", exam.Select(s => s.PART_EXAM_MENTAL).Distinct().ToList());
                            result.KhamTieuHoa = string.Join(",", exam.Select(s => s.PART_EXAM_DIGESTION).Distinct().ToList());
                            result.KhamToanThan = string.Join(",", exam.Select(s => s.FULL_EXAM).Distinct().ToList());
                            result.KhamTuanHoan = string.Join(",", exam.Select(s => s.PART_EXAM_CIRCULATION).Distinct().ToList());
                            result.KhamThanKinh = string.Join(",", exam.Select(s => s.PART_EXAM_NEUROLOGICAL).Distinct().ToList());
                            result.KhamThanTietNieu = string.Join(",", exam.Select(s => s.PART_EXAM_KIDNEY_UROLOGY).Distinct().ToList());
                            result.QuaTrinhBenhLy = string.Join(",", exam.Select(s => s.PATHOLOGICAL_PROCESS).Distinct().ToList());
                            result.TomTatCanLamSang = exam.Select(s => s.SUBCLINICAL).Distinct().ToList();

                            if (String.IsNullOrWhiteSpace(result.MaKhoaPhong))
                            {
                                var reqMain = exam.OrderBy(o => o.CREATE_TIME).FirstOrDefault();
                                result.MaKhoaPhong = reqMain.REQUEST_ROOM_CODE;
                                result.TenKhoaPhong = reqMain.REQUEST_ROOM_NAME;
                            }
                        }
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

        private MedilinkHL7.SDK.ThongTinBenhVien ProcessThongTinBenhVien(V_HIS_TREATMENT treatment)
        {
            MedilinkHL7.SDK.ThongTinBenhVien result = null;
            try
            {
                if (treatment != null)
                {
                    var branch = HIS.HisBranch.GetBranchById(treatment.BRANCH_ID);
                    if (branch != null)
                    {
                        result = new MedilinkHL7.SDK.ThongTinBenhVien();
                        MedilinkHL7.SDK.ThongTinDiaChi diaChi = new MedilinkHL7.SDK.ThongTinDiaChi();
                        diaChi.DiaChiDuongPho = branch.COMMUNE_NAME + " " + branch.ADDRESS;
                        diaChi.QuanHuyen = branch.DISTRICT_NAME;
                        diaChi.TinhThanh = branch.PROVINCE_NAME;
                        result.DiaChi = new List<MedilinkHL7.SDK.ThongTinDiaChi>() { diaChi };
                        result.MaBenhVien = branch.HEIN_MEDI_ORG_CODE;
                        result.TenBenhVien = branch.BRANCH_NAME;
                        result.ThongTinLienLac = new List<string>();
                        if (!string.IsNullOrWhiteSpace(branch.PHONE))
                        {
                            result.ThongTinLienLac.Add(branch.PHONE);
                        }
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
    }
}
