using System;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x02001188 RID: 4488
	public static class NetworkStatusHelperExtension
	{
		// Token: 0x06008675 RID: 34421 RVA: 0x00137942 File Offset: 0x00135B42
		public static void RegisterNetworkTracker(this NetworkStatusTracker listener)
		{
			if (Main.quitting)
			{
				return;
			}
			UnitySingleton<NetworkStatusHelper>.instance.RegisterNetworkTracker(listener);
		}

		// Token: 0x06008676 RID: 34422 RVA: 0x00137957 File Offset: 0x00135B57
		public static void DeregisterNetworkTracker(this NetworkStatusTracker listener)
		{
			if (Main.quitting)
			{
				return;
			}
			UnitySingleton<NetworkStatusHelper>.instance.DeregisterNetworkTracker(listener);
		}
	}
}
