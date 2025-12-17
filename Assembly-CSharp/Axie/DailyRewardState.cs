using System;
using System.Runtime.Serialization;

namespace Axie
{
	// Token: 0x02000BB2 RID: 2994
	public enum DailyRewardState
	{
		// Token: 0x04002BF6 RID: 11254
		[EnumMember(Value = "claimed")]
		Claimed,
		// Token: 0x04002BF7 RID: 11255
		[EnumMember(Value = "claimable")]
		Claimable,
		// Token: 0x04002BF8 RID: 11256
		[EnumMember(Value = "unclaimable")]
		UnClaimable,
		// Token: 0x04002BF9 RID: 11257
		[EnumMember(Value = "missed")]
		Missed
	}
}
