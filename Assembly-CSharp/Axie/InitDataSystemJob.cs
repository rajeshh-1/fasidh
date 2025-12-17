using System;
using Core;

namespace Axie
{
	// Token: 0x02000F8D RID: 3981
	public class InitDataSystemJob : Job
	{
		// Token: 0x06007E56 RID: 32342 RVA: 0x0011B593 File Offset: 0x00119793
		protected override void Execute()
		{
			DataSystem dataSystem = new DataSystem();
			dataSystem.AddRepo(new DataStorage(typeof(SharedPersistentData), "shared"));
			Locator<DataSystem>.Set(dataSystem);
			Locator<InventorySystem>.Set(new InventorySystem());
		}
	}
}
