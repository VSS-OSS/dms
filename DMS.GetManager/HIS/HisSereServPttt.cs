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
    internal class HisSereServPttt
    {
        internal static List<V_HIS_SERE_SERV_PTTT> GetBySereServIds(List<long> sereServIds)
        {
            List<V_HIS_SERE_SERV_PTTT> result = null;
            try
            {
                if (sereServIds != null && sereServIds.Count > 0)
                {
                    result = new List<V_HIS_SERE_SERV_PTTT>();

                    int skip = 0;
                    while (sereServIds.Count - skip > 0)
                    {
                        CommonParam param = new CommonParam();
                        var lstId = sereServIds.Skip(skip).Take(100).ToList();
                        skip += 100;
                        MOS.Filter.HisSereServTeinViewFilter filter = new MOS.Filter.HisSereServTeinViewFilter();
                        filter.SERE_SERV_IDs = lstId;
                        var apiResult = ApiConsumerStore.MosConsumer.Get<List<V_HIS_SERE_SERV_PTTT>>(true, HisRequestUriStore.HIS_SERE_SERV_PTTT_GETVIEW, param, filter);
                        if (apiResult != null && apiResult.Count > 0)
                        {
                            result.AddRange(apiResult);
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
