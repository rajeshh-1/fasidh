using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Core;

namespace Axie
{
	// Token: 0x02000E86 RID: 3718
	public static class BlessingInfoExt
	{
		// Token: 0x060079B9 RID: 31161 RVA: 0x0010E56C File Offset: 0x0010C76C
		public static bool IsValid(this BlessingInfo info)
		{
			return info.startDate <= DateTime.UtcNow.ToUnixTimeS() && info.endDate > DateTime.UtcNow.ToUnixTimeS();
		}

		// Token: 0x060079BA RID: 31162 RVA: 0x0010E594 File Offset: 0x0010C794
		[return: TupleElementNames(new string[]
		{
			"potion",
			"item"
		})]
		public static List<ValueTuple<PotionInfo, ItemInfo>> GetBoosters(this BlessingInfo info)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			IEnumerable<PotionInfo> source = instance.Get<PotionInfos>(null);
			ItemInfos items = instance.Get<ItemInfos>(null);
			return (from x in (from x in source
			where x.id.StartsWith("booster_") && x.gain == info.blessingId
			select x).Select(delegate(PotionInfo x)
			{
				ItemInfo item = items.Get(x.id);
				return new ValueTuple<PotionInfo, ItemInfo>(x, item);
			})
			where x.Item2 != null
			select x).ToList<ValueTuple<PotionInfo, ItemInfo>>();
		}

		// Token: 0x060079BB RID: 31163 RVA: 0x0010E613 File Offset: 0x0010C813
		public static string LName(this IBlessingRef id)
		{
			return Locator<L10NSystem>.Instance.GetText("Blessing/" + id.BlessingId + ".name", LanguageCode.none);
		}

		// Token: 0x060079BC RID: 31164 RVA: 0x0010E635 File Offset: 0x0010C835
		public static string LDesc(this IBlessingRef id)
		{
			return Locator<L10NSystem>.Instance.GetText("Blessing/" + id.BlessingId + ".desc", LanguageCode.none);
		}

		// Token: 0x060079BD RID: 31165 RVA: 0x0010E657 File Offset: 0x0010C857
		public static string LLink(this IBlessingRef id)
		{
			return Locator<L10NSystem>.Instance.GetText("Blessing/" + id.BlessingId + ".link", LanguageCode.none);
		}

		// Token: 0x060079BE RID: 31166 RVA: 0x0010E679 File Offset: 0x0010C879
		public static string TooltipKey(this IBlessingRef id)
		{
			return "Blessing/" + id.BlessingId + ".tooltip";
		}
	}
}
