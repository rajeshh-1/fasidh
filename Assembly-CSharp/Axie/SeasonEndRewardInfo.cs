using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E5D RID: 3677
	public class SeasonEndRewardInfo : ISeasonRef, IItemPackRef
	{
		// Token: 0x17001557 RID: 5463
		// (get) Token: 0x0600796E RID: 31086 RVA: 0x0010E266 File Offset: 0x0010C466
		[JsonIgnore]
		public int SeasonId
		{
			get
			{
				return this.seasonId;
			}
		}

		// Token: 0x17001558 RID: 5464
		// (get) Token: 0x0600796F RID: 31087 RVA: 0x0010E26E File Offset: 0x0010C46E
		[JsonIgnore]
		public string ItemPackId
		{
			get
			{
				return this.reward;
			}
		}

		// Token: 0x040034F6 RID: 13558
		public string image;

		// Token: 0x040034F7 RID: 13559
		public int rankFrom;

		// Token: 0x040034F8 RID: 13560
		public int rankTo;

		// Token: 0x040034F9 RID: 13561
		public string reward;

		// Token: 0x040034FA RID: 13562
		public int seasonId;

		// Token: 0x040034FB RID: 13563
		public int milestone;

		// Token: 0x040034FC RID: 13564
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime endDate;

		// Token: 0x040034FD RID: 13565
		public SeasonRank rank;

		// Token: 0x040034FE RID: 13566
		public int tier;
	}
}
