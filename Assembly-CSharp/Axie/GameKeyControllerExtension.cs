using System;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x02001169 RID: 4457
	public static class GameKeyControllerExtension
	{
		// Token: 0x06008601 RID: 34305 RVA: 0x00136336 File Offset: 0x00134536
		public static void RegisterGameKey(this GameKeyObserver listener)
		{
			if (Main.quitting)
			{
				return;
			}
			UnitySingleton<GameKeyController>.instance.Register(listener);
		}

		// Token: 0x06008602 RID: 34306 RVA: 0x0013634B File Offset: 0x0013454B
		public static void DeregisterGameKey(this GameKeyObserver listener)
		{
			if (Main.quitting)
			{
				return;
			}
			UnitySingleton<GameKeyController>.instance.Deregister(listener);
		}
	}
}
