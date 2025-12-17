using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using Axie;
using Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine.Events;
using UnityEngine.Networking;

namespace Analytic
{
	// Token: 0x020001A1 RID: 417
	public static class AnalyticServerAPI
	{
		// Token: 0x06000AB5 RID: 2741 RVA: 0x0001EC0F File Offset: 0x0001CE0F
		public static void PostAPI(string url, AnalyticRequest data, UnityAction<Error, string> cb)
		{
			AnalyticServerAPI.Request(url, System.Net.Http.HttpMethod.Post, data, cb);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0001EC20 File Offset: 0x0001CE20
		private static void Request(string url, System.Net.Http.HttpMethod method, AnalyticRequest data, UnityAction<Error, string> callback)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(url, "POST");
			unityWebRequest.SetRequestHeader("Content-Type", "application/json");
			unityWebRequest.SetRequestHeader("Authorization", "Basic " + (HttpConstants.Current.analytic.apiKey + ":").ToBase64());
			unityWebRequest.method = method.ToString().ToUpper();
			unityWebRequest.downloadHandler = new DownloadHandlerBuffer();
			string s = JsonConvert.SerializeObject(data, AnalyticServerAPI.serializerSettings);
			byte[] bytes = new UTF8Encoding().GetBytes(s);
			unityWebRequest.uploadHandler = new UploadHandlerRaw(bytes);
			unityWebRequest.disposeDownloadHandlerOnDispose = true;
			unityWebRequest.disposeUploadHandlerOnDispose = true;
			Axie.Runner.StartCoroutine(AnalyticServerAPI.SendWebRequest(unityWebRequest, callback), null);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0001ECD6 File Offset: 0x0001CED6
		private static IEnumerator SendWebRequest(UnityWebRequest wr, UnityAction<Error, string> onComplete)
		{
			yield return wr.SendWebRequest();
			if (wr.responseCode != 200L || !string.IsNullOrEmpty(wr.error))
			{
				SignalHub.Emit<RequestErrorSignal>(new RequestErrorSignal
				{
					requestUrl = wr.url,
					errorCode = wr.responseCode,
					errorMessage = wr.error
				});
				onComplete(Error.New(wr.responseCode, wr.error), null);
				SignalHub.Emit<RequestErrorSignal>(new RequestErrorSignal
				{
					requestUrl = wr.url,
					errorCode = wr.responseCode,
					errorMessage = wr.error
				});
			}
			else
			{
				Error arg = null;
				DownloadHandler downloadHandler = wr.downloadHandler;
				onComplete(arg, (downloadHandler != null) ? downloadHandler.text : null);
			}
			wr.Dispose();
			yield break;
		}

		// Token: 0x0400068D RID: 1677
		public static readonly JsonSerializerSettings serializerSettings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore,
			Converters = new List<JsonConverter>
			{
				new StringEnumConverter()
			}
		};
	}
}
