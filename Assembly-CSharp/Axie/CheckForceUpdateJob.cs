using System;
using System.Collections;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000F5E RID: 3934
	public class CheckForceUpdateJob : CoroutineJob
	{
		// Token: 0x06007DB2 RID: 32178 RVA: 0x0011905D File Offset: 0x0011725D
		protected override IEnumerator ExecuteCoroutine()
		{
			VersionData currentVersionData;
			for (currentVersionData = GameServerAPI.RemoteConfigData.GetCurrentVersionData(); currentVersionData == null; currentVersionData = GameServerAPI.RemoteConfigData.GetCurrentVersionData())
			{
				yield return new FetchRemoteConfigJob(true).StartAndWait();
			}
			if (!GlobalFlags.ShouldUpdateToVersion(currentVersionData.cver))
			{
				yield break;
			}
			if (GlobalFlags.ShouldUpdateToVersion(currentVersionData.rver))
			{
				if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.WindowsPlayer)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup("Notice", "A new version is available!\nPlease close the game and open Mavis Hub to update.", "OK", false, new UnityAction(Main.Quit), true);
				}
				else
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup("Notice", "New version is available", "Update now", false, new UnityAction(CheckForceUpdateJob.GoToStore), true);
				}
				yield return new Enternity();
			}
			else
			{
				bool userAction = false;
				UnitySingleton<UIManager>.instance.ShowConfirmPopup("Notice", "New version is available", false, "Update now", "Update Later", delegate(bool ok)
				{
					userAction = true;
					if (ok)
					{
						CheckForceUpdateJob.GoToStore();
					}
				}, true);
				yield return new WaitUntil(() => userAction);
			}
			yield break;
		}

		// Token: 0x06007DB3 RID: 32179 RVA: 0x00119068 File Offset: 0x00117268
		private static void GoToStore()
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				Application.OpenURL(HttpConstants.Current.store.android);
				return;
			}
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				Application.OpenURL(HttpConstants.Current.store.iOS);
				return;
			}
			Application.OpenURL(HttpConstants.Current.store.standalone);
		}

		// Token: 0x04003840 RID: 14400
		private const string sNotice = "Notice";

		// Token: 0x04003841 RID: 14401
		private const string sNewVewsionStandable = "A new version is available!\nPlease close the game and open Mavis Hub to update.";

		// Token: 0x04003842 RID: 14402
		private const string sNewVewsion = "New version is available";

		// Token: 0x04003843 RID: 14403
		private const string sOK = "OK";

		// Token: 0x04003844 RID: 14404
		private const string sUpdateNow = "Update now";

		// Token: 0x04003845 RID: 14405
		private const string sUpdateLater = "Update Later";
	}
}
