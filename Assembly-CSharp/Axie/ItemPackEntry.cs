using System;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E35 RID: 3637
	public class ItemPackEntry : IItemRef
	{
		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x0600792D RID: 31021 RVA: 0x0010DE4E File Offset: 0x0010C04E
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x0400346C RID: 13420
		[JsonProperty("iid")]
		public string itemId;

		// Token: 0x0400346D RID: 13421
		[JsonProperty("gid")]
		[DefaultValue(1)]
		public int groupId = 1;

		// Token: 0x0400346E RID: 13422
		[JsonProperty("r")]
		[DefaultValue(100)]
		public int rate = 100;

		// Token: 0x0400346F RID: 13423
		[DefaultValue(1)]
		[JsonProperty("min")]
		public int minQuantity = 1;

		// Token: 0x04003470 RID: 13424
		[DefaultValue(1)]
		[JsonProperty("max")]
		public int maxQuantity = 1;

		// Token: 0x04003471 RID: 13425
		[JsonProperty("st")]
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime startTime;

		// Token: 0x04003472 RID: 13426
		[JsonProperty("et")]
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime endTime;
	}
}
