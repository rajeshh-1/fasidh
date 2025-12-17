using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000F1F RID: 3871
	public class BattleType
	{
		// Token: 0x06007C6D RID: 31853 RVA: 0x00115DF7 File Offset: 0x00113FF7
		public static bool hasReward(string battleType)
		{
			return !BattleType.noRewardModes.Contains(battleType) && !BattleType.isTutorial(battleType);
		}

		// Token: 0x06007C6E RID: 31854 RVA: 0x00115E11 File Offset: 0x00114011
		public static bool isTutorial(string battleType)
		{
			return battleType.Contains("tutorial");
		}

		// Token: 0x06007C6F RID: 31855 RVA: 0x00115E1E File Offset: 0x0011401E
		public static bool IsPvE(string battleType)
		{
			return battleType.Equals("pve");
		}

		// Token: 0x06007C70 RID: 31856 RVA: 0x00115E2C File Offset: 0x0011402C
		public static bool isVsMachine(string battleType)
		{
			return battleType.EndsWith("pvb") || battleType.Contains("pve") || battleType.Contains("tutorial");
		}

		// Token: 0x04003749 RID: 14153
		public const string unknown = "unknown";

		// Token: 0x0400374A RID: 14154
		public const string pve = "pve";

		// Token: 0x0400374B RID: 14155
		public const string pvb = "pvb";

		// Token: 0x0400374C RID: 14156
		public const string pvp = "pvp";

		// Token: 0x0400374D RID: 14157
		public const string challenge_pvp = "challenge_pvp";

		// Token: 0x0400374E RID: 14158
		public const string tutorial_pve = "tutorial_pve";

		// Token: 0x0400374F RID: 14159
		public const string tutorial_pvp = "tutorial_pvp";

		// Token: 0x04003750 RID: 14160
		public const string tutorial_replay = "tutorial_replay";

		// Token: 0x04003751 RID: 14161
		public const string practice_pvp = "practice_pvp";

		// Token: 0x04003752 RID: 14162
		public const string practice_pvb = "practice_pvb";

		// Token: 0x04003753 RID: 14163
		public const string ranked_pvp = "ranked_pvp";

		// Token: 0x04003754 RID: 14164
		public const string ranked_pvb = "ranked_pvb";

		// Token: 0x04003755 RID: 14165
		public const string blitz_pvp = "blitz_pvp";

		// Token: 0x04003756 RID: 14166
		public const string blitz_pvb = "blitz_pvb";

		// Token: 0x04003757 RID: 14167
		public const string sandbox = "sandbox";

		// Token: 0x04003758 RID: 14168
		public const string tournament = "tournament";

		// Token: 0x04003759 RID: 14169
		public const string gauntlet = "gauntlet";

		// Token: 0x0400375A RID: 14170
		public const string haunted = "haunted";

		// Token: 0x0400375B RID: 14171
		private static readonly List<string> noRewardModes = new List<string>
		{
			"challenge_pvp",
			"sandbox"
		};
	}
}
