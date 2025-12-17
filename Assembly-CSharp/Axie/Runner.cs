using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Core;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace Axie
{
	// Token: 0x02001145 RID: 4421
	public static class Runner
	{
		// Token: 0x17001722 RID: 5922
		// (get) Token: 0x0600856B RID: 34155 RVA: 0x00134A0C File Offset: 0x00132C0C
		public static Runner.CoroutineRunner runner
		{
			get
			{
				if (Runner._runner == null || Runner._runner.gameObject == null)
				{
					Runner._runner = new GameObject("_Runner").AddComponent<Runner.CoroutineRunner>();
					UnityEngine.Object.DontDestroyOnLoad(Runner._runner);
				}
				return Runner._runner;
			}
		}

		// Token: 0x0600856C RID: 34156 RVA: 0x00134A5B File Offset: 0x00132C5B
		public static Coroutine StartCoroutine(IEnumerator coroutine, MonoBehaviour target = null)
		{
			if (target != null && target.gameObject.activeInHierarchy)
			{
				return target.StartCoroutine(coroutine);
			}
			return Runner.runner.StartCoroutine(coroutine);
		}

		// Token: 0x0600856D RID: 34157 RVA: 0x00134A86 File Offset: 0x00132C86
		public static void StopCoroutine(Coroutine coroutine, MonoBehaviour target = null)
		{
			if (coroutine != null)
			{
				if (target != null && target.gameObject.activeInHierarchy)
				{
					target.StopCoroutine(coroutine);
					return;
				}
				Runner.runner.StopCoroutine(coroutine);
			}
		}

		// Token: 0x0600856E RID: 34158 RVA: 0x00134AB4 File Offset: 0x00132CB4
		public static void CallOnMainThread(Action func)
		{
			if (func == null)
			{
				throw new Exception("Function can not be null");
			}
			object obj = Runner.lockCall;
			lock (obj)
			{
				Runner.functions.Enqueue(func);
			}
		}

		// Token: 0x0600856F RID: 34159 RVA: 0x00134B08 File Offset: 0x00132D08
		public static Coroutine PostRequest(string url, Dictionary<string, object> data, Action<string, UnityWebRequest> callback, MonoBehaviour target = null)
		{
			UnityWebRequest unityWebRequest;
			if (data != null)
			{
				unityWebRequest = new UnityWebRequest(url, "POST");
				string text = JsonConvert.SerializeObject(data);
				byte[] bytes = new UTF8Encoding().GetBytes(text.ToCharArray());
				unityWebRequest.uploadHandler = new UploadHandlerRaw(bytes);
			}
			else
			{
				unityWebRequest = UnityWebRequest.Post(url, "");
			}
			unityWebRequest.downloadHandler = new DownloadHandlerBuffer();
			unityWebRequest.SetRequestHeader("Content-Type", "application/json");
			return Runner.StartCoroutine(Runner.WaitRequest(url, unityWebRequest, callback), target);
		}

		// Token: 0x06008570 RID: 34160 RVA: 0x00134B80 File Offset: 0x00132D80
		public static Coroutine GetRequest(string url, Action<string, UnityWebRequest> callback, MonoBehaviour target = null)
		{
			UnityWebRequest request = UnityWebRequest.Get(Runner.NoCache(url));
			return Runner.StartCoroutine(Runner.WaitRequest(url, request, callback), target);
		}

		// Token: 0x06008571 RID: 34161 RVA: 0x00134BA7 File Offset: 0x00132DA7
		private static IEnumerator WaitRequest(string url, UnityWebRequest request, Action<string, UnityWebRequest> callback)
		{
			yield return request.SendWebRequest();
			if (callback != null)
			{
				callback(url, request);
			}
			if (request.responseCode >= 400L)
			{
				SignalHub.Emit<RequestErrorSignal>(new RequestErrorSignal
				{
					requestUrl = request.url,
					errorCode = request.responseCode,
					errorMessage = request.error
				});
			}
			yield break;
		}

		// Token: 0x06008572 RID: 34162 RVA: 0x00134BC4 File Offset: 0x00132DC4
		public static void DownloadTexture(string url, Action<string, Texture2D> callback, int tryCount = 3, MonoBehaviour target = null)
		{
			Runner.<>c__DisplayClass13_0 CS$<>8__locals1 = new Runner.<>c__DisplayClass13_0();
			CS$<>8__locals1.url = url;
			CS$<>8__locals1.callback = callback;
			CS$<>8__locals1.tryCount = tryCount;
			Runner.StartCoroutine(CS$<>8__locals1.<DownloadTexture>g__run|0(), target);
		}

		// Token: 0x06008573 RID: 34163 RVA: 0x00134BEC File Offset: 0x00132DEC
		public static void DownloadText(string url, Action<string> callback, Dictionary<string, string> headers = null, int tryCount = 3, MonoBehaviour target = null)
		{
			Runner.<>c__DisplayClass14_0 CS$<>8__locals1 = new Runner.<>c__DisplayClass14_0();
			CS$<>8__locals1.url = url;
			CS$<>8__locals1.headers = headers;
			CS$<>8__locals1.callback = callback;
			CS$<>8__locals1.tryCount = tryCount;
			Debug.LogWarning("Download text: " + CS$<>8__locals1.url);
			Runner.StartCoroutine(CS$<>8__locals1.<DownloadText>g__run|0(), target);
		}

		// Token: 0x06008574 RID: 34164 RVA: 0x00134C40 File Offset: 0x00132E40
		public static void DownloadFile(string url, Action<byte[]> callback, int tryCount = 3, MonoBehaviour target = null)
		{
			Runner.<>c__DisplayClass15_0 CS$<>8__locals1 = new Runner.<>c__DisplayClass15_0();
			CS$<>8__locals1.url = url;
			CS$<>8__locals1.callback = callback;
			CS$<>8__locals1.tryCount = tryCount;
			Debug.LogWarning("Download file: " + CS$<>8__locals1.url);
			Runner.StartCoroutine(CS$<>8__locals1.<DownloadFile>g__run|0(), target);
		}

		// Token: 0x06008575 RID: 34165 RVA: 0x00134C8C File Offset: 0x00132E8C
		private static string NoCache(string url)
		{
			if (url.Contains("?"))
			{
				return string.Format("{0}&z={1}", url, DateTime.UtcNow.ToFileTime());
			}
			return string.Format("{0}?z={1}", url, DateTime.UtcNow.ToFileTime());
		}

		// Token: 0x06008576 RID: 34166 RVA: 0x00134CE1 File Offset: 0x00132EE1
		public static Coroutine RunAfterFrames(int frame, Action action, MonoBehaviour target = null)
		{
			Runner.<>c__DisplayClass17_0 CS$<>8__locals1 = new Runner.<>c__DisplayClass17_0();
			CS$<>8__locals1.frame = frame;
			CS$<>8__locals1.action = action;
			return Runner.StartCoroutine(CS$<>8__locals1.<RunAfterFrames>g__WaitToRunActionFrame|0(), target);
		}

		// Token: 0x06008577 RID: 34167 RVA: 0x00134D01 File Offset: 0x00132F01
		public static Coroutine RunAfterSeconds(float seconds, Action action, MonoBehaviour target = null)
		{
			return Runner.StartCoroutine(Runner.WaitToRunAction(seconds, action), target);
		}

		// Token: 0x06008578 RID: 34168 RVA: 0x00134D10 File Offset: 0x00132F10
		private static IEnumerator WaitToRunAction(float seconds, Action action)
		{
			if (seconds > 0f)
			{
				yield return new WaitForSeconds(seconds);
			}
			if (action != null)
			{
				action();
			}
			yield break;
		}

		// Token: 0x06008579 RID: 34169 RVA: 0x00134D28 File Offset: 0x00132F28
		public static void RunInterval(float intervalSeconds, int times, Action<int> action, MonoBehaviour target = null)
		{
			for (int i = 0; i < times; i++)
			{
				int i1 = i;
				Runner.StartCoroutine(Runner.WaitToRunAction(intervalSeconds * (float)i, delegate
				{
					Action<int> action2 = action;
					if (action2 == null)
					{
						return;
					}
					action2(i1);
				}), target);
			}
		}

		// Token: 0x0600857A RID: 34170 RVA: 0x00134D7E File Offset: 0x00132F7E
		public static Coroutine RunAfterCheck(Func<bool> ifOk, Action thenRun, MonoBehaviour target = null, float timeout = 3.4028235E+38f, Action onTimeout = null)
		{
			Runner.<>c__DisplayClass21_0 CS$<>8__locals1 = new Runner.<>c__DisplayClass21_0();
			CS$<>8__locals1.timeout = timeout;
			CS$<>8__locals1.onTimeout = onTimeout;
			CS$<>8__locals1.ifOk = ifOk;
			CS$<>8__locals1.thenRun = thenRun;
			CS$<>8__locals1.start = Time.realtimeSinceStartup;
			return Runner.StartCoroutine(CS$<>8__locals1.<RunAfterCheck>g__WaitRunAfterCheck|0(), target);
		}

		// Token: 0x04003EA8 RID: 16040
		private static readonly int[] fibonaci = new int[]
		{
			2,
			3,
			5,
			8,
			13,
			21,
			34
		};

		// Token: 0x04003EA9 RID: 16041
		private static Runner.CoroutineRunner _runner;

		// Token: 0x04003EAA RID: 16042
		private static readonly Queue<Action> functions = new Queue<Action>();

		// Token: 0x04003EAB RID: 16043
		private static readonly object lockCall = new object();

		// Token: 0x02001146 RID: 4422
		public class CoroutineRunner : MonoBehaviour
		{
			// Token: 0x0600857C RID: 34172 RVA: 0x00134DE4 File Offset: 0x00132FE4
			private void Update()
			{
				object lockCall = Runner.lockCall;
				lock (lockCall)
				{
					while (Runner.functions.Count > 0)
					{
						Runner.functions.Dequeue()();
					}
				}
			}
		}
	}
}
