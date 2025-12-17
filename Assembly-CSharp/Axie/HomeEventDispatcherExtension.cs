using System;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000BBD RID: 3005
	public static class HomeEventDispatcherExtension
	{
		// Token: 0x06006CED RID: 27885 RVA: 0x000E6280 File Offset: 0x000E4480
		public static void RegisterHomeListener(this MonoBehaviour listener, HomeEventID eventID, Action<object> callback)
		{
			if (!Main.IsInHome)
			{
				return;
			}
			UnitySingleton<HomeEventDispatcher>.instance.dispatcher.RegisterListener((int)eventID, callback);
		}

		// Token: 0x06006CEE RID: 27886 RVA: 0x000E629B File Offset: 0x000E449B
		public static void RemoveHomeListener(this MonoBehaviour listener, HomeEventID eventID, Action<object> callback)
		{
			if (!Main.IsInHome)
			{
				return;
			}
			UnitySingleton<HomeEventDispatcher>.instance.dispatcher.RemoveListener((int)eventID, callback);
		}

		// Token: 0x06006CEF RID: 27887 RVA: 0x000E62B6 File Offset: 0x000E44B6
		public static void PostHomeEvent(this MonoBehaviour listener, HomeEventID eventID, object param)
		{
			if (!Main.IsInHome)
			{
				return;
			}
			UnitySingleton<HomeEventDispatcher>.instance.dispatcher.PostEvent((int)eventID, param);
		}

		// Token: 0x06006CF0 RID: 27888 RVA: 0x000E62D1 File Offset: 0x000E44D1
		public static void PostHomeEvent(this MonoBehaviour sender, HomeEventID eventID)
		{
			if (!Main.IsInHome)
			{
				return;
			}
			UnitySingleton<HomeEventDispatcher>.instance.dispatcher.PostEvent((int)eventID, null);
		}
	}
}
