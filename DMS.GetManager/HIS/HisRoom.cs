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
    internal class HisRoom
    {
        private static List<V_HIS_ROOM> DATA { get; set; }

        internal static List<V_HIS_ROOM> GetByFilter(MOS.Filter.HisRoomViewFilter filter)
        {
            List<V_HIS_ROOM> result = null;
            try
            {
                if (filter != null)
                {
                    CommonParam param = new CommonParam();
                    result = ApiConsumerStore.MosConsumer.Get<List<V_HIS_ROOM>>(true, HisRequestUriStore.HIS_ROOM_GETVIEW, param, filter);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static V_HIS_ROOM GetById(long roomId)
        {
            V_HIS_ROOM result = null;
            try
            {
                if (roomId > 0)
                {
                    if (DATA == null) DATA = GetByFilter(new MOS.Filter.HisRoomViewFilter());

                    if (DATA != null && DATA.Count > 0) result = DATA.FirstOrDefault(o => o.ID == roomId);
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
