using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E04 RID: 3588
	public class CraftingItemClassInfo : IIdentifiable
	{
		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x060078C5 RID: 30917 RVA: 0x0010D6F2 File Offset: 0x0010B8F2
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x060078C6 RID: 30918 RVA: 0x0010D6FC File Offset: 0x0010B8FC
		[JsonIgnore]
		public Dictionary<AxieClass, float> allClass
		{
			get
			{
				return new Dictionary<AxieClass, float>
				{
					{
						AxieClass.Plant,
						this.plant
					},
					{
						AxieClass.Aquatic,
						this.aquatic
					},
					{
						AxieClass.Beast,
						this.beast
					},
					{
						AxieClass.Bird,
						this.bird
					},
					{
						AxieClass.Bug,
						this.bug
					},
					{
						AxieClass.Reptile,
						this.reptile
					},
					{
						AxieClass.Mech,
						this.mech
					},
					{
						AxieClass.Dawn,
						this.dawn
					},
					{
						AxieClass.Dusk,
						this.dusk
					},
					{
						AxieClass.None,
						this.neutral
					}
				};
			}
		}

		// Token: 0x040033C6 RID: 13254
		public string id;

		// Token: 0x040033C7 RID: 13255
		public float plant;

		// Token: 0x040033C8 RID: 13256
		public float aquatic;

		// Token: 0x040033C9 RID: 13257
		public float beast;

		// Token: 0x040033CA RID: 13258
		public float bird;

		// Token: 0x040033CB RID: 13259
		public float bug;

		// Token: 0x040033CC RID: 13260
		public float reptile;

		// Token: 0x040033CD RID: 13261
		public float mech;

		// Token: 0x040033CE RID: 13262
		public float dawn;

		// Token: 0x040033CF RID: 13263
		public float dusk;

		// Token: 0x040033D0 RID: 13264
		public float neutral;
	}
}
