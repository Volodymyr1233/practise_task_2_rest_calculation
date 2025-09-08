using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text;
using System.Xml.Linq;

namespace RestCalculation.Services
{
    public class CalculationXMLRequests
    {
        internal static HttpClient client = new HttpClient();
        internal static string url = "http://www.dneonline.com/calculator.asmx";

        public static async Task<int> AddNumbersXML(int a, int b)
        {
            string xmlContent = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                  <soap12:Body>
                    <Add xmlns=""http://tempuri.org/"">
                      <intA>{a}</intA>
                      <intB>{b}</intB>
                    </Add>
                  </soap12:Body>
                </soap12:Envelope>";

            string soapResponse = await PostXMLRequest(xmlContent);

            return ConvertXMLToInt(soapResponse, "AddResult");


        }

        public static async Task<int> SubtractNumbersXML(int a, int b)
        {
            string xmlContent = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                  <soap12:Body>
                    <Subtract xmlns=""http://tempuri.org/"">
                      <intA>{a}</intA>
                      <intB>{b}</intB>
                    </Subtract>
                  </soap12:Body>
                </soap12:Envelope>";
            string soapResponse = await PostXMLRequest(xmlContent);

            return ConvertXMLToInt(soapResponse, "SubtractResult");
        }

        public static async Task<int> MultiplyNumbersXML(int a, int b)
        {
            string xmlContent = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                  <soap12:Body>
                    <Multiply xmlns=""http://tempuri.org/"">
                      <intA>{a}</intA>
                      <intB>{b}</intB>
                    </Multiply>
                  </soap12:Body>
                </soap12:Envelope>";
            string soapResponse = await PostXMLRequest(xmlContent);

            return ConvertXMLToInt(soapResponse, "MultiplyResult"); 
        }
        public static async Task<string> PostXMLRequest(string xmlContent)
        {
            var content = new StringContent(xmlContent, Encoding.UTF8, "application/soap+xml");
            var response = await client.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public static int ConvertXMLToInt(string soapResponse, string resultType)
        {
            var doc = XDocument.Parse(soapResponse);
            XNamespace ns = "http://tempuri.org/";
            var resultEl = doc.Descendants(ns + resultType).FirstOrDefault();
            if (resultEl != null && int.TryParse(resultEl.Value, out int result) ){
                return result;
            }
            throw new Exception("Can't parse response from SOAP service");
        }
    }
}
