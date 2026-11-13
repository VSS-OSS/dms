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
    internal class HisServiceReq
    {
        internal static List<V_HIS_SERVICE_REQ> GetServiceReqByTreatmentId(long treatmentId)
        {
            List<V_HIS_SERVICE_REQ> result = null;
            try
            {
                CommonParam param = new CommonParam();
                MOS.Filter.HisServiceReqViewFilter filter = new MOS.Filter.HisServiceReqViewFilter();
                filter.TREATMENT_ID = treatmentId;
                result = GetServiceReqByFilter(filter);
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static List<V_HIS_SERVICE_REQ> GetServiceReqByTreatmentIds(List<long> treatmentIds)
        {
            List<V_HIS_SERVICE_REQ> result = null;
            try
            {
                CommonParam param = new CommonParam();
                MOS.Filter.HisServiceReqViewFilter filter = new MOS.Filter.HisServiceReqViewFilter();
                filter.TREATMENT_IDs = treatmentIds;
                result = GetServiceReqByFilter(filter);
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static List<V_HIS_SERVICE_REQ> GetServiceReqByFilter(MOS.Filter.HisServiceReqViewFilter filter)
        {
            List<V_HIS_SERVICE_REQ> result = null;
            try
            {
                if (filter != null)
                {
                    CommonParam param = new CommonParam();
                    result = DMS.ApiConsumerManager.ApiConsumerStore.MosConsumer.Get<List<V_HIS_SERVICE_REQ>>(true, HisRequestUriStore.HIS_SERVICE_REQ_GETVIEW, param, filter);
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
