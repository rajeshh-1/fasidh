using System;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using UIManagement;
using UnityEngine;
using UnityEngine.Networking;

namespace Axie
{
	// Token: 0x020007BE RID: 1982
	public static class APIExtensions
	{
		// Token: 0x06005B6A RID: 23402 RVA: 0x000A804C File Offset: 0x000A624C
		public static APIRequest SetBody(this APIRequest request, object obj)
		{
			string body = JsonConvert.SerializeObject(obj);
			request.SetBody(body);
			return request;
		}

		// Token: 0x06005B6B RID: 23403 RVA: 0x000A806C File Offset: 0x000A626C
		public static APIResult<T> ToResultAndHandleError<T>(this APIRequest request)
		{
			APIResult<T> apiresult = request.ToResult<T>();
			if (!request.IsSuccess)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, apiresult.error.LDesc(), true, null, true);
			}
			return apiresult;
		}

		// Token: 0x06005B6C RID: 23404 RVA: 0x000A80A8 File Offset: 0x000A62A8
		public static APIResult<T> ToResult<T>(this APIRequest request)
		{
			APIResult<T> apiresult = new APIResult<T>();
			apiresult.request = request;
			if (!request.IsSuccess)
			{
				apiresult.error = APIExtensions.GetErrorFromDownloadHandler(request.WebRequest);
				request.WebRequest.Dispose();
				return apiresult;
			}
			apiresult.parsedData = request.ParseResponse<T>();
			if (apiresult.parsedData == null)
			{
				apiresult.error = request.ParseResponse<RequestError>();
				APIResult<T> apiresult2 = apiresult;
				if (apiresult2.error == null)
				{
					apiresult2.error = new RequestError
					{
						message = "Unknown error",
						status = "ERR_UNKNOWN"
					};
				}
				apiresult.error.responseCode = request.WebRequest.responseCode;
			}
			request.WebRequest.Dispose();
			return apiresult;
		}

		// Token: 0x06005B6D RID: 23405 RVA: 0x000A815C File Offset: 0x000A635C
		private static RequestError GetErrorFromDownloadHandler(UnityWebRequest wr)
		{
			RequestError requestError = null;
			if (wr.downloadHandler != null && wr.downloadHandler.text.IsOk())
			{
				try
				{
					requestError = JsonConvert.DeserializeObject<RequestError>(wr.downloadHandler.text);
					requestError.responseCode = wr.responseCode;
				}
				catch (Exception exception)
				{
					requestError = null;
					Debug.LogException(exception);
				}
			}
			if (requestError == null)
			{
				requestError = new RequestError
				{
					responseCode = wr.responseCode,
					message = wr.error
				};
			}
			return requestError;
		}

		// Token: 0x06005B6E RID: 23406 RVA: 0x000A81E0 File Offset: 0x000A63E0
		private static RequestError GetErrorFromWebRequest(UnityWebRequest wr)
		{
			return new RequestError
			{
				responseCode = wr.responseCode,
				message = wr.error
			};
		}

		// Token: 0x06005B6F RID: 23407 RVA: 0x000A8200 File Offset: 0x000A6400
		public static T ParseResponse<T>(this APIRequest request)
		{
			try
			{
				return JsonConvert.DeserializeObject<T>(request.WebRequest.downloadHandler.text);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return default(T);
		}
	}
}
