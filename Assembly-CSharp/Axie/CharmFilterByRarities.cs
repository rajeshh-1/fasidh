using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000B93 RID: 2963
	public class CharmFilterByRarities : DataFilterRule<CharmInfo>, ICharmFilterToggle
	{
		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06006C5B RID: 27739 RVA: 0x000E4931 File Offset: 0x000E2B31
		public bool IsDirty
		{
			get
			{
				return this.rarities.Values.Any((bool value) => !value);
			}
		}

		// Token: 0x06006C5C RID: 27740 RVA: 0x000E4964 File Offset: 0x000E2B64
		public CharmFilterByRarities()
		{
			foreach (object obj in Enum.GetValues(typeof(Rarity)))
			{
				Rarity key = (Rarity)obj;
				this.rarities[key] = true;
			}
		}

		// Token: 0x06006C5D RID: 27741 RVA: 0x000E49E0 File Offset: 0x000E2BE0
		public bool IsEnable(Rarity rarity)
		{
			return this.rarities[rarity];
		}

		// Token: 0x06006C5E RID: 27742 RVA: 0x000E49EE File Offset: 0x000E2BEE
		public void SetEnable(Rarity rarity, bool value)
		{
			this.rarities[rarity] = value;
		}

		// Token: 0x06006C5F RID: 27743 RVA: 0x000E49FD File Offset: 0x000E2BFD
		public override bool IsMatch(CharmInfo info)
		{
			return this.rarities[info.Item().rarity];
		}

		// Token: 0x06006C60 RID: 27744 RVA: 0x000E4A18 File Offset: 0x000E2C18
		public void Reset()
		{
			foreach (Rarity key in this.rarities.Keys.ToList<Rarity>())
			{
				this.rarities[key] = true;
			}
		}

		// Token: 0x04002BB1 RID: 11185
		private Dictionary<Rarity, bool> rarities = new Dictionary<Rarity, bool>();
	}
}
