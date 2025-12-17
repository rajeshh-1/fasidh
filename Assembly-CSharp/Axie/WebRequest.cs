using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEngine.Networking;

namespace Axie
{
	// Token: 0x02001228 RID: 4648
	public class WebRequest : UnityWebRequest
	{
		// Token: 0x060089F7 RID: 35319 RVA: 0x0014324D File Offset: 0x0014144D
		public WebRequest(string url, string method) : base(url, method)
		{
		}

		// Token: 0x060089F8 RID: 35320 RVA: 0x00143262 File Offset: 0x00141462
		public new void SetRequestHeader(string name, string value)
		{
			this.requestHeaders.Add(name, value);
			base.SetRequestHeader(name, value);
		}

		// Token: 0x060089F9 RID: 35321 RVA: 0x0014327C File Offset: 0x0014147C
		[Conditional("DebugLog")]
		public void LogRequest(object traceTag)
		{
			WebRequest.cachedSB.Clear();
			WebRequest.cachedSB.AppendLine(string.Format("[{0}]", traceTag));
			WebRequest.cachedSB.AppendLine(base.method + ": " + base.url);
			this.LogRequestBody(WebRequest.cachedSB);
			this.LogRequestHeaders(WebRequest.cachedSB);
		}

		// Token: 0x060089FA RID: 35322 RVA: 0x001432E4 File Offset: 0x001414E4
		[Conditional("DebugLog")]
		public void LogResponse(object traceTag, bool isSuccess, long code = 0L, string error = "")
		{
			WebRequest.cachedSB.Clear();
			string arg = isSuccess ? "SUCCESS" : string.Format("FAILED: [{0}] {1}", code, error);
			WebRequest.cachedSB.AppendLine(string.Format("[{0}] {1} - {2}", traceTag, base.responseCode, arg));
			WebRequest.cachedSB.AppendLine(base.method + ": " + base.url);
			DownloadHandler downloadHandler = base.downloadHandler;
			if (((downloadHandler != null) ? downloadHandler.text : null) != null)
			{
				WebRequest.cachedSB.AppendLine("--------------------------------");
				StringBuilder stringBuilder = WebRequest.cachedSB;
				string str = "Response Body: ";
				DownloadHandler downloadHandler2 = base.downloadHandler;
				stringBuilder.AppendLine(str + ((downloadHandler2 != null) ? downloadHandler2.text : null));
			}
			this.LogRequestBody(WebRequest.cachedSB);
			this.LogRequestHeaders(WebRequest.cachedSB);
			Dictionary<string, string> responseHeaders = base.GetResponseHeaders();
			if (responseHeaders != null && responseHeaders.Count > 0)
			{
				WebRequest.cachedSB.AppendLine("--------------------------------");
				WebRequest.cachedSB.AppendLine("Response Headers:");
				foreach (KeyValuePair<string, string> keyValuePair in responseHeaders)
				{
					WebRequest.cachedSB.AppendLine("\t" + keyValuePair.Key + ": " + keyValuePair.Value);
				}
			}
			if (!isSuccess)
			{
				Log.Error("Response", WebRequest.cachedSB.ToString(), null);
			}
		}

		// Token: 0x060089FB RID: 35323 RVA: 0x0014346C File Offset: 0x0014166C
		private void LogRequestHeaders(StringBuilder sb)
		{
			if (this.requestHeaders.Count > 0)
			{
				sb.AppendLine("--------------------------------");
				sb.AppendLine("Request Headers:");
				foreach (KeyValuePair<string, string> keyValuePair in this.requestHeaders)
				{
					sb.AppendLine("\t" + keyValuePair.Key + ": " + keyValuePair.Value);
				}
			}
		}

		// Token: 0x060089FC RID: 35324 RVA: 0x00143504 File Offset: 0x00141704
		private void LogRequestBody(StringBuilder sb)
		{
			UploadHandler uploadHandler = base.uploadHandler;
			if (((uploadHandler != null) ? uploadHandler.data : null) != null)
			{
				string @string = Encoding.UTF8.GetString(base.uploadHandler.data);
				if (@string.IsOk())
				{
					sb.AppendLine("--------------------------------");
					sb.AppendLine("Request Body: " + @string);
				}
			}
		}

		// Token: 0x04004145 RID: 16709
		private Dictionary<string, string> requestHeaders = new Dictionary<string, string>();

		// Token: 0x04004146 RID: 16710
		private static StringBuilder cachedSB = new StringBuilder();
	}
}
