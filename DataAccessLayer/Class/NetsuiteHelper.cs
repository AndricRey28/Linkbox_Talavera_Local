using DomainLayer.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

using System.Web.Http;
using System.Web.Http.Results;
namespace DataAccessLayer.Class
{
    public class NetsuiteHelper
    {
        public async Task<string> GetNetSuiteData(string endpoint,string query)
        {
            // Call the API and get the response
            var response = await CallQueryServiceAsync(endpoint, query);

            var Column_Value = "";
            if (response.ResponseMessage.Contains("Query executed successfully"))
            {
                var apiResponse = JsonConvert.DeserializeObject<JsonResponseViewModel>(response.ResponseMessage);
                if (apiResponse != null)
                {

                    if (!apiResponse.Error)
                    {
                        if (apiResponse.Data?.Items != null)
                        {
                            foreach (var item in apiResponse.Data.Items)
                            {
                                // Iterate over the properties of each item using reflection
                                foreach (var property in item.GetType().GetProperties())
                                {
                                    var value = property.GetValue(item);

                                    // Check if the value is not null or empty (for string properties)
                                    if (value != null && !(value is string str && string.IsNullOrWhiteSpace(str)))
                                    {
                                        // Print the property name and its value
                                        Console.WriteLine($"{property.Name}: {value}");
                                        Column_Value = value.ToString();
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        throw new Exception(apiResponse.Message.ToString());
                    }

                }
                else
                {
                    Console.WriteLine("Failed to deserialize the response.");
                }

            }
            else
            {
                throw new Exception(response.ResponseMessage.ToString());
            }

            return Column_Value;
        }

        public async Task<Dictionary<int, string>> GetDictionaryNetSuiteData(string endpoint, string query)
        {
            var response = await CallQueryServiceAsync(endpoint, query);
            var resultDictionary = new Dictionary<int, string>();

            if (response.ResponseMessage.Contains("Query executed successfully"))
            {
                var apiResponse = JsonConvert.DeserializeObject<JsonResponseViewModel>(response.ResponseMessage);
                if (apiResponse != null)
                {
                    if (!apiResponse.Error && apiResponse.Data?.Items != null)
                    {
                        foreach (var item in apiResponse.Data.Items)
                        {
                            int id = 0;
                            string fullName = null;

                            foreach (var property in item.GetType().GetProperties())
                            {
                                var value = property.GetValue(item);

                                if (property.Name.ToLower() == "id" && value != null)
                                {
                                    id = int.Parse(value.ToString());
                                    
                                }
                                if (property.Name.ToLower() == "fullname" && value != null)
                                {
                                    fullName = value.ToString().Replace("Bank - Others :", "").Trim();
                                }
                            }

                            if (id > 0)
                            {
                                resultDictionary[id] = fullName ?? string.Empty;
                            }
                        }
                    }
                    else
                    {
                        throw new Exception(apiResponse.Message.ToString());
                    }
                }
                else
                {
                    Console.WriteLine("Failed to deserialize the response.");
                }
            }
            else
            {
                throw new Exception(response.ResponseMessage.ToString());
            }

            return resultDictionary;
        }


        public async Task<string> PostDataToNetSuite(string endpoint, string json,string module)
        {
            var (isSuccess, responseMessage) = await CallNetsuitePosting(endpoint, json, module);

            return isSuccess ? responseMessage : $"Failed to post data: {responseMessage}";
        }

        public async Task<(bool IsSuccess, string ResponseMessage)> CallQueryServiceAsync(string url, string query)
        {
            try
            {
                using (var handler = new HttpClientHandler())
                {
                    // Ignore SSL certificate validation issues (use with caution in production)
                    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

                    using (var client = new HttpClient(handler))
                    {
                        // Serialize the query into JSON
                        var jsonContent = JsonConvert.SerializeObject(query);

                        // Prepare the content for the POST request
                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                        // Send the POST request
                        var response = await client.PostAsync(url, content);
                        var responseData = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            return (false, $"Error: {response.StatusCode}, Response: {responseData}");
                        }

                        return (true, responseData);
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Exception: {ex.Message}");
            }
        }


        public async Task<(bool IsSuccess, string ResponseMessage)> CallNetsuitePosting(string url, string query,string ModuleName)
        {
            try
            {
                using (var handler = new HttpClientHandler())
                {
                    // Ignore SSL certificate validation issues (use with caution in production)
                    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

                    using (var client = new HttpClient(handler))
                    {


                        var requestData = new
                        {
                            query = query,
                            module = ModuleName

                        };

                        var jsonContent = JsonConvert.SerializeObject(requestData);

                        // Prepare the content for the POST request
                        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                        // Send the POST request
                        var response = await client.PostAsync(url, content);
                        var responseData = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            return (false, $"Error: {response.StatusCode}, Response: {responseData}");
                        }

                        return (true, responseData);
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Exception: {ex.Message}");
            }
        }
    }
}
