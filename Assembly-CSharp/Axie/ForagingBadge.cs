using System;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x02000D3B RID: 3387
	public class ForagingBadge : NotificationBadge
	{
		// Token: 0x0600757D RID: 30077 RVA: 0x00105180 File Offset: 0x00103380
		protected override void OnEnable()
		{
			base.OnEnable();
			AfkRewardsService instance = UnitySingleton<AfkRewardsService>.instance;
			instance.onRewardCountChange = (Action<int>)Delegate.Combine(instance.onRewardCountChange, new Action<int>(this.OnRewardCountChange));
			base.CheckNotify();
		}

		// Token: 0x0600757E RID: 30078 RVA: 0x001051B4 File Offset: 0x001033B4
		protected override void OnDisable()
		{
			base.OnDisable();
			if (UnitySingleton<AfkRewardsService>.instance != null)
			{
				AfkRewardsService instance = UnitySingleton<AfkRewardsService>.instance;
				instance.onRewardCountChange = (Action<int>)Delegate.Remove(instance.onRewardCountChange, new Action<int>(this.OnRewardCountChange));
			}
		}

		// Token: 0x0600757F RID: 30079 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void OnRewardCountChange(int rewardCount)
		{
			base.CheckNotify();
		}

		// Token: 0x06007580 RID: 30080 RVA: 0x001051F0 File Offset: 0x001033F0
		public override void DoCheckNotify()
		{
			base.Count = (UnitySingleton<AfkRewardsService>.instance.IsFullReward() ? 1 : 0);
		}
	}
}
