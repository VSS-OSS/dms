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
    internal class HisDhst
    {
        internal static List<V_HIS_DHST> GetByFilter(MOS.Filter.HisDhstViewFilter filter)
        {
            List<V_HIS_DHST> result = null;
            try
            {
                if (filter != null)
                {
                    CommonParam param = new CommonParam();
                    result = ApiConsumerStore.MosConsumer.Get<List<V_HIS_DHST>>(true, HisRequestUriStore.HIS_DHST_GETVIEW, param, filter);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static List<V_HIS_DHST> GetByTreatmentId(long treatmentId)
        {
            List<V_HIS_DHST> result = null;
            try
            {
                if (treatmentId > 0)
                {
                    MOS.Filter.HisDhstViewFilter filter = new MOS.Filter.HisDhstViewFilter();
                    filter.TREATMENT_ID = treatmentId;
                    result = GetByFilter(filter);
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
