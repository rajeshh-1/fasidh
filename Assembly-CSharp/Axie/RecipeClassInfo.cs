using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000E4E RID: 3662
	public class RecipeClassInfo : IIdentifiable
	{
		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x06007950 RID: 31056 RVA: 0x0010DFD9 File Offset: 0x0010C1D9
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x06007951 RID: 31057 RVA: 0x0010DFE4 File Offset: 0x0010C1E4
		[JsonIgnore]
		public Dictionary<AxieClass, float> all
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

		// Token: 0x040034C0 RID: 13504
		public string id;

		// Token: 0x040034C1 RID: 13505
		public float plant;

		// Token: 0x040034C2 RID: 13506
		public float aquatic;

		// Token: 0x040034C3 RID: 13507
		public float beast;

		// Token: 0x040034C4 RID: 13508
		public float bird;

		// Token: 0x040034C5 RID: 13509
		public float bug;

		// Token: 0x040034C6 RID: 13510
		public float reptile;

		// Token: 0x040034C7 RID: 13511
		public float mech;

		// Token: 0x040034C8 RID: 13512
		public float dawn;

		// Token: 0x040034C9 RID: 13513
		public float dusk;

		// Token: 0x040034CA RID: 13514
		public float neutral;
	}
}
