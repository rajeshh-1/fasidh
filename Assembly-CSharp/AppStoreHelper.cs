using System;
using Axie;
using AxieCore.Singleton;
using JetBrains.Annotations;

// Token: 0x0200007D RID: 125
public class AppStoreHelper
{
	// Token: 0x06000290 RID: 656 RVA: 0x0000A290 File Offset: 0x00008490
	public static bool ShouldShowNFT([ValueProvider("Axie.TokenStandard")] string tokenStandard)
	{
		if (!HttpConstants.Current.store.enable)
		{
			return true;
		}
		if (!UnitySingleton<GameServerAPI>.InstanceExists)
		{
			return false;
		}
		if (!UnitySingleton<GameServerAPI>.instance.isBeforeLoginLoaded)
		{
			return false;
		}
		Env.Store.ConfigToken configToken = HttpConstants.Current.store.tokens.Find((Env.Store.ConfigToken r) => r.tokenStandard == tokenStandard);
		return configToken == null || configToken.canShow;
	}

	// Token: 0x06000291 RID: 657 RVA: 0x0000A300 File Offset: 0x00008500
	public static bool ShouldReceiveNFT([ValueProvider("Axie.TokenStandard")] string tokenStandard)
	{
		if (!HttpConstants.Current.store.enable)
		{
			return true;
		}
		if (!UnitySingleton<GameServerAPI>.InstanceExists)
		{
			return false;
		}
		if (!UnitySingleton<GameServerAPI>.instance.isBeforeLoginLoaded)
		{
			return false;
		}
		Env.Store.ConfigToken configToken = HttpConstants.Current.store.tokens.Find((Env.Store.ConfigToken r) => r.tokenStandard == tokenStandard);
		return configToken == null || configToken.canReceive;
	}
}
