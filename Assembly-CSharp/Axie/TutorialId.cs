using System;
using System.Linq;
using System.Reflection;

namespace Axie
{
	// Token: 0x02000997 RID: 2455
	public static class TutorialId
	{
		// Token: 0x04002515 RID: 9493
		public const string tutorialCombat = "combat_tutorial";

		// Token: 0x04002516 RID: 9494
		public const string tutorialCombat2 = "combat_tutorial2";

		// Token: 0x04002517 RID: 9495
		public const string tutorialCombat3 = "combat_tutorial3";

		// Token: 0x04002518 RID: 9496
		public const string tutorialCombat4 = "combat_tutorial4";

		// Token: 0x04002519 RID: 9497
		public const string tutorialPve = "pve_tutorial";

		// Token: 0x0400251A RID: 9498
		public const string tutorialRune = "rune_tutorial";

		// Token: 0x0400251B RID: 9499
		public const string tutorialCharm = "charm_tutorial";

		// Token: 0x0400251C RID: 9500
		public const string tutorialAfkReward = "afk_reward_tutorial";

		// Token: 0x0400251D RID: 9501
		public const string tutorialTeam = "my_team_tutorial";

		// Token: 0x0400251E RID: 9502
		public const string tutorialCraft = "crafting_tutorial";

		// Token: 0x0400251F RID: 9503
		public const string tutorialPvpPractice = "pvp_practice_tutorial";

		// Token: 0x04002520 RID: 9504
		public const string tutorialSyncAxie = "sync_axie_tutorial";

		// Token: 0x04002521 RID: 9505
		public static readonly string[] tutorialIds = (from fieldInfo in typeof(TutorialId).GetFields()
		where fieldInfo.FieldType == typeof(string)
		select (string)fieldInfo.GetValue(null)).ToArray<string>();
	}
}
