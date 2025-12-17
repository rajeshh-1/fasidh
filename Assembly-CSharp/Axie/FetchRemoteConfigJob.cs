using System;
using System.Collections;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F72 RID: 3954
	public class FetchRemoteConfigJob : CoroutineJob
	{
		// Token: 0x06007E04 RID: 32260 RVA: 0x00119DB6 File Offset: 0x00117FB6
		public FetchRemoteConfigJob(bool required = true)
		{
			this.required = required;
		}

		// Token: 0x06007E05 RID: 32261 RVA: 0x00119DC5 File Offset: 0x00117FC5
		protected override IEnumerator ExecuteCoroutine()
		{
			RequestFluxAction op;
			for (;;)
			{
				op = new RequestFluxAction(FluxActions.GetRemoteConfig(), false);
				yield return op;
				if (op.Result.error == null && GameServerAPI.RemoteConfigData != null)
				{
					goto IL_A8;
				}
				if (!this.required)
				{
					break;
				}
				yield return this.HandleError(op.Result);
				op = null;
			}
			yield break;
			IL_A8:
			FetchRemoteConfigJob.lastCheckRemoteConfigMS = DateTime.UtcNow.ToUnixTimeMS();
			new MergeRemoteConfigJob(op.Result.response).Start();
			yield break;
			yield break;
		}

		// Token: 0x06007E06 RID: 32262 RVA: 0x00119DD4 File Offset: 0x00117FD4
		private IEnumerator HandleError(FluxAction result)
		{
			string message = string.Empty;
			if (result.error != null)
			{
				message = I2L.fetch_remote_config_error.Replace("{msg}", result.error.errorMessage2L);
			}
			else if (GameServerAPI.RemoteConfigData == null)
			{
				message = I2L.invalid_config;
			}
			bool userAction = false;
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.error, message, false, I2L.retry, delegate(bool ok)
			{
				userAction = true;
				if (!ok)
				{
					Main.Quit();
				}
			}, true);
			yield return new WaitUntil(() => userAction);
			yield break;
		}

		// Token: 0x04003876 RID: 14454
		public static long lastCheckRemoteConfigMS;

		// Token: 0x04003877 RID: 14455
		private bool required;
	}
}
