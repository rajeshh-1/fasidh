using System;
using System.Collections.Generic;

namespace Axie.Sandbox
{
	// Token: 0x0200133D RID: 4925
	public class StatusDefine
	{
		// Token: 0x04004520 RID: 17696
		public const string Buff = "Buff";

		// Token: 0x04004521 RID: 17697
		public const string Debuff = "Debuff";

		// Token: 0x04004522 RID: 17698
		public const string IntangibleBuff = "IntangibleBuff";

		// Token: 0x04004523 RID: 17699
		public const string Neutral = "Neutral";

		// Token: 0x04004524 RID: 17700
		public const string IntangibleDebuff = "IntangibleDebuff";

		// Token: 0x04004525 RID: 17701
		public const string Secret = "Secret";

		// Token: 0x04004526 RID: 17702
		public static readonly List<string> types = new List<string>
		{
			"Buff",
			"Debuff",
			"IntangibleBuff",
			"Neutral",
			"IntangibleDebuff",
			"Secret"
		};
	}
}
