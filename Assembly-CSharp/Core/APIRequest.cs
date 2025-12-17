using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Pool;

namespace Core
{
	// Token: 0x02001390 RID: 5008
	public class APIRequest : IDisposable
	{
		// Token: 0x1700188B RID: 6283
		// (get) Token: 0x06009097 RID: 37015 RVA: 0x0015AC12 File Offset: 0x00158E12
		// (set) Token: 0x06009098 RID: 37016 RVA: 0x0015AC1A File Offset: 0x00158E1A
		public string BaseUrl { get; private set; }

		// Token: 0x1700188C RID: 6284
		// (get) Token: 0x06009099 RID: 37017 RVA: 0x0015AC23 File Offset: 0x00158E23
		// (set) Token: 0x0600909A RID: 37018 RVA: 0x0015AC2B File Offset: 0x00158E2B
		public string Tag { get; set; }

		// Token: 0x1700188D RID: 6285
		// (get) Token: 0x0600909B RID: 37019 RVA: 0x0015AC34 File Offset: 0x00158E34
		// (set) Token: 0x0600909C RID: 37020 RVA: 0x0015AC3C File Offset: 0x00158E3C
		public int Iteration { get; private set; }

		// Token: 0x1700188E RID: 6286
		// (get) Token: 0x0600909D RID: 37021 RVA: 0x0015AC45 File Offset: 0x00158E45
		// (set) Token: 0x0600909E RID: 37022 RVA: 0x0015AC4D File Offset: 0x00158E4D
		public bool IsSuccess { get; private set; }

		// Token: 0x1700188F RID: 6287
		// (get) Token: 0x0600909F RID: 37023 RVA: 0x0015AC56 File Offset: 0x00158E56
		// (set) Token: 0x060090A0 RID: 37024 RVA: 0x0015AC5E File Offset: 0x00158E5E
		public byte[] BodyData { get; set; }

		// Token: 0x17001890 RID: 6288
		// (get) Token: 0x060090A1 RID: 37025 RVA: 0x0015AC67 File Offset: 0x00158E67
		// (set) Token: 0x060090A2 RID: 37026 RVA: 0x0015AC6F File Offset: 0x00158E6F
		public int[] RetryTimes { get; set; }

		// Token: 0x17001891 RID: 6289
		// (get) Token: 0x060090A3 RID: 37027 RVA: 0x0015AC78 File Offset: 0x00158E78
		// (set) Token: 0x060090A4 RID: 37028 RVA: 0x0015AC80 File Offset: 0x00158E80
		public int Timeout { get; set; }

		// Token: 0x17001892 RID: 6290
		// (get) Token: 0x060090A5 RID: 37029 RVA: 0x0015AC89 File Offset: 0x00158E89
		public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

		// Token: 0x17001893 RID: 6291
		// (get) Token: 0x060090A6 RID: 37030 RVA: 0x0015AC91 File Offset: 0x00158E91
		public Dictionary<string, string> Params { get; } = new Dictionary<string, string>();

		// Token: 0x17001894 RID: 6292
		// (get) Token: 0x060090A7 RID: 37031 RVA: 0x0015AC99 File Offset: 0x00158E99
		public Dictionary<string, object> Extras { get; } = new Dictionary<string, object>();

		// Token: 0x17001895 RID: 6293
		// (get) Token: 0x060090A8 RID: 37032 RVA: 0x0015ACA1 File Offset: 0x00158EA1
		public Dictionary<string, object> Debugs { get; } = new Dictionary<string, object>();

		// Token: 0x17001896 RID: 6294
		// (get) Token: 0x060090A9 RID: 37033 RVA: 0x0015ACA9 File Offset: 0x00158EA9
		// (set) Token: 0x060090AA RID: 37034 RVA: 0x0015ACB1 File Offset: 0x00158EB1
		public RequestMethod Method { get; set; }

		// Token: 0x17001897 RID: 6295
		// (get) Token: 0x060090AB RID: 37035 RVA: 0x0015ACBA File Offset: 0x00158EBA
		// (set) Token: 0x060090AC RID: 37036 RVA: 0x0015ACC2 File Offset: 0x00158EC2
		public UnityWebRequest WebRequest { get; private set; }

		// Token: 0x060090AD RID: 37037 RVA: 0x0015ACCB File Offset: 0x00158ECB
		public APIRequest(string baseUrl)
		{
			this.BaseUrl = baseUrl;
		}

		// Token: 0x060090AE RID: 37038 RVA: 0x0015AD06 File Offset: 0x00158F06
		public APIRequest SetMethod(RequestMethod method)
		{
			this.Method = method;
			return this;
		}

		// Token: 0x060090AF RID: 37039 RVA: 0x0015AD10 File Offset: 0x00158F10
		public APIRequest SetTag(string tag)
		{
			this.Tag = tag;
			return this;
		}

		// Token: 0x060090B0 RID: 37040 RVA: 0x0015AD1A File Offset: 0x00158F1A
		public APIRequest SetHeader(string key, string value)
		{
			this.Headers[key] = value;
			return this;
		}

		// Token: 0x060090B1 RID: 37041 RVA: 0x0015AD2A File Offset: 0x00158F2A
		public APIRequest SetParam(string key, object value)
		{
			this.Params[key] = value.ToString();
			return this;
		}

		// Token: 0x060090B2 RID: 37042 RVA: 0x0015AD3F File Offset: 0x00158F3F
		public APIRequest SetParam(string key, string value)
		{
			this.Params[key] = value;
			return this;
		}

		// Token: 0x060090B3 RID: 37043 RVA: 0x0015AD4F File Offset: 0x00158F4F
		public APIRequest SetExtra(string key, object value)
		{
			this.Extras[key] = value;
			return this;
		}

		// Token: 0x060090B4 RID: 37044 RVA: 0x0015AD5F File Offset: 0x00158F5F
		public APIRequest SetDebug(string key, object value)
		{
			this.Debugs[key] = value;
			return this;
		}

		// Token: 0x060090B5 RID: 37045 RVA: 0x0015AD6F File Offset: 0x00158F6F
		public APIRequest SetBody(string body)
		{
			this.BodyData = Encoding.UTF8.GetBytes(body);
			return this;
		}

		// Token: 0x060090B6 RID: 37046 RVA: 0x0015AD83 File Offset: 0x00158F83
		public APIRequest SetBody(byte[] body)
		{
			this.BodyData = body;
			return this;
		}

		// Token: 0x060090B7 RID: 37047 RVA: 0x0015AD8D File Offset: 0x00158F8D
		public APIRequest SetRetryTimes(int[] retryTimes)
		{
			this.RetryTimes = retryTimes;
			return this;
		}

		// Token: 0x060090B8 RID: 37048 RVA: 0x0015AD97 File Offset: 0x00158F97
		public APIRequest SetTimeout(int timeout)
		{
			this.Timeout = timeout;
			return this;
		}

		// Token: 0x060090B9 RID: 37049 RVA: 0x0015ADA1 File Offset: 0x00158FA1
		public bool HasExtraKey(string key)
		{
			return this.Extras.ContainsKey(key);
		}

		// Token: 0x060090BA RID: 37050 RVA: 0x0015ADB0 File Offset: 0x00158FB0
		public bool TryGetExtra<T>(string key, out T value)
		{
			value = default(T);
			object obj;
			if (!this.Extras.TryGetValue(key, out obj))
			{
				return false;
			}
			try
			{
				value = (T)((object)obj);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return value != null;
		}

		// Token: 0x060090BB RID: 37051 RVA: 0x0015AE0C File Offset: 0x0015900C
		public Task<APIRequest> SendAsync()
		{
			APIRequest.<SendAsync>d__66 <SendAsync>d__;
			<SendAsync>d__.<>t__builder = AsyncTaskMethodBuilder<APIRequest>.Create();
			<SendAsync>d__.<>4__this = this;
			<SendAsync>d__.<>1__state = -1;
			<SendAsync>d__.<>t__builder.Start<APIRequest.<SendAsync>d__66>(ref <SendAsync>d__);
			return <SendAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060090BC RID: 37052 RVA: 0x0015AE4F File Offset: 0x0015904F
		public void Dispose()
		{
			UnityWebRequest webRequest = this.WebRequest;
			if (webRequest == null)
			{
				return;
			}
			webRequest.Dispose();
		}

		// Token: 0x060090BD RID: 37053 RVA: 0x0015AE64 File Offset: 0x00159064
		private string BuildRequestUrl()
		{
			if (this.Params.Count == 0)
			{
				return this.BaseUrl;
			}
			StringBuilder stringBuilder;
			string result;
			using (GenericPool<StringBuilder>.Get(out stringBuilder))
			{
				stringBuilder.Clear();
				foreach (KeyValuePair<string, string> keyValuePair in this.Params)
				{
					stringBuilder.Append("&" + keyValuePair.Key + "=" + keyValuePair.Value);
				}
				stringBuilder[0] = '?';
				string baseUrl = this.BaseUrl;
				StringBuilder stringBuilder2 = stringBuilder;
				result = baseUrl + ((stringBuilder2 != null) ? stringBuilder2.ToString() : null);
			}
			return result;
		}

		// Token: 0x060090BE RID: 37054 RVA: 0x0015AF38 File Offset: 0x00159138
		private UnityWebRequest BuildRequest()
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(this.BuildRequestUrl())
			{
				method = this.Method.ToString(),
				timeout = this.Timeout
			};
			foreach (KeyValuePair<string, string> keyValuePair in this.Headers)
			{
				unityWebRequest.SetRequestHeader(keyValuePair.Key, keyValuePair.Value);
			}
			unityWebRequest.downloadHandler = new DownloadHandlerBuffer();
			unityWebRequest.disposeDownloadHandlerOnDispose = true;
			if (this.BodyData != null)
			{
				unityWebRequest.uploadHandler = new UploadHandlerRaw(this.BodyData);
				unityWebRequest.disposeUploadHandlerOnDispose = true;
			}
			return unityWebRequest;
		}

		// Token: 0x04004681 RID: 18049
		public Action<APIRequest> OnPreBuild;

		// Token: 0x04004682 RID: 18050
		public Action<APIRequest> onPreSend;

		// Token: 0x04004683 RID: 18051
		public Action<APIRequest> onPostSend;

		// Token: 0x04004684 RID: 18052
		public Action<APIRequest> onCompleted;
	}
}
