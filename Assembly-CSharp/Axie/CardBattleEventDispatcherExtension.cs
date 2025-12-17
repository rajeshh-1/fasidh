using System;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200081F RID: 2079
	public static class CardBattleEventDispatcherExtension
	{
		// Token: 0x06005C91 RID: 23697 RVA: 0x000AE2F0 File Offset: 0x000AC4F0
		public static void RegisterCardBattleListener(this MonoBehaviour listener, CardBattleEventID eventID, Action<object> callback)
		{
			if (!Main.IsInCardBattle)
			{
				return;
			}
			UnitySingleton<CardBattleEventDispatcher>.instance.dispatcher.RegisterListener((int)eventID, callback);
		}

		// Token: 0x06005C92 RID: 23698 RVA: 0x000AE30B File Offset: 0x000AC50B
		public static void RemoveCardBattleListener(this MonoBehaviour listener, CardBattleEventID eventID, Action<object> callback)
		{
			if (!Main.IsInCardBattle)
			{
				return;
			}
			UnitySingleton<CardBattleEventDispatcher>.instance.dispatcher.RemoveListener((int)eventID, callback);
		}

		// Token: 0x06005C93 RID: 23699 RVA: 0x000AE326 File Offset: 0x000AC526
		public static void PostCardBattleEvent(this MonoBehaviour listener, CardBattleEventID eventID, object param)
		{
			if (!Main.IsInCardBattle)
			{
				return;
			}
			UnitySingleton<CardBattleEventDispatcher>.instance.dispatcher.PostEvent((int)eventID, param);
		}

		// Token: 0x06005C94 RID: 23700 RVA: 0x000AE341 File Offset: 0x000AC541
		public static void PostCardBattleEvent(this MonoBehaviour sender, CardBattleEventID eventID)
		{
			if (!Main.IsInCardBattle)
			{
				return;
			}
			UnitySingleton<CardBattleEventDispatcher>.instance.dispatcher.PostEvent((int)eventID, null);
		}
	}
}
