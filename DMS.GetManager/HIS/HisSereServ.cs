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
    internal class HisSereServ
    {
        internal static List<V_HIS_SERE_SERV_2> GetSereServ2ByTreatmentId(long treatmentId)
        {
            List<V_HIS_SERE_SERV_2> result = null;
            try
            {
                if (treatmentId > 0)
                {
                    CommonParam param = new CommonParam();
                    MOS.Filter.HisSereServView2Filter filter = new MOS.Filter.HisSereServView2Filter();
                    filter.TREATMENT_ID = treatmentId;
                    result = ApiConsumerStore.MosConsumer.Get<List<V_HIS_SERE_SERV_2>>(true, HisRequestUriStore.HIS_SERE_SERV_GETVIEW_2, param, filter);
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
