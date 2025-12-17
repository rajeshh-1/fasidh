using System;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F87 RID: 3975
	public class InitAPIService : Job
	{
		// Token: 0x17001651 RID: 5713
		// (get) Token: 0x06007E45 RID: 32325 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06007E46 RID: 32326 RVA: 0x0011B3BC File Offset: 0x001195BC
		protected override void Execute()
		{
			APIGlobalSettingsMiddleware apiglobalSettingsMiddleware = new APIGlobalSettingsMiddleware();
			apiglobalSettingsMiddleware.SetHeader("Content-Type", "application/json");
			apiglobalSettingsMiddleware.SetHeader("x-origins-version", Application.version);
			GameAPIService gameAPIService = new GameAPIService(HttpConstants.Current.originApi);
			gameAPIService.AddMiddleware(apiglobalSettingsMiddleware);
			APIAuthMiddleware apiauthMiddleware = new APIAuthMiddleware();
			apiauthMiddleware.funcAccessToken = (() => GameServerAPI.LoginState.accessToken);
			gameAPIService.AddMiddleware(apiauthMiddleware);
			gameAPIService.AutoFillMyUserId = (() => GameServerAPI.LoginState.userID);
			Locator<GameAPIService>.Set(gameAPIService);
		}
	}
}
