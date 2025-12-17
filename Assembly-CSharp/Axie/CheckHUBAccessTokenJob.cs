using System;
using System.Collections;
using System.Linq;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F61 RID: 3937
	public class CheckHUBAccessTokenJob : CoroutineJob
	{
		// Token: 0x06007DBE RID: 32190 RVA: 0x00119268 File Offset: 0x00117468
		protected override IEnumerator ExecuteCoroutine()
		{
			if (!CheckHUBAccessTokenJob.firstLaunch)
			{
				yield break;
			}
			CheckHUBAccessTokenJob.firstLaunch = false;
			if (!HttpConstants.Current.common.checkHubTokens || Application.isEditor)
			{
				yield break;
			}
			string overrideAccessToken = Utils.GetArg("token");
			string overrideRefreshToken = Utils.GetArg("refresh");
			if (overrideAccessToken.IsOk() && !overrideRefreshToken.IsOk())
			{
				string prefix = "-refresh";
				string text = Environment.GetCommandLineArgs().FirstOrDefault((string arg) => arg.StartsWith(prefix));
				if (text.IsOk())
				{
					overrideRefreshToken = text.Substring(prefix.Length);
				}
			}
			if (!overrideAccessToken.IsOk())
			{
				yield break;
			}
			UnitySingleton<UIManager>.instance.ShowLoading("hub_token", -1f, null);
			RequestFluxAction op = new RequestFluxAction(FluxActions.VerifyAccessToken(overrideAccessToken), false);
			yield return op;
			if (op.Result.error == null)
			{
				yield return new RequestFluxAction(FluxActions.OverrideTokens(overrideAccessToken, overrideRefreshToken), false);
				yield return new RequestFluxAction(FluxActions.GetMyProfile(), false);
			}
			UnitySingleton<UIManager>.instance.HideLoading("hub_token");
			yield break;
		}

		// Token: 0x04003849 RID: 14409
		private static bool firstLaunch = true;
	}
}
