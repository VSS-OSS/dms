using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.GetManager.CdaBO
{
    public class GetCdaBusiness : BusinessBase
    {
        public GetCdaBusiness()
            : base()
        {

        }

        public GetCdaBusiness(CommonParam param)
            : base(param)
        {

        }

        public T Get<T>(object data)
        {
            T result = default(T);
            try
            {
                IGet behavior = new Get(param, data).Execute<T>();
                result = behavior != null ? (T)System.Convert.ChangeType(behavior.Get(), typeof(T)) : default(T);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = default(T);
            }
            return result;
        }
    }
}
