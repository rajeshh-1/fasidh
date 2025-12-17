using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Axie
{
	// Token: 0x02000E8D RID: 3725
	public static class CharmInfoExt
	{
		// Token: 0x060079D7 RID: 31191 RVA: 0x0010EAD7 File Offset: 0x0010CCD7
		public static int GetStar(this CharmInfo charmInfo)
		{
			return charmInfo.tier % 3 + 1;
		}

		// Token: 0x060079D8 RID: 31192 RVA: 0x0010EAE4 File Offset: 0x0010CCE4
		[return: TupleElementNames(new string[]
		{
			"total",
			"available",
			"equipping"
		})]
		public static ValueTuple<int, int, int> GetQuantities(this CharmInfo charmInfo)
		{
			int quantity = GameServerAPI.UserItems.GetQuantity(charmInfo.itemId);
			int num = GameServerAPI.AxieConfigs.Items.Sum((AxieConfig config) => config.CountCharm(charmInfo.itemId));
			return new ValueTuple<int, int, int>(quantity, quantity - num, num);
		}

		// Token: 0x060079D9 RID: 31193 RVA: 0x0010EB38 File Offset: 0x0010CD38
		public static string GetRarityText(this CharmInfo charmInfo)
		{
			Rarity rarity = charmInfo.Item().rarity;
			string colorHexFromRarity = GameDefines.GetColorHexFromRarity(rarity);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<color=" + colorHexFromRarity + ">");
			stringBuilder.Append(I2L.SafeGet("rarity_" + rarity.ToString().ToLower(), null, null));
			stringBuilder.Append(" ");
			int num = charmInfo.tier;
			if (num == 3)
			{
				num = 0;
			}
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append(I2L.upgrade_plus_sign);
			}
			stringBuilder.Append("</color>");
			return stringBuilder.ToString();
		}
	}
}
