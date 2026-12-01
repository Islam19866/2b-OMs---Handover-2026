using Injaz.Ordering.BusinessLayer.Dtos;
using Injaz.Ordering.Context.DatabBases;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;

namespace Injaz.Ordering.BusinessLayer.Managers 
{ 
    public class APIManger<T> where T : new()
    {
        internal string Token  { get; set; }
      
        public APIManger() 
        {

            using (SFAEntities ctx=new SFAEntities())
            {
                var token = ctx.ApplicationConfigs.FirstOrDefault(i => i.ConKey == "AuthToken");
                if (token == null)
                {

                    GetToken();
                }
                else
                {
                    Token = token.ConValue;
                }

            }

        }

        public AuthDto GetToken()
        {
            string authUrl=ConfigurationManager.AppSettings["authUrl"].ToString();
            string authusername= ConfigurationManager.AppSettings["authusername"].ToString();
            string authpassword= ConfigurationManager.AppSettings["authpassword"].ToString();
            string clientId= ConfigurationManager.AppSettings["clientId"].ToString();
            string clientSecret = ConfigurationManager.AppSettings["clientSecret"].ToString();


          
            var client = new RestClient(authUrl);
           
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("grant_type", "password");
            request.AddParameter("username", authusername);
            request.AddParameter("password", authpassword);
            request.AddParameter("scope", "api");
            request.AddParameter("client_id", clientId);
            request.AddParameter("client_secret", clientSecret);
            ServicePointManager.ServerCertificateValidationCallback +=
        (sender, certificate, chain, sslPolicyErrors) => true;
            
            //request.AddParameter("username", "Radwa");
            //request.AddParameter("password", "Azxcvb@123");
            //request.AddParameter("scope", "api");
            //request.AddParameter("client_id", "4BCDAE56-1248-5516-BD37-D3BA858422EF@2B Egypt");
            //request.AddParameter("client_secret", "1zZLEacVzjf5jFyNHfOceQ");
            IRestResponse<AuthDto> response = client.Execute<AuthDto>(request);

            using (SFAEntities ctx=new SFAEntities())
            {
                var token =ctx.ApplicationConfigs.FirstOrDefault(i => i.ConKey == "AuthToken");

                if (token ==null)
                {
                    ctx.ApplicationConfigs.Add(new ApplicationConfig()
                    {
                        ConKey = "AuthToken",
                        ConValue = response.Data.access_token
                    });
                    ctx.SaveChanges();
                }

                token.ConValue = response.Data.access_token;
                ctx.SaveChanges();

                Token= response.Data.access_token;

            }
            
            return response.Data;

        }

        public  T Post(string url,Dictionary<string,string> headers,string body)
        {
            var baseurl =ConfigurationManager.AppSettings["IntegBaseUrl"].ToString();
            var client = new RestClient(baseurl+url);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
           
            request.AddHeader("Authorization", "Bearer "+Token);
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Content-Type", "application/json");
            if (headers != null)
            {
                foreach (var item in headers)
                {
                    request.AddHeader(item.Key, item.Value);
                }
            }
            
           request.AddParameter("application/json",body , ParameterType.RequestBody);
            IRestResponse<T> response = client.Execute<T>(request);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                GetToken();
                Post(url, headers, body);
            }

            return response.Data;

        }

        public T Put(string url, Dictionary<string, string> headers, string body , string referenceNo, string userId)
        {
            var baseurl = ConfigurationManager.AppSettings["IntegBaseUrl"].ToString();
            var client = new RestClient(url);
            var request = new RestRequest(Method.PUT);
            request.AddHeader("Authorization", "Bearer " + Token);
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Content-Type", "application/json");
            if (headers != null)
            {
                foreach (var item in headers)
                {
                    request.AddHeader(item.Key, item.Value);
                }
            }

            request.AddParameter("application/json", body, ParameterType.RequestBody);
            ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback
                    (
                       delegate { return true; }
                    );

            IRestResponse<T> response = client.Execute<T>(request);


            RequestLogManager.NewRequest(new RequestLog
            {
                Reference = referenceNo,
              Request = body,
                Response = response.Content,
                Time = DateTime.Now,
                CreatedBy= userId
            });

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                GetToken();
                Put(url, headers, body, referenceNo, userId);
            }

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new Exception("StatusCode " + response.StatusCode + "  -  ErrorMessage : " + response.ErrorMessage);
            }
            return response.Data;

        }



        
        public T Get(string url, Dictionary<string, string> headers, Dictionary<string, string> parameters, string body , bool isMagento=true)
        {
            
            var baseurl = ConfigurationManager.AppSettings["IntegBaseUrl"].ToString();

            var client = new RestClient( url);
            var request = new RestRequest(Method.GET);
            if (isMagento)
            {
                var magentoToken = ConfigurationManager.AppSettings["MagentoToken"].ToString();

                if (magentoToken != null)
                     request.AddHeader("authKey", magentoToken);

            }
            else
            {
                request.AddHeader("Authorization", "Bearer " + Token);
            }
            request.AddHeader("Accept", "application/json");
                request.AddHeader("Content-Type", "application/json");
            if (headers != null)
            {
                foreach (var item in headers)
                {
                    request.AddHeader(item.Key, item.Value);
                }
            }
            if (parameters != null)
            {
                foreach (var item in parameters)
                {
                    request.AddParameter(item.Key, item.Value);
                }
            }

            if(!string.IsNullOrEmpty(body))
                request.AddParameter("application/json", body, ParameterType.RequestBody);

            IRestResponse<T> response = client.Execute<T>(request);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                GetToken();
                Get(url, headers,parameters, body);
            }
           
            return response.Data;

        }

        public IRestResponse SendRequest(string url,Method method, string body,string authData="")
        {
            var baseurl = ConfigurationManager.AppSettings["IntegBaseUrl"].ToString();
            var client = new RestClient(baseurl + url);
            var request = new RestRequest(method);

            if (string.IsNullOrEmpty(authData))
            {
                request.AddHeader("Authorization", "Bearer " + Token);
            }
            else
            {
                request.AddHeader("Authorization", "Bearer " + authData);
            }
            
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Content-Type", "application/json");
           
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse<T> response = client.Execute<T>(request);
            Console.WriteLine(response.Content);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                var authdata= GetToken();
                SendRequest(url,method, body,authdata.access_token);
            }

            return response;

        }
    }
}