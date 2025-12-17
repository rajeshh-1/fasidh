using System;
using System.Collections;
using System.IO;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000FAB RID: 4011
	public class LoadRemoteConfigFromLocalJob : CoroutineJob
	{
		// Token: 0x06007EA1 RID: 32417 RVA: 0x0011C3A1 File Offset: 0x0011A5A1
		public LoadRemoteConfigFromLocalJob(string filePath)
		{
			LoadRemoteConfigFromLocalJob.isLoaded = false;
			this.filePath = filePath;
		}

		// Token: 0x06007EA2 RID: 32418 RVA: 0x0011C3B6 File Offset: 0x0011A5B6
		protected override IEnumerator ExecuteCoroutine()
		{
			string text;
			for (;;)
			{
				text = File.ReadAllText(this.filePath);
				if (text != null)
				{
					break;
				}
				bool userAction = false;
				UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.error, "Could not found remote config file: " + this.filePath, false, I2L.retry, delegate(bool ok)
				{
					userAction = true;
					if (!ok)
					{
						Main.Quit();
					}
				}, true);
				yield return new WaitUntil(() => userAction);
				yield return null;
			}
			FetchRemoteConfigJob.lastCheckRemoteConfigMS = long.MaxValue;
			new MergeRemoteConfigJob(text).Start();
			LoadRemoteConfigFromLocalJob.isLoaded = true;
			yield break;
			yield break;
		}

		// Token: 0x040038EF RID: 14575
		public static bool isLoaded;

		// Token: 0x040038F0 RID: 14576
		private string filePath;
	}
}
