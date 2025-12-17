using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000AFC RID: 2812
	public class AxieFilterByEquipment : DataFilterRule<AxieData>
	{
		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x060068E3 RID: 26851 RVA: 0x000D93CF File Offset: 0x000D75CF
		public override int Priority
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x060068E4 RID: 26852 RVA: 0x000D9794 File Offset: 0x000D7994
		public override bool IsMatch(AxieData item)
		{
			AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(item.Id);
			bool flag;
			if (axieConfig == null)
			{
				flag = false;
			}
			else
			{
				List<string> runes = axieConfig.runes;
				int? num = (runes != null) ? new int?(runes.Count) : null;
				int num2 = 0;
				flag = (num.GetValueOrDefault() > num2 & num != null);
			}
			bool flag2 = flag;
			if (this.hasRune && flag2)
			{
				return true;
			}
			bool flag3;
			if (axieConfig == null)
			{
				flag3 = false;
			}
			else
			{
				Dictionary<PartType, CharmPoint> charmPoints = axieConfig.charmPoints;
				int? num = (charmPoints != null) ? new int?(charmPoints.Count) : null;
				int num2 = 0;
				flag3 = (num.GetValueOrDefault() > num2 & num != null);
			}
			bool flag4 = flag3;
			return (this.hasCharm && flag4) || (this.hasNone && !flag2 && !flag4);
		}

		// Token: 0x040029C5 RID: 10693
		public bool hasRune = true;

		// Token: 0x040029C6 RID: 10694
		public bool hasCharm = true;

		// Token: 0x040029C7 RID: 10695
		public bool hasNone = true;
	}
}
