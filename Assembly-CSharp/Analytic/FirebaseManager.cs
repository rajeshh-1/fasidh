using System;
using System.Threading.Tasks;
using Firebase;
using Firebase.Crashlytics;
using Firebase.Extensions;
using UnityEngine;

namespace Analytic
{
	// Token: 0x02000194 RID: 404
	public static class FirebaseManager
	{
		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x0001E25C File Offset: 0x0001C45C
		public static bool IsInitialized
		{
			get
			{
				return FirebaseManager._app != null;
			}
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0001E266 File Offset: 0x0001C466
		static FirebaseManager()
		{
			FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(delegate(Task<DependencyStatus> task)
			{
				DependencyStatus result = task.Result;
				if (result == DependencyStatus.Available)
				{
					FirebaseManager._app = FirebaseApp.DefaultInstance;
					Crashlytics.IsCrashlyticsCollectionEnabled = true;
				}
				else
				{
					Debug.LogError(string.Format("Could not resolve all Firebase dependencies: {0}", result));
				}
				Action onInitialized = FirebaseManager.OnInitialized;
				if (onInitialized == null)
				{
					return;
				}
				onInitialized();
			});
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0001E283 File Offset: 0x0001C483
		public static void WhenInitialized(Action action)
		{
			if (FirebaseManager.IsInitialized)
			{
				if (action != null)
				{
					action();
					return;
				}
			}
			else
			{
				FirebaseManager.OnInitialized = (Action)Delegate.Combine(FirebaseManager.OnInitialized, action);
			}
		}

		// Token: 0x0400066E RID: 1646
		public static Action OnInitialized;

		// Token: 0x0400066F RID: 1647
		private static FirebaseApp _app;
	}
}
