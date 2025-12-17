using System;
using Axie;
using AxieCore.Singleton;
using Core;

// Token: 0x02000074 RID: 116
[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
{
	"Splash"
})]
public class AfkRewardsService : UnitySingleton<AfkRewardsService>
{
	// Token: 0x0600025C RID: 604 RVA: 0x00009B64 File Offset: 0x00007D64
	protected override void InitManager()
	{
		GameServerAPI.RegisterActionResponsedEvent(new GameServerAPI.OnActionEvent(this.OnActionResponsed));
		DataSystem instance = Locator<DataSystem>.Instance;
		this.afkRewards = instance.Get<AfkRewardInfos>(null);
		AfkRewardsService.maxSeconds = 43200;
		this.Reload();
	}

	// Token: 0x0600025D RID: 605 RVA: 0x00009BA5 File Offset: 0x00007DA5
	private void OnDestroy()
	{
		if (Main.quitting)
		{
			return;
		}
		GameServerAPI.UnregisterActionResponsedEvent(new GameServerAPI.OnActionEvent(this.OnActionResponsed));
	}

	// Token: 0x0600025E RID: 606 RVA: 0x00009BC0 File Offset: 0x00007DC0
	private void OnActionResponsed(FluxAction action)
	{
		if (action.GetActionType() == FluxActions.Type.GetLastClaimAfk || action.GetActionType() == FluxActions.Type.ClaimAfkReward)
		{
			this.Reload();
		}
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00009BDC File Offset: 0x00007DDC
	private void Reload()
	{
		Axie.Runner.RunAfterSeconds(0.4f, delegate
		{
			Action<int> action = this.onRewardCountChange;
			if (action == null)
			{
				return;
			}
			action(this.GetRewardCount());
		}, null);
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00009BF6 File Offset: 0x00007DF6
	public bool IsFullReward()
	{
		return AfkRewardsService.isFeatureUnlocked() && AfkRewardsService.GetElapsedSeconds() >= (long)AfkRewardsService.maxSeconds && this.GetRewardCount() > 0;
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00009C1C File Offset: 0x00007E1C
	public int GetRewardCount()
	{
		if (!AfkRewardsService.isFeatureUnlocked())
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		long num3 = AfkRewardsService.GetElapsedSeconds();
		num3 = Math.Min(num3, (long)AfkRewardsService.maxSeconds);
		foreach (AfkRewardInfo afkRewardInfo in this.afkRewards)
		{
			if (num2 >= afkRewardInfo.minStar && num2 <= afkRewardInfo.maxStar)
			{
				int num4 = (int)Math.Floor((double)num3 / (double)afkRewardInfo.interval);
				int num5 = (int)Math.Floor(afkRewardInfo.baseValue * (double)num4);
				num += num5;
			}
		}
		return num;
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00009CC4 File Offset: 0x00007EC4
	public static long GetElapsedSeconds()
	{
		return (long)(DateTime.UtcNow - GameServerAPI.PlayerStats.lastClaimedAfk.FromUnixTimeS()).TotalSeconds;
	}

	// Token: 0x06000263 RID: 611 RVA: 0x00009CF3 File Offset: 0x00007EF3
	public static bool isFeatureUnlocked()
	{
		UserItem userItem = GameServerAPI.UserItems.Find("feature_afk_reward");
		return userItem != null && userItem.quantity > 0;
	}

	// Token: 0x0400014A RID: 330
	private static int maxSeconds;

	// Token: 0x0400014B RID: 331
	private AfkRewardInfos afkRewards;

	// Token: 0x0400014C RID: 332
	public Action<int> onRewardCountChange;
}
