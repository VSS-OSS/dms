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
    internal class HisAllergenic
    {
        internal static List<HIS_ALLERGENIC> GetByPatientId(long patientId)
        {
            List<HIS_ALLERGENIC> result = null;
            try
            {
                if (patientId > 0)
                {
                    MOS.Filter.HisAllergenicFilter filter = new MOS.Filter.HisAllergenicFilter();
                    filter.TDL_PATIENT_ID = patientId;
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

        internal static List<HIS_ALLERGENIC> GetByFilter(MOS.Filter.HisAllergenicFilter filter)
        {
            List<HIS_ALLERGENIC> result = null;
            try
            {
                if (filter != null)
                {
                    CommonParam param = new CommonParam();
                    result = ApiConsumerStore.MosConsumer.Get<List<HIS_ALLERGENIC>>(true, HisRequestUriStore.HIS_ALLERGENIC_GET, param, filter);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static List<HIS_ALLERGENIC> GetByCardIds(List<long> cardIds)
        {
            List<HIS_ALLERGENIC> result = null;
            try
            {
                if (cardIds != null && cardIds.Count > 0)
                {
                    result = new List<HIS_ALLERGENIC>();

                    int skip = 0;
                    while (cardIds.Count - skip > 0)
                    {
                        var lstId = cardIds.Skip(skip).Take(100).ToList();
                        skip += 100;
                        MOS.Filter.HisAllergenicFilter filter = new MOS.Filter.HisAllergenicFilter();
                        filter.ALLERGY_CARD_IDs = lstId;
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
