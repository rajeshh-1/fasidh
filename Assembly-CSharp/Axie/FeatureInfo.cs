using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E19 RID: 3609
	public class FeatureInfo : IIdentifiable, IItemRef
	{
		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x06007909 RID: 30985 RVA: 0x0010DC10 File Offset: 0x0010BE10
		public string unlockGuide2L
		{
			get
			{
				return I2L.SafeGet("FeatureInfo/featureinfo.unlockguide." + this.itemId, this.unlockGuide, null);
			}
		}

		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x0600790A RID: 30986 RVA: 0x0010DC2E File Offset: 0x0010BE2E
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x0600790B RID: 30987 RVA: 0x0010DC2E File Offset: 0x0010BE2E
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x040033F3 RID: 13299
		public string itemId;

		// Token: 0x040033F4 RID: 13300
		public bool unlockNotify;

		// Token: 0x040033F5 RID: 13301
		public string unlockGuide;

		// Token: 0x040033F6 RID: 13302
		public const string FeatureCharm = "feature_charm";

		// Token: 0x040033F7 RID: 13303
		public const string FeatureRune = "feature_rune";

		// Token: 0x040033F8 RID: 13304
		public const string FeatureSyncAxieTutorial = "feature_sync_axie_tutorial";

		// Token: 0x040033F9 RID: 13305
		public const string FeatureMyAxie = "feature_my_axie";

		// Token: 0x040033FA RID: 13306
		public const string FeatureAFKReward = "feature_afk_reward";

		// Token: 0x040033FB RID: 13307
		public const string FeaturePvpRanked = "feature_pvp_ranked";

		// Token: 0x040033FC RID: 13308
		public const string FeatureCollection = "feature_collection";

		// Token: 0x040033FD RID: 13309
		public const string FeatureCraftingTutorial = "feature_crafting_tutorial";

		// Token: 0x040033FE RID: 13310
		public const string FeaturePvpPracticeTutorial = "feature_pvp_practice_tutorial";

		// Token: 0x040033FF RID: 13311
		public const string FeatureLunarTribute = "lunarTribute";

		// Token: 0x04003400 RID: 13312
		public const string FeatureNews = "feature_news";

		// Token: 0x04003401 RID: 13313
		public const string FeatureEvent = "feature_event";

		// Token: 0x04003402 RID: 13314
		public const string FeaturePve = "feature_pve";

		// Token: 0x04003403 RID: 13315
		public const string FeatureDailyReward = "feature_daily_rewards";

		// Token: 0x04003404 RID: 13316
		public const string FeatureInventory = "feature_inventory";

		// Token: 0x04003405 RID: 13317
		public static readonly string[] featureValues = new string[]
		{
			"feature_story_1",
			"feature_combat_tutorial",
			"feature_combat_tutorial2",
			"feature_combat_tutorial3",
			"feature_combat_tutorial4",
			"feature_battle_pause",
			"feature_setting",
			"feature_pve",
			"feature_pve_tutorial",
			"feature_mission",
			"feature_achievement",
			"feature_mailbox",
			"feature_my_axie",
			"feature_sync_axie_tutorial",
			"feature_rune",
			"feature_rune_tutorial",
			"feature_inventory",
			"feature_charm",
			"feature_charm_tutorial",
			"feature_collection",
			"feature_my_team",
			"feature_my_team_tutorial",
			"feature_afk_reward",
			"feature_afk_reward_tutorial",
			"feature_crafting",
			"feature_crafting_tutorial",
			"feature_pvp_practice",
			"feature_pvp_practice_tutorial",
			"feature_news",
			"feature_friend",
			"feature_pvp_ranked",
			"feature_chat",
			"feature_event",
			"feature_tournament",
			"feature_daily_rewards"
		};
	}
}
