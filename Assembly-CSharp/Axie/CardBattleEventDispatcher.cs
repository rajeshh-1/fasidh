using System;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x0200081E RID: 2078
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, true, "", false, new string[]
	{

	})]
	public class CardBattleEventDispatcher : UnitySingleton<CardBattleEventDispatcher>
	{
		// Token: 0x06005C8F RID: 23695 RVA: 0x000AE2CB File Offset: 0x000AC4CB
		private void OnDestroy()
		{
			CoreEventDispatcher coreEventDispatcher = this.dispatcher;
			if (coreEventDispatcher == null)
			{
				return;
			}
			coreEventDispatcher.ClearAllListener();
		}

		// Token: 0x04001D91 RID: 7569
		public readonly CoreEventDispatcher dispatcher = new CoreEventDispatcher();
	}
}
