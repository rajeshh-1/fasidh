using System;
using Core;

namespace Axie
{
	// Token: 0x02000FB6 RID: 4022
	public class LoadUserLevelRewardsJob : Job
	{
		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x06007EC3 RID: 32451 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		protected override bool CompleteAfterExecution
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007EC4 RID: 32452 RVA: 0x0011C86A File Offset: 0x0011AA6A
		protected override void Execute()
		{
			GameServerAPI.Dispatch(FluxActions.GetUserLevelRewards(0, 100), delegate(FluxAction action)
			{
				base.Complete();
			});
		}
	}
}
