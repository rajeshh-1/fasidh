using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000BB8 RID: 3000
	public class DailyEventDataDetail
	{
		// Token: 0x04002C09 RID: 11273
		public string id;

		// Token: 0x04002C0A RID: 11274
		public long date;

		// Token: 0x04002C0B RID: 11275
		public List<UserItem> items;

		// Token: 0x04002C0C RID: 11276
		public List<UserItem> redemptionItems;

		// Token: 0x04002C0D RID: 11277
		[JsonIgnore]
		public int day;

		// Token: 0x04002C0E RID: 11278
		[JsonIgnore]
		public DailyRewardState state;
	}
}
