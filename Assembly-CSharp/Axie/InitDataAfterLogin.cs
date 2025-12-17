using System;
using Core;

namespace Axie
{
	// Token: 0x02000F8C RID: 3980
	public class InitDataAfterLogin : Job
	{
		// Token: 0x06007E54 RID: 32340 RVA: 0x0011B56E File Offset: 0x0011976E
		protected override void Execute()
		{
			Locator<DataSystem>.Instance.AddRepo(new DataStorage(typeof(PersistentData), GameServerAPI.LoginState.userID));
		}
	}
}
