using System;

namespace Axie
{
	// Token: 0x02000AFD RID: 2813
	public class AxieFilterByEquipRune : DataFilterRule<AxieData>
	{
		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x060068E6 RID: 26854 RVA: 0x000D9610 File Offset: 0x000D7810
		public override int Priority
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x060068E7 RID: 26855 RVA: 0x000D9874 File Offset: 0x000D7A74
		public override bool IsMatch(AxieData axieData)
		{
			return this.runeInfo == null || this.runeInfo.@class == AxieClass.None || axieData.@class == this.runeInfo.@class;
		}

		// Token: 0x040029C8 RID: 10696
		public RuneInfo runeInfo;
	}
}
