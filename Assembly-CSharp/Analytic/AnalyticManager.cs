using System;
using System.Collections;
using System.Collections.Generic;
using Axie;
using AxieCore.Singleton;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

namespace Analytic
{
	// Token: 0x0200019B RID: 411
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{

	})]
	public class AnalyticManager : UnitySingleton<AnalyticManager>
	{
		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x0001E458 File Offset: 0x0001C658
		public string postUrl
		{
			get
			{
				return HttpConstants.Current.analytic.postUrl;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x0001E469 File Offset: 0x0001C669
		public string apiKey
		{
			get
			{
				return HttpConstants.Current.analytic.apiKey;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x0001E47A File Offset: 0x0001C67A
		public string buildVersion
		{
			get
			{
				return string.Format("{0}-{1}", Application.version, GlobalFlags.BuildNumber);
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0001E495 File Offset: 0x0001C695
		public int requestInterval
		{
			get
			{
				return HttpConstants.Current.analytic.requestInterval;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x0001E4A6 File Offset: 0x0001C6A6
		public int retryNumber
		{
			get
			{
				return HttpConstants.Current.analytic.retryNumber;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x0001E4B7 File Offset: 0x0001C6B7
		public int eventPerRequest
		{
			get
			{
				return HttpConstants.Current.analytic.eventPerRequest;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x0001E4C8 File Offset: 0x0001C6C8
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x0001E4D0 File Offset: 0x0001C6D0
		public string sessionId { get; private set; }

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x0001E4D9 File Offset: 0x0001C6D9
		// (set) Token: 0x06000A91 RID: 2705 RVA: 0x0001E4E1 File Offset: 0x0001C6E1
		public bool initialized { get; private set; }

		// Token: 0x06000A92 RID: 2706 RVA: 0x0001E4EA File Offset: 0x0001C6EA
		protected override void InitManager()
		{
			AnalyticManager.analyticListData = AnalyticListData.LoadFromDevice();
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0001E4F8 File Offset: 0x0001C6F8
		public void StartSession()
		{
			this.sessionId = Guid.NewGuid().ToString();
			this.lastRequestTime = float.MinValue;
			this.initialized = true;
			Debug.Log("AnalyticManager StartSession");
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0001E53C File Offset: 0x0001C73C
		public void AddEvent(EventTypes type, [ValueProvider("Axie.AnalyticEvents")] string eventName, [ValueProvider("Axie.AnalyticEvents")] string refEventName)
		{
			if (!this.initialized)
			{
				return;
			}
			AnalyticEvent analyticEvent = new AnalyticEvent(type, new
			{
				@event = eventName,
				@ref = refEventName
			});
			this.AddEvent(analyticEvent);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0001E568 File Offset: 0x0001C768
		public void AddEvent(EventTypes type, object data)
		{
			if (!this.initialized)
			{
				return;
			}
			AnalyticEvent analyticEvent = new AnalyticEvent(type, data);
			this.AddEvent(analyticEvent);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0001E590 File Offset: 0x0001C790
		public void AddEvent(EventTypes type, object data, [ValueProvider("Axie.AnalyticEvents")] string eventName, [ValueProvider("Axie.AnalyticEvents")] string refEventName)
		{
			if (!this.initialized)
			{
				return;
			}
			AnalyticEvent analyticEvent = new AnalyticEvent(type, data);
			analyticEvent.MergeData(new
			{
				@event = eventName,
				@ref = refEventName
			});
			this.AddEvent(analyticEvent);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0001E5C4 File Offset: 0x0001C7C4
		public void AddEvent(AnalyticEvent analyticEvent)
		{
			if (!this.initialized)
			{
				return;
			}
			analyticEvent.MergeData(AnalyticManager.GetCommonFields());
			AnalyticManager.Log(analyticEvent);
			AnalyticManager.analyticListData.listEventDatas.Add(analyticEvent);
			int maxLocalEventCount = HttpConstants.Current.analytic.maxLocalEventCount;
			int count = AnalyticManager.analyticListData.listEventDatas.Count;
			if (count > maxLocalEventCount)
			{
				int count2 = count - maxLocalEventCount;
				AnalyticManager.analyticListData.listEventDatas.RemoveRange(0, count2);
			}
			AnalyticManager.analyticListData.SaveToDevice();
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0001E640 File Offset: 0x0001C840
		private static Dictionary<string, object> GetCommonFields()
		{
			string value = "unknown";
			if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
			{
				value = "wifi_or_cable";
			}
			else if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
			{
				value = "data_network";
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"uuid",
					Guid.NewGuid().ToString()
				},
				{
					"timestamp",
					DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
				},
				{
					"user_id",
					UnitySingleton<AnalyticManager>.instance.userId
				},
				{
					"session_id",
					UnitySingleton<AnalyticManager>.instance.sessionId
				},
				{
					"build_version",
					UnitySingleton<AnalyticManager>.instance.buildVersion + "::" + HttpConstants.Current.GetInstallSource()
				},
				{
					"device_name",
					SystemInfo.deviceModel
				},
				{
					"device_id",
					SystemInfo.deviceUniqueIdentifier
				},
				{
					"platform_name",
					Application.platform.ToString()
				},
				{
					"platform_version",
					SystemInfo.operatingSystem
				},
				{
					"internet_type",
					value
				}
			};
			Dictionary<string, string> customFields = HttpConstants.Current.analytic.customFields;
			if (customFields != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in customFields)
				{
					dictionary.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			return dictionary;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0001E7C8 File Offset: 0x0001C9C8
		private static void Log(AnalyticEvent ae)
		{
			AnalyticManager.Log(string.Format("[am] {0}\n", ae.type) + JsonConvert.SerializeObject(ae, Formatting.Indented, AnalyticServerAPI.serializerSettings) + "\n");
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x000072EE File Offset: 0x000054EE
		public static void Log(string str)
		{
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0001E7FA File Offset: 0x0001C9FA
		private void Start()
		{
			base.StartCoroutine(this.CheckingTimer());
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0001E809 File Offset: 0x0001CA09
		private IEnumerator CheckingTimer()
		{
			WaitForSeconds wait = new WaitForSeconds(1f);
			for (;;)
			{
				if (this.initialized && Time.realtimeSinceStartup - this.lastRequestTime > (float)this.requestInterval)
				{
					this.lastRequestTime = Time.realtimeSinceStartup;
					this.CheckSendAnalyticRequest();
				}
				yield return wait;
			}
			yield break;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0001E818 File Offset: 0x0001CA18
		private void CheckSendAnalyticRequest()
		{
			if (AnalyticManager.analyticListData == null || AnalyticManager.analyticListData.listEventDatas.Count == 0)
			{
				return;
			}
			this.DoRequest(null);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x0001E83C File Offset: 0x0001CA3C
		private void DoRequest(AnalyticRequest analyticRequest = null)
		{
			AnalyticManager.<>c__DisplayClass36_0 CS$<>8__locals1 = new AnalyticManager.<>c__DisplayClass36_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.analyticRequest = analyticRequest;
			if (!this.initialized)
			{
				return;
			}
			if (CS$<>8__locals1.analyticRequest == null)
			{
				CS$<>8__locals1.analyticRequest = CS$<>8__locals1.<DoRequest>g__newRequest|1();
			}
			if (CS$<>8__locals1.analyticRequest == null)
			{
				return;
			}
			AnalyticServerAPI.PostAPI(this.postUrl, CS$<>8__locals1.analyticRequest, delegate(Error err, string data)
			{
				if (err == null && !string.IsNullOrEmpty(data))
				{
					base.<DoRequest>g__finish|2(CS$<>8__locals1.analyticRequest);
					return;
				}
				int num = 0;
				if (CS$<>8__locals1.<>4__this.dictRetryRequests.ContainsKey(CS$<>8__locals1.analyticRequest))
				{
					num = CS$<>8__locals1.<>4__this.dictRetryRequests[CS$<>8__locals1.analyticRequest];
				}
				num++;
				if (num < CS$<>8__locals1.<>4__this.retryNumber)
				{
					CS$<>8__locals1.<>4__this.dictRetryRequests[CS$<>8__locals1.analyticRequest] = num;
					CS$<>8__locals1.<>4__this.StartCoroutine(CS$<>8__locals1.<>4__this.RequestAfter(CS$<>8__locals1.analyticRequest, Mathf.Pow(2f, (float)num)));
					return;
				}
				base.<DoRequest>g__finish|2(CS$<>8__locals1.analyticRequest);
			});
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x0001E8A0 File Offset: 0x0001CAA0
		private IEnumerator RequestAfter(AnalyticRequest analyticRequest, float seconds)
		{
			yield return new WaitForSeconds(seconds);
			this.DoRequest(analyticRequest);
			yield break;
		}

		// Token: 0x0400067B RID: 1659
		public string userId;

		// Token: 0x0400067E RID: 1662
		private static AnalyticListData analyticListData = new AnalyticListData(AnalyticListData.analyticListData);

		// Token: 0x0400067F RID: 1663
		private float lastRequestTime;

		// Token: 0x04000680 RID: 1664
		private readonly Dictionary<AnalyticRequest, int> dictRetryRequests = new Dictionary<AnalyticRequest, int>();
	}
}
