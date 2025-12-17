using System;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x02000BBC RID: 3004
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, true, "", false, new string[]
	{

	})]
	public class HomeEventDispatcher : UnitySingleton<HomeEventDispatcher>
	{
		// Token: 0x06006CEB RID: 27883 RVA: 0x000E625B File Offset: 0x000E445B
		private void OnDestroy()
		{
			CoreEventDispatcher coreEventDispatcher = this.dispatcher;
			if (coreEventDispatcher == null)
			{
				return;
			}
			coreEventDispatcher.ClearAllListener();
		}

		// Token: 0x04002C1B RID: 11291
		public readonly CoreEventDispatcher dispatcher = new CoreEventDispatcher();
	}
}
