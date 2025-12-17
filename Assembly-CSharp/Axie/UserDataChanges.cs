using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02001074 RID: 4212
	public class UserDataChanges
	{
		// Token: 0x04003B93 RID: 15251
		public UserDataChanges userData;

		// Token: 0x04003B94 RID: 15252
		public readonly List<UserPity> pities = new List<UserPity>();

		// Token: 0x04003B95 RID: 15253
		public readonly List<UserItem> userItems = new List<UserItem>();

		// Token: 0x04003B96 RID: 15254
		public readonly List<UserMail> userMails = new List<UserMail>();

		// Token: 0x04003B97 RID: 15255
		public readonly List<UserLevelReward> claimedLevels = new List<UserLevelReward>();

		// Token: 0x04003B98 RID: 15256
		public readonly List<UserItem> deltaCraftingItems = new List<UserItem>();

		// Token: 0x04003B99 RID: 15257
		public readonly List<UserItem> deltaCraftingLevelUpItems = new List<UserItem>();
	}
}
