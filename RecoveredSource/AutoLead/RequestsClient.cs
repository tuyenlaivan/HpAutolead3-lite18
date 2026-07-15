using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using RestSharp;

namespace AutoLead;

public class RequestsClient
{
	private readonly string _baseUrl;

	private readonly string _proxy;

	private readonly CookieContainer _cookieContainer;

	private readonly HttpClientHandler _handler;

	public RequestsClient(string baseUrl, string proxy = null, string credentials = null)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		_baseUrl = baseUrl;
		_proxy = proxy;
		_cookieContainer = new CookieContainer();
		WebProxy webProxy = new WebProxy();
		if (!string.IsNullOrEmpty(proxy))
		{
			webProxy = new WebProxy(proxy);
			if (!string.IsNullOrEmpty(credentials))
			{
				webProxy.Credentials = new NetworkCredential(credentials.Split(':')[0], credentials.Split(':')[1]);
			}
		}
		_handler = new HttpClientHandler
		{
			CookieContainer = _cookieContainer,
			UseCookies = true,
			UseProxy = !string.IsNullOrEmpty(proxy),
			Proxy = ((!string.IsNullOrEmpty(proxy)) ? webProxy : null)
		};
	}

	public RestResponse Post(string endpoint, Dictionary<string, string> queryParams = null, Dictionary<string, string> headers = null, string cookies = null, object jsonBody = null, int retries = 3)
	{
		string text = ((queryParams != null) ? ("?" + string.Join("&", from p in queryParams
			where !string.IsNullOrEmpty(p.Value)
			select p.Key + "=" + Uri.EscapeDataString(p.Value))) : "");
		RestClient restClient = new RestClient(new RestClientOptions(_baseUrl)
		{
			ConfigureMessageHandler = (HttpMessageHandler _) => (HttpMessageHandler)(object)_handler
		});
		RestRequest request = new RestRequest(endpoint + text, Method.Post);
		if (headers != null)
		{
			foreach (KeyValuePair<string, string> header in headers)
			{
				request.AddHeader(header.Key, header.Value);
			}
		}
		if (!string.IsNullOrEmpty(cookies))
		{
			string[] array = cookies.Split(';');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				string[] array3 = text2.Split(new char[1] { '=' }, 2);
				if (array3.Length == 2)
				{
					string name = array3[0].Trim();
					string value = array3[1].Trim();
					_cookieContainer.Add(new Uri(_baseUrl), new Cookie(name, value));
					request.AddCookie(name, value, "/", new Uri(_baseUrl).Host);
				}
			}
		}
		if (jsonBody != null)
		{
			request.AddJsonBody(jsonBody);
		}
		for (int num2 = 0; num2 < retries; num2++)
		{
			try
			{
				RestResponse result = restClient.ExecuteAsync(request).GetAwaiter().GetResult();
				if (result.IsSuccessful)
				{
					return result;
				}
				Console.WriteLine($"❗\ufe0f Attempt {num2 + 1} failed: {result.StatusCode}");
			}
			catch (Exception ex)
			{
				Console.WriteLine($"❌ Attempt {num2 + 1} exception: {ex.Message}");
			}
			Thread.Sleep(2000);
		}
		return new RestResponse
		{
			StatusCode = HttpStatusCode.RequestTimeout,
			Content = "Max retries exceeded."
		};
	}
}
