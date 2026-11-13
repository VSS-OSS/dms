using Inventec.Common.WebApiClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.ApiConsumerManager
{
    public class ApiConsumerStore
    {
        private static ApiConsumerWrapper mosConsumer;
        public static ApiConsumerWrapper MosConsumer
        {
            get
            {
                if (mosConsumer == null)
                {
                    mosConsumer = new ApiConsumerWrapper(
                        true,
                        DMS.UTILITY.Constant.APPLICATION_CODE,
                        ConfigurationManager.AppSettings["Inventec.MosConsumer.Base.Uri"],
                        ConfigurationManager.AppSettings["Inventec.MosConsumer.Acs.Uri"],
                        ConfigurationManager.AppSettings["Inventec.MosConsumer.LoginName"],
                        ConfigurationManager.AppSettings["Inventec.MosConsumer.Password"]);
                    mosConsumer.UseRegistry(false);
                }
                return mosConsumer;
            }
        }
    }
}
