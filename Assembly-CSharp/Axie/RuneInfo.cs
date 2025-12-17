using System;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E5B RID: 3675
	public class RuneInfo : IItemRef, ISeasonRef, IIdentifiable
	{
		// Token: 0x17001554 RID: 5460
		// (get) Token: 0x06007967 RID: 31079 RVA: 0x0010E17C File Offset: 0x0010C37C
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x06007968 RID: 31080 RVA: 0x0010E17C File Offset: 0x0010C37C
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x17001556 RID: 5462
		// (get) Token: 0x06007969 RID: 31081 RVA: 0x0010E184 File Offset: 0x0010C384
		[JsonIgnore]
		public int SeasonId
		{
			get
			{
				return this.seasonId;
			}
		}

		// Token: 0x040034EB RID: 13547
		public string itemId;

		// Token: 0x040034EC RID: 13548
		[JsonProperty("sid")]
		public int seasonId;

		// Token: 0x040034ED RID: 13549
		public AxieClass @class;

		// Token: 0x040034EE RID: 13550
		[DefaultValue(true)]
		public bool craftable = true;

		// Token: 0x040034EF RID: 13551
		[DefaultValue(true)]
		public bool disenchantable = true;

		// Token: 0x040034F0 RID: 13552
		public int hp;

		// Token: 0x040034F1 RID: 13553
		public int hpPct;

		// Token: 0x040034F2 RID: 13554
		public string upgradeRefId;

		// Token: 0x040034F3 RID: 13555
		public int tier;

		// Token: 0x040034F4 RID: 13556
		public string starImg;
	}
}
