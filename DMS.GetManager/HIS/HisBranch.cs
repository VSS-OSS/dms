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
    internal class HisBranch
    {
        private static List<HIS_BRANCH> DATA;

        internal static HIS_BRANCH GetBranchById(long branchId)
        {
            HIS_BRANCH result = null;
            try
            {
                if (branchId > 0)
                {
                    if (DATA == null) DATA = GetByFilter(new MOS.Filter.HisBranchFilter());

                    if (DATA != null && DATA.Count > 0) result = DATA.FirstOrDefault(o => o.ID == branchId);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static List<HIS_BRANCH> GetByFilter(MOS.Filter.HisBranchFilter filter)
        {
            List<HIS_BRANCH> result = null;
            try
            {
                if (filter != null)
                {
                    CommonParam param = new CommonParam();
                    result = ApiConsumerStore.MosConsumer.Get<List<HIS_BRANCH>>(true, HisRequestUriStore.HIS_BRANCH_GET, param, filter);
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
