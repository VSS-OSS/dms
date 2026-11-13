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
    internal class HisEkipUser
    {
        internal static List<HIS_EKIP_USER> GetByFilter(MOS.Filter.HisEkipUserFilter filter)
        {
            List<HIS_EKIP_USER> result = null;
            try
            {
                if (filter != null)
                {
                    CommonParam param = new CommonParam();
                    result = ApiConsumerStore.MosConsumer.Get<List<HIS_EKIP_USER>>(true, HisRequestUriStore.HIS_EKIP_USER_GET, param, filter);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static List<HIS_EKIP_USER> GetByEkipId(long ekipId)
        {
            List<HIS_EKIP_USER> result = null;
            try
            {
                if (ekipId > 0)
                {
                    MOS.Filter.HisEkipUserFilter filter = new MOS.Filter.HisEkipUserFilter();
                    filter.EKIP_ID = ekipId;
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

        internal static List<HIS_EKIP_USER> GetByEkipIds(List<long> ekipIds)
        {
            List<HIS_EKIP_USER> result = null;
            try
            {
                if (ekipIds != null && ekipIds.Count > 0)
                {
                    result = new List<HIS_EKIP_USER>();

                    int skip = 0;
                    while (ekipIds.Count - skip > 0)
                    {
                        var lstId = ekipIds.Skip(skip).Take(100).ToList();
                        skip += 100;
                        MOS.Filter.HisEkipUserFilter filter = new MOS.Filter.HisEkipUserFilter();
                        filter.EKIP_IDs = lstId;
                        var apiResult = GetByFilter(filter);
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
