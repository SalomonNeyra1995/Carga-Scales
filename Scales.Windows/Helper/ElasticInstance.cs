using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Elastic.Apm;
//using Elastic.Apm.Api;

namespace Scales.Helper
{
    public class ElasticInstance
    {
        public static void Init()
        {
            Environment.SetEnvironmentVariable("ELASTIC_APM_SERVER_URLS", ConfigurationManager.AppSettings["ElasticApm:ServerUrls"]);
            Environment.SetEnvironmentVariable("ELASTIC_APM_SERVICE_NAME", ConfigurationManager.AppSettings["ElasticApm:ServiceName"]);
        }

        public static void LogException(Exception e, Dictionary<string, string> additionalInformation)
        {
            /*var _currentTransaction = Agent.Tracer.CurrentTransaction;

            if (_currentTransaction == null)
            {
                var transaction = Agent.Tracer.StartTransaction("Error", "error");
                foreach (var o in additionalInformation)
                {
                    transaction.Labels.Add("DATA_ERR_" + o.Key, o.Value);
                }
                transaction.CaptureException(e);
                transaction.End();
            }
            else
            {

                foreach (var o in additionalInformation)
                {
                    _currentTransaction.Labels.Add("DATA_ERR_" + o.Key, o.Value);
                }
                _currentTransaction.CaptureException(e);
                _currentTransaction.End();
            }*/
        }

        public static void LogException(Exception e)
        {
            /*var _currentTransaction = Agent.Tracer.CurrentTransaction;

            if (_currentTransaction == null)
            {
                var transaction = Agent.Tracer.StartTransaction("Error", "error");
                transaction.CaptureException(e);
                transaction.End();
            }
            else
            {
                _currentTransaction.CaptureException(e);
                _currentTransaction.End();
            }*/
        }

        public static void LogStartTransaction(string transactionName, Dictionary<string, string> additionalInformation, string type)
        {
            /*var _currentTransaction = Agent.Tracer.StartTransaction(transactionName, type);

            foreach (var o in additionalInformation)
            {
                _currentTransaction.Labels.Add("DATA_IN_" + o.Key, o.Value);
            }*/
        }

        public static void LogStartTransaction(string transactionName, Dictionary<string, string> additionalInformation)
        {
            /*var _currentTransaction = Agent.Tracer.StartTransaction(transactionName, ApiConstants.TypeRequest);

            foreach (var o in additionalInformation)
            {
                _currentTransaction.Labels.Add("DATA_IN_" + o.Key, o.Value);
            }*/
        }

        
        public static void LogStartTransaction(string transactionName)
        {
            //Agent.Tracer.StartTransaction(transactionName, ApiConstants.TypeRequest);
        }

       
        public static void LogStartTransaction(string transactionName, string type)
        {
            //Agent.Tracer.StartTransaction(transactionName, type);
        }

        public static void LogEndTransaction()
        {
            /*var _currentTransaction = Agent.Tracer.CurrentTransaction;

            if (_currentTransaction == null) return;

            _currentTransaction.End();*/
        }
    }
}
