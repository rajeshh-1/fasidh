using System;
using System.Collections.Generic;
using Core;

namespace Axie
{
	// Token: 0x02001136 RID: 4406
	public class AxieUtils
	{
		// Token: 0x0600852F RID: 34095 RVA: 0x00133AA4 File Offset: 0x00131CA4
		public static int GetMaxHp(AxieData axieData, AxieConfig axieConfig)
		{
			if (axieData == null)
			{
				return 0;
			}
			RuneInfos runeInfos = Locator<DataSystem>.Instance.Get<RuneInfos>(null);
			CharmInfos charmInfos = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
			int hp = axieData.stats.hp;
			int num = hp;
			if (axieConfig == null)
			{
				return num;
			}
			foreach (string id in axieConfig.runes)
			{
				RuneInfo runeInfo;
				if (runeInfos.TryGet(id, out runeInfo))
				{
					num += (int)((float)runeInfo.hp + (float)(hp * runeInfo.hpPct) / 100f);
				}
			}
			foreach (KeyValuePair<PartType, CharmPoint> keyValuePair in axieConfig.charmPoints)
			{
				CharmInfo charmInfo;
				if (charmInfos.TryGet(keyValuePair.Value.charm, out charmInfo))
				{
					num += (int)((float)charmInfo.hp + (float)(hp * charmInfo.hpPct) / 100f);
				}
			}
			return num;
		}

		// Token: 0x06008530 RID: 34096 RVA: 0x00133BBC File Offset: 0x00131DBC
		public static FighterHpBar.ColorRange GetHpColors(float percent)
		{
			foreach (FighterHpBar.ColorRange colorRange in AxieUtils.HP_COLORS)
			{
				if (percent <= colorRange.to && percent > colorRange.from)
				{
					return colorRange;
				}
			}
			return AxieUtils.HP_COLORS[0];
		}

		// Token: 0x04003E86 RID: 16006
		private static List<FighterHpBar.ColorRange> HP_COLORS = new List<FighterHpBar.ColorRange>
		{
			new FighterHpBar.ColorRange
			{
				to = 999f,
				from = 0.75f,
				fromColor = Utils.ColorFromHex("#00FFC2"),
				toColor = Utils.ColorFromHex("#8FFF00")
			},
			new FighterHpBar.ColorRange
			{
				to = 0.75f,
				from = 0.5f,
				fromColor = Utils.ColorFromHex("#FFB800"),
				toColor = Utils.ColorFromHex("#EBFF00")
			},
			new FighterHpBar.ColorRange
			{
				to = 0.5f,
				from = 0.25f,
				fromColor = Utils.ColorFromHex("#FF5C00"),
				toColor = Utils.ColorFromHex("#FF9900")
			},
			new FighterHpBar.ColorRange
			{
				to = 0.25f,
				from = -999f,
				fromColor = Utils.ColorFromHex("#EA0000"),
				toColor = Utils.ColorFromHex("#FF4D00")
			}
		};
	}
}
