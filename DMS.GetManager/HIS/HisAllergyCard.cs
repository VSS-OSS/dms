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
    internal class HisAllergyCard
    {
        internal static List<HIS_ALLERGY_CARD> GetByCardIds(List<long> cardIds)
        {
            List<HIS_ALLERGY_CARD> result = null;
            try
            {
                if (cardIds != null && cardIds.Count > 0)
                {
                    result = new List<HIS_ALLERGY_CARD>();

                    int skip = 0;
                    while (cardIds.Count - skip > 0)
                    {
                        var lstId = cardIds.Skip(skip).Take(100).ToList();
                        skip += 100;
                        MOS.Filter.HisAllergyCardFilter filter = new MOS.Filter.HisAllergyCardFilter();
                        filter.IDs = lstId;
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

        internal static List<HIS_ALLERGY_CARD> GetByFilter(MOS.Filter.HisAllergyCardFilter filter)
        {
            List<HIS_ALLERGY_CARD> result = null;
            try
            {
                if (filter != null)
                {
                    CommonParam param = new CommonParam();
                    result = ApiConsumerStore.MosConsumer.Get<List<HIS_ALLERGY_CARD>>(true, HisRequestUriStore.HIS_ALLERGY_CARD_GET, param, filter);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static List<HIS_ALLERGY_CARD> GetByTreatmentId(long trearmentId)
        {
            List<HIS_ALLERGY_CARD> result = null;
            try
            {
                if (trearmentId > 0)
                {
                    MOS.Filter.HisAllergyCardFilter filter = new MOS.Filter.HisAllergyCardFilter();
                    filter.TREATMENT_ID = trearmentId;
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
