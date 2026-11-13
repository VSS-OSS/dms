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
    internal class HisTreatment
    {
        internal static V_HIS_TREATMENT GetTreatmentById(long treatmentId)
        {
            V_HIS_TREATMENT result = null;
            try
            {
                if (treatmentId > 0)
                {
                    CommonParam param = new CommonParam();
                    MOS.Filter.HisTreatmentViewFilter filter = new MOS.Filter.HisTreatmentViewFilter();
                    filter.ID = treatmentId;
                    var apiResult = DMS.ApiConsumerManager.ApiConsumerStore.MosConsumer.Get<List<V_HIS_TREATMENT>>(true, HisRequestUriStore.HIS_TREATMENT_GETVIEW, param, filter);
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

        internal static List<V_HIS_TREATMENT> GetTreatmentByPatientId(long patientId)
        {
            List<V_HIS_TREATMENT> result = null;
            try
            {
                if (patientId > 0)
                {
                    CommonParam param = new CommonParam();
                    MOS.Filter.HisTreatmentViewFilter filter = new MOS.Filter.HisTreatmentViewFilter();
                    filter.PATIENT_ID = patientId;
                    result = DMS.ApiConsumerManager.ApiConsumerStore.MosConsumer.Get<List<V_HIS_TREATMENT>>(true, HisRequestUriStore.HIS_TREATMENT_GETVIEW, param, filter);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static V_HIS_TREATMENT GetTreatmentByCode(string treatmentCode)
        {
            V_HIS_TREATMENT result = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(treatmentCode))
                {
                    CommonParam param = new CommonParam();
                    MOS.Filter.HisTreatmentViewFilter filter = new MOS.Filter.HisTreatmentViewFilter();
                    filter.TREATMENT_CODE__EXACT = treatmentCode;
                    var apiResult = DMS.ApiConsumerManager.ApiConsumerStore.MosConsumer.Get<List<V_HIS_TREATMENT>>(true, HisRequestUriStore.HIS_TREATMENT_GETVIEW, param, filter);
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
