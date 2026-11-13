using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.GetManager.CdaBO
{
    class TypeCollection
    {
        internal static readonly List<Type> CacLanVaoVien = new List<Type>() { typeof(MedilinkHL7.SDK.CacLanVaoVien), typeof(List<MedilinkHL7.SDK.CacLanVaoVien>) };
        internal static readonly List<Type> ThongTinBenhNhan = new List<Type>() { typeof(MedilinkHL7.SDK.ThongTinBenhNhan), typeof(List<MedilinkHL7.SDK.ThongTinBenhNhan>) };
    }
}
