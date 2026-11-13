using DMS.ApiConsumerManager;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.GetManager.HIS
{
    internal class HisDepartment
    {
        private static List<HIS_DEPARTMENT> DATA;

        internal static HIS_DEPARTMENT GetById(long departmentId)
        {
            HIS_DEPARTMENT result = null;
            try
            {
                if (departmentId > 0)
                {
                    if (DATA == null) DATA = GetByFilter(new MOS.Filter.HisDepartmentFilter());

                    if (DATA != null && DATA.Count > 0) result = DATA.FirstOrDefault(o => o.ID == departmentId);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static List<HIS_DEPARTMENT> GetByFilter(MOS.Filter.HisDepartmentFilter filter)
        {
            List<HIS_DEPARTMENT> result = null;
            try
            {
                if (filter != null)
                {
                    CommonParam param = new CommonParam();
                    result = ApiConsumerStore.MosConsumer.Get<List<HIS_DEPARTMENT>>(true, HisRequestUriStore.HIS_DEPARTMENT_GET, param, filter);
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
