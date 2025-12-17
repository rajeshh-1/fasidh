using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D53 RID: 3411
	public class AFKRewardBadge : MonoBehaviour
	{
		// Token: 0x060075E7 RID: 30183 RVA: 0x00105B99 File Offset: 0x00103D99
		private void Awake()
		{
			AfkRewardsService instance = UnitySingleton<AfkRewardsService>.instance;
			instance.onRewardCountChange = (Action<int>)Delegate.Combine(instance.onRewardCountChange, new Action<int>(this.OnRewardCountChange));
		}

		// Token: 0x060075E8 RID: 30184 RVA: 0x00105BC1 File Offset: 0x00103DC1
		private void OnEnable()
		{
			this.ReloadRewardCount(UnitySingleton<AfkRewardsService>.instance.GetRewardCount());
		}

		// Token: 0x060075E9 RID: 30185 RVA: 0x00105BD3 File Offset: 0x00103DD3
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			AfkRewardsService instance = UnitySingleton<AfkRewardsService>.instance;
			instance.onRewardCountChange = (Action<int>)Delegate.Remove(instance.onRewardCountChange, new Action<int>(this.OnRewardCountChange));
		}

		// Token: 0x060075EA RID: 30186 RVA: 0x00105C03 File Offset: 0x00103E03
		private void OnRewardCountChange(int rewardCount)
		{
			this.ReloadRewardCount(rewardCount);
		}

		// Token: 0x060075EB RID: 30187 RVA: 0x00105C0C File Offset: 0x00103E0C
		private void ReloadRewardCount(int rewardCount)
		{
			this.UpdateFullBadges();
		}

		// Token: 0x060075EC RID: 30188 RVA: 0x00105C14 File Offset: 0x00103E14
		private void UpdateFullBadges()
		{
			bool flag = AfkRewardsService.isFeatureUnlocked();
			bool flag2 = UnitySingleton<AfkRewardsService>.instance.IsFullReward();
			foreach (GameObject gameObject in this.fullBadges)
			{
				gameObject.SafeActive(flag2 && flag);
			}
		}

		// Token: 0x0400319F RID: 12703
		public List<GameObject> fullBadges;
	}
}
