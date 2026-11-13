using DMS.GetManager.CdaBO.CacLanVaoVien;
using DMS.GetManager.CdaBO.ThongTinBenhNhan;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.GetManager.CdaBO
{
    class Get : BusinessBase
    {
        private object entity;

        internal Get(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IGet Execute<T>()
        {
            IGet result = null;
            try
            {
                if (TypeCollection.CacLanVaoVien.Contains(typeof(T)))
                {
                    result = CacLanVaoVienGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.ThongTinBenhNhan.Contains(typeof(T)))
                {
                    result = ThongTinBenhNhanGetBehaviorFactory.MakeIGet(param, this.entity);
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
    }
}
