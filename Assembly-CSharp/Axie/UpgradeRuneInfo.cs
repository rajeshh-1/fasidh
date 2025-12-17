using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E80 RID: 3712
	public class UpgradeRuneInfo : IIdentifiable, IItemPackRef
	{
		// Token: 0x1700156C RID: 5484
		// (get) Token: 0x060079AE RID: 31150 RVA: 0x0010E4D4 File Offset: 0x0010C6D4
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.upgradeFromId;
			}
		}

		// Token: 0x1700156D RID: 5485
		// (get) Token: 0x060079AF RID: 31151 RVA: 0x0010E4DC File Offset: 0x0010C6DC
		[JsonIgnore]
		public string ItemPackId
		{
			get
			{
				return this.materialRequired;
			}
		}

		// Token: 0x0400355D RID: 13661
		[CSVHeader("upgrade_id")]
		public string upgradeFromId;

		// Token: 0x0400355E RID: 13662
		public int copyRequired;

		// Token: 0x0400355F RID: 13663
		public float successRate;

		// Token: 0x04003560 RID: 13664
		public string materialRequired;

		// Token: 0x04003561 RID: 13665
		[JsonConverter(typeof(UTCDateTimeConverter))]
		public DateTime unlockAt;

		// Token: 0x04003562 RID: 13666
		[CSVHeader("rune_upgraded_id")]
		public string upgradeToId;
	}
}
