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
    internal class HisPatient
    {
        internal static V_HIS_PATIENT GetPatientById(long patientId)
        {
            V_HIS_PATIENT result = null;
            try
            {
                if (patientId > 0)
                {
                    CommonParam param = new CommonParam();
                    MOS.Filter.HisPatientViewFilter filter = new MOS.Filter.HisPatientViewFilter();
                    filter.ID = patientId;
                    var apiResult = ApiConsumerStore.MosConsumer.Get<List<V_HIS_PATIENT>>(true, HisRequestUriStore.HIS_PATIENT_GETVIEW, param, filter);
                    if (apiResult != null && apiResult.Count > 0)
                    {
                        result = apiResult.FirstOrDefault();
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

        internal static V_HIS_PATIENT GetPatientByCode(string patientCode)
        {
            V_HIS_PATIENT result = null;
            try
            {
                if (!String.IsNullOrWhiteSpace(patientCode))
                {
                    CommonParam param = new CommonParam();
                    MOS.Filter.HisPatientViewFilter filter = new MOS.Filter.HisPatientViewFilter();
                    filter.PATIENT_CODE__EXACT = patientCode;
                    var apiResult = ApiConsumerStore.MosConsumer.Get<List<V_HIS_PATIENT>>(true, HisRequestUriStore.HIS_PATIENT_GETVIEW, param, filter);
                    if (apiResult != null && apiResult.Count > 0)
                    {
                        result = apiResult.FirstOrDefault();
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
