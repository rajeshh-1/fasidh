using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000D40 RID: 3392
	public class LevelProgressionBadge : NotificationBadge
	{
		// Token: 0x06007592 RID: 30098 RVA: 0x0010537C File Offset: 0x0010357C
		protected override void OnEnable()
		{
			base.OnEnable();
			GameServerAPI.RegisterStateChangeEvent<UserLevelRewardsData>(new Action<UserLevelRewardsData, UserLevelRewardsData>(this.LevelRewardChanged));
			GameServerAPI.RegisterStateChangeEvent<ProfileData>(new Action<ProfileData, ProfileData>(this.ProfileDataChanged));
			base.CheckNotify();
		}

		// Token: 0x06007593 RID: 30099 RVA: 0x001053AC File Offset: 0x001035AC
		protected override void OnDisable()
		{
			base.OnDisable();
			GameServerAPI.UnregisterStateChangeEvent<UserLevelRewardsData>(new Action<UserLevelRewardsData, UserLevelRewardsData>(this.LevelRewardChanged));
			GameServerAPI.UnregisterStateChangeEvent<ProfileData>(new Action<ProfileData, ProfileData>(this.ProfileDataChanged));
		}

		// Token: 0x06007594 RID: 30100 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void LevelRewardChanged(UserLevelRewardsData data1, UserLevelRewardsData data2)
		{
			base.CheckNotify();
		}

		// Token: 0x06007595 RID: 30101 RVA: 0x000F06A5 File Offset: 0x000EE8A5
		private void ProfileDataChanged(ProfileData data1, ProfileData data2)
		{
			base.CheckNotify();
		}

		// Token: 0x06007596 RID: 30102 RVA: 0x001053D8 File Offset: 0x001035D8
		public override void DoCheckNotify()
		{
			int level = GameServerAPI.ProfileState.level;
			List<UserLevelReward> source = (from x in GameServerAPI.UserLevelRewards.Items
			where x.packID.IsOk() && x.level <= level
			select x).ToList<UserLevelReward>();
			base.Count = source.Count((UserLevelReward e) => !e.isClaimed);
		}
	}
}
