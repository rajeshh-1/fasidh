using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
	// Token: 0x020013EB RID: 5099
	public static class Runner
	{
		// Token: 0x06009259 RID: 37465 RVA: 0x0015E82C File Offset: 0x0015CA2C
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void InitRunner()
		{
			Runner._coroutineRunner = new GameObject("_Runner").AddComponent<Runner.CoroutineRunner>();
			Runner.CoroutineRunner coroutineRunner = Runner._coroutineRunner;
			coroutineRunner.OnUpdate = (Action)Delegate.Combine(coroutineRunner.OnUpdate, new Action(Runner.Update));
			Runner.CoroutineRunner coroutineRunner2 = Runner._coroutineRunner;
			coroutineRunner2.OnLateUpdate = (Action)Delegate.Combine(coroutineRunner2.OnLateUpdate, new Action(Runner.LateUpdate));
			Runner.CoroutineRunner coroutineRunner3 = Runner._coroutineRunner;
			coroutineRunner3.OnAppPause = (Action)Delegate.Combine(coroutineRunner3.OnAppPause, new Action(Runner.AppPause));
			Runner.CoroutineRunner coroutineRunner4 = Runner._coroutineRunner;
			coroutineRunner4.OnAppResume = (Action)Delegate.Combine(coroutineRunner4.OnAppResume, new Action(Runner.AppResume));
			Runner.CoroutineRunner coroutineRunner5 = Runner._coroutineRunner;
			coroutineRunner5.OnAppFocus = (Action<bool>)Delegate.Combine(coroutineRunner5.OnAppFocus, new Action<bool>(delegate(bool hasFofus)
			{
				Action<bool> onAppFocus = Runner.OnAppFocus;
				if (onAppFocus == null)
				{
					return;
				}
				onAppFocus(hasFofus);
			}));
			Runner._coroutineRunner.StartCoroutine(Runner.MainThreadUpdater());
			UnityEngine.Object.DontDestroyOnLoad(Runner._coroutineRunner);
		}

		// Token: 0x0600925A RID: 37466 RVA: 0x0015E938 File Offset: 0x0015CB38
		public static Coroutine StartCoroutine(IEnumerator coroutine)
		{
			return Runner._coroutineRunner.StartCoroutine(coroutine);
		}

		// Token: 0x0600925B RID: 37467 RVA: 0x0015E945 File Offset: 0x0015CB45
		public static void StopCoroutine(Coroutine coroutine)
		{
			if (coroutine != null)
			{
				Runner._coroutineRunner.StopCoroutine(coroutine);
			}
		}

		// Token: 0x0600925C RID: 37468 RVA: 0x0015E958 File Offset: 0x0015CB58
		public static void CallOnMainThread(Action func)
		{
			if (func == null)
			{
				throw new Exception("Function can not be null");
			}
			object lockCall = Runner._lockCall;
			lock (lockCall)
			{
				Runner._mainThreadActionQueue.Add(func);
			}
		}

		// Token: 0x0600925D RID: 37469 RVA: 0x0015E9AC File Offset: 0x0015CBAC
		public static void ScheduleUpdate(Action action)
		{
			Runner._updateActionQueue.Add(action);
		}

		// Token: 0x0600925E RID: 37470 RVA: 0x0015E9B9 File Offset: 0x0015CBB9
		public static void UnscheduleUpdate(Action action)
		{
			Runner._updateActionQueue.Remove(action);
		}

		// Token: 0x0600925F RID: 37471 RVA: 0x0015E9C7 File Offset: 0x0015CBC7
		public static void ScheduleLateUpdate(Action action)
		{
			Runner._lateUpdateActionQueue.Add(action);
		}

		// Token: 0x06009260 RID: 37472 RVA: 0x0015E9D4 File Offset: 0x0015CBD4
		public static void UnscheduleLateUpdate(Action action)
		{
			Runner._lateUpdateActionQueue.Remove(action);
		}

		// Token: 0x06009261 RID: 37473 RVA: 0x0015E9E2 File Offset: 0x0015CBE2
		private static IEnumerator MainThreadUpdater()
		{
			for (;;)
			{
				object lockCall = Runner._lockCall;
				lock (lockCall)
				{
					if (Runner._mainThreadActionQueue.Count > 0)
					{
						for (int i = 0; i < Runner._mainThreadActionQueue.Count; i++)
						{
							Runner._mainThreadActionQueue[i]();
						}
						Runner._mainThreadActionQueue.Clear();
					}
				}
				yield return new WaitForEndOfFrame();
			}
			yield break;
		}

		// Token: 0x06009262 RID: 37474 RVA: 0x0015E9EC File Offset: 0x0015CBEC
		private static void Update()
		{
			for (int i = 0; i < Runner._updateActionQueue.Count; i++)
			{
				Runner._updateActionQueue[i]();
			}
		}

		// Token: 0x06009263 RID: 37475 RVA: 0x0015EA20 File Offset: 0x0015CC20
		private static void LateUpdate()
		{
			for (int i = 0; i < Runner._lateUpdateActionQueue.Count; i++)
			{
				Runner._lateUpdateActionQueue[i]();
			}
		}

		// Token: 0x06009264 RID: 37476 RVA: 0x0015EA52 File Offset: 0x0015CC52
		private static void AppPause()
		{
			Action onAppPause = Runner.OnAppPause;
			if (onAppPause == null)
			{
				return;
			}
			onAppPause();
		}

		// Token: 0x06009265 RID: 37477 RVA: 0x0015EA63 File Offset: 0x0015CC63
		private static void AppResume()
		{
			Action onAppResume = Runner.OnAppResume;
			if (onAppResume == null)
			{
				return;
			}
			onAppResume();
		}

		// Token: 0x04004738 RID: 18232
		public static Action OnAppPause;

		// Token: 0x04004739 RID: 18233
		public static Action OnAppResume;

		// Token: 0x0400473A RID: 18234
		public static Action<bool> OnAppFocus;

		// Token: 0x0400473B RID: 18235
		private static Runner.CoroutineRunner _coroutineRunner;

		// Token: 0x0400473C RID: 18236
		private static List<Action> _mainThreadActionQueue = new List<Action>();

		// Token: 0x0400473D RID: 18237
		private static List<Action> _updateActionQueue = new List<Action>();

		// Token: 0x0400473E RID: 18238
		private static List<Action> _lateUpdateActionQueue = new List<Action>();

		// Token: 0x0400473F RID: 18239
		private static readonly object _lockCall = new object();

		// Token: 0x020013EC RID: 5100
		private class CoroutineRunner : MonoBehaviour
		{
			// Token: 0x06009267 RID: 37479 RVA: 0x0015EA9E File Offset: 0x0015CC9E
			private void OnApplicationPause(bool pauseStatus)
			{
				if (pauseStatus)
				{
					Action onAppPause = this.OnAppPause;
					if (onAppPause == null)
					{
						return;
					}
					onAppPause();
					return;
				}
				else
				{
					Action onAppResume = this.OnAppResume;
					if (onAppResume == null)
					{
						return;
					}
					onAppResume();
					return;
				}
			}

			// Token: 0x06009268 RID: 37480 RVA: 0x0015EAC4 File Offset: 0x0015CCC4
			private void OnApplicationFocus(bool hasFocus)
			{
				Action<bool> onAppFocus = this.OnAppFocus;
				if (onAppFocus == null)
				{
					return;
				}
				onAppFocus(hasFocus);
			}

			// Token: 0x06009269 RID: 37481 RVA: 0x0015EAD7 File Offset: 0x0015CCD7
			private void Update()
			{
				Action onUpdate = this.OnUpdate;
				if (onUpdate == null)
				{
					return;
				}
				onUpdate();
			}

			// Token: 0x0600926A RID: 37482 RVA: 0x0015EAE9 File Offset: 0x0015CCE9
			private void LateUpdate()
			{
				Action onLateUpdate = this.OnLateUpdate;
				if (onLateUpdate == null)
				{
					return;
				}
				onLateUpdate();
			}

			// Token: 0x04004740 RID: 18240
			public Action OnUpdate;

			// Token: 0x04004741 RID: 18241
			public Action OnLateUpdate;

			// Token: 0x04004742 RID: 18242
			public Action OnAppPause;

			// Token: 0x04004743 RID: 18243
			public Action OnAppResume;

			// Token: 0x04004744 RID: 18244
			public Action<bool> OnAppFocus;
		}
	}
}
