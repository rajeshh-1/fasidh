using System;
using System.Collections;
using System.IO;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.Networking;

namespace Axie
{
	// Token: 0x02000F6A RID: 3946
	public class DownloadFileJob : CoroutineJob
	{
		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x06007DE3 RID: 32227 RVA: 0x0011990E File Offset: 0x00117B0E
		public bool Success
		{
			get
			{
				return this.Result != null;
			}
		}

		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x06007DE4 RID: 32228 RVA: 0x00119919 File Offset: 0x00117B19
		// (set) Token: 0x06007DE5 RID: 32229 RVA: 0x00119921 File Offset: 0x00117B21
		public byte[] Result { get; private set; }

		// Token: 0x06007DE6 RID: 32230 RVA: 0x0011992A File Offset: 0x00117B2A
		public DownloadFileJob(string url, string cachePath = null, bool retry = false)
		{
			this.downloadUrl = url;
			this.cachePath = cachePath;
			this.retry = retry;
		}

		// Token: 0x06007DE7 RID: 32231 RVA: 0x00119947 File Offset: 0x00117B47
		protected override IEnumerator ExecuteCoroutine()
		{
			WebRequest wr;
			for (;;)
			{
				wr = new WebRequest(this.downloadUrl, "GET");
				wr.downloadHandler = new DownloadHandlerBuffer();
				yield return wr.SendWebRequest();
				if (wr.responseCode == 200L)
				{
					DownloadHandler downloadHandler = wr.downloadHandler;
					if (((downloadHandler != null) ? downloadHandler.data : null) != null)
					{
						break;
					}
				}
				if (!this.retry)
				{
					goto IL_15A;
				}
				bool userAction = false;
				UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.error, I2L.load_assets_failed, false, I2L.retry, delegate(bool ok)
				{
					if (!ok)
					{
						Main.Quit();
					}
					userAction = true;
				}, true);
				yield return new WaitUntil(() => userAction);
				yield return null;
			}
			this.Result = wr.downloadHandler.data;
			if (this.cachePath.IsOk())
			{
				File.WriteAllBytes(this.cachePath, this.Result);
			}
			IL_15A:
			yield break;
		}

		// Token: 0x04003860 RID: 14432
		private string downloadUrl;

		// Token: 0x04003861 RID: 14433
		private bool retry;

		// Token: 0x04003862 RID: 14434
		private string cachePath;
	}
}
