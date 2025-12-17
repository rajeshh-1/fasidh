using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Core;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Pool;

namespace Axie
{
	// Token: 0x0200080D RID: 2061
	public class APILogMiddleware : IAPIMiddleware
	{
		// Token: 0x06005C43 RID: 23619 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnRequestPreBuild(APIRequest request)
		{
		}

		// Token: 0x06005C44 RID: 23620 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnRequestPreSend(APIRequest request)
		{
		}

		// Token: 0x06005C45 RID: 23621 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnRequestPostSend(APIRequest request)
		{
		}

		// Token: 0x06005C46 RID: 23622 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnRequestCompleted(APIRequest request)
		{
		}

		// Token: 0x06005C47 RID: 23623 RVA: 0x000ACB34 File Offset: 0x000AAD34
		[HideInCallstack]
		[Conditional("DebugLog")]
		private void LogRequest(APIRequest request)
		{
			this._trackAPITimes[request] = Time.realtimeSinceStartup;
			StringBuilder stringBuilder;
			using (GenericPool<StringBuilder>.Get(out stringBuilder))
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine("<color=#BBE580>[" + request.Tag + "]</color>");
				stringBuilder.AppendLine(string.Format("{0}: {1}", request.Method, request.WebRequest.url));
				stringBuilder.AppendLine(string.Format("Iteration: {0}", request.Iteration));
			}
		}

		// Token: 0x06005C48 RID: 23624 RVA: 0x000ACBE0 File Offset: 0x000AADE0
		[HideInCallstack]
		[Conditional("DebugLog")]
		private void LogResponse(APIRequest request)
		{
			float num = Time.realtimeSinceStartup - this._trackAPITimes[request];
			this._trackAPITimes.Remove(request);
			StringBuilder stringBuilder;
			using (GenericPool<StringBuilder>.Get(out stringBuilder))
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine(string.Format("<color=#f3851a>[{0}]</color> [{1:F2}s] - {2} {3}", new object[]
				{
					request.Tag,
					num,
					request.WebRequest.responseCode,
					request.WebRequest.error
				}));
				stringBuilder.AppendLine(string.Format("{0}: {1}", request.Method, request.WebRequest.url));
				stringBuilder.AppendLine(string.Format("Iteration: {0}", request.Iteration));
			}
		}

		// Token: 0x06005C49 RID: 23625 RVA: 0x000ACCCC File Offset: 0x000AAECC
		[Conditional("DebugLog")]
		private void LogRequestHeaders(APIRequest request, StringBuilder sb)
		{
			if (request.Headers.Count == 0)
			{
				return;
			}
			sb.AppendLine("--------------------------------");
			sb.AppendLine("Request Headers:");
			foreach (KeyValuePair<string, string> keyValuePair in request.Headers)
			{
				sb.AppendLine("\t" + keyValuePair.Key + ": " + keyValuePair.Value);
			}
		}

		// Token: 0x06005C4A RID: 23626 RVA: 0x000ACD64 File Offset: 0x000AAF64
		[Conditional("DebugLog")]
		private void LogResponseHeaders(APIRequest request, StringBuilder sb)
		{
			Dictionary<string, string> responseHeaders = request.WebRequest.GetResponseHeaders();
			if (responseHeaders == null || responseHeaders.Count == 0)
			{
				return;
			}
			sb.AppendLine("--------------------------------");
			sb.AppendLine("Response Headers:");
			foreach (KeyValuePair<string, string> keyValuePair in responseHeaders)
			{
				sb.AppendLine("\t" + keyValuePair.Key + ": " + keyValuePair.Value);
			}
		}

		// Token: 0x06005C4B RID: 23627 RVA: 0x000ACE00 File Offset: 0x000AB000
		[Conditional("DebugLog")]
		private void LogRequestBody(APIRequest request, StringBuilder sb)
		{
			if (request.BodyData == null)
			{
				return;
			}
			string @string = Encoding.UTF8.GetString(request.BodyData);
			if (string.IsNullOrEmpty(@string))
			{
				return;
			}
			sb.AppendLine("--------------------------------");
			sb.AppendLine("Request Body:");
			sb.AppendLine(@string);
		}

		// Token: 0x06005C4C RID: 23628 RVA: 0x000ACE50 File Offset: 0x000AB050
		[Conditional("DebugLog")]
		private void LogResponseBody(APIRequest request, StringBuilder sb)
		{
			DownloadHandler downloadHandler = request.WebRequest.downloadHandler;
			if (string.IsNullOrEmpty((downloadHandler != null) ? downloadHandler.text : null))
			{
				return;
			}
			sb.AppendLine("--------------------------------");
			string str = "Response Body: ";
			DownloadHandler downloadHandler2 = request.WebRequest.downloadHandler;
			sb.AppendLine(str + ((downloadHandler2 != null) ? downloadHandler2.text : null));
		}

		// Token: 0x06005C4D RID: 23629 RVA: 0x000ACEB0 File Offset: 0x000AB0B0
		[Conditional("DebugLog")]
		private void LogRequestDebugInfos(APIRequest request, StringBuilder sb)
		{
			if (request.Debugs.Count == 0)
			{
				return;
			}
			sb.AppendLine("--------------------------------");
			sb.AppendLine("Debug Infos:");
			foreach (KeyValuePair<string, object> keyValuePair in request.Debugs)
			{
				sb.AppendLine(string.Format("\t{0}: {1}", keyValuePair.Key, keyValuePair.Value));
			}
		}

		// Token: 0x04001D46 RID: 7494
		private Dictionary<APIRequest, float> _trackAPITimes = new Dictionary<APIRequest, float>();
	}
}
