using System;
using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DF6 RID: 3574
	public class CharmInfo : ISeasonRef, IItemRef, IIdentifiable
	{
		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x060078B0 RID: 30896 RVA: 0x0010D65A File Offset: 0x0010B85A
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x060078B1 RID: 30897 RVA: 0x0010D65A File Offset: 0x0010B85A
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x060078B2 RID: 30898 RVA: 0x0010D662 File Offset: 0x0010B862
		[JsonIgnore]
		public int SeasonId
		{
			get
			{
				return this.seasonId;
			}
		}

		// Token: 0x0400338E RID: 13198
		public string itemId;

		// Token: 0x0400338F RID: 13199
		public int seasonId;

		// Token: 0x04003390 RID: 13200
		public AxieClass @class;

		// Token: 0x04003391 RID: 13201
		public int potentialPoint;

		// Token: 0x04003392 RID: 13202
		[DefaultValue(true)]
		public bool craftable = true;

		// Token: 0x04003393 RID: 13203
		[DefaultValue(true)]
		public bool disenchantable = true;

		// Token: 0x04003394 RID: 13204
		public int shield;

		// Token: 0x04003395 RID: 13205
		public int shieldPct;

		// Token: 0x04003396 RID: 13206
		public int damage;

		// Token: 0x04003397 RID: 13207
		public int dmgPct;

		// Token: 0x04003398 RID: 13208
		public int energy;

		// Token: 0x04003399 RID: 13209
		public int heal;

		// Token: 0x0400339A RID: 13210
		public int healPct;

		// Token: 0x0400339B RID: 13211
		public int hp;

		// Token: 0x0400339C RID: 13212
		public int hpPct;

		// Token: 0x0400339D RID: 13213
		public int tier;

		// Token: 0x0400339E RID: 13214
		public string starImg;

		// Token: 0x0400339F RID: 13215
		public int modifierStage;

		// Token: 0x040033A0 RID: 13216
		[JsonProperty("tags")]
		[CSVIgnore]
		public List<string> tags = new List<string>();
	}
}
