using System;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000E8A RID: 3722
	public static class CardInfoExt
	{
		// Token: 0x060079C6 RID: 31174 RVA: 0x0010E724 File Offset: 0x0010C924
		public static string LName(this BaseCardInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liName, LanguageCode.none);
		}

		// Token: 0x060079C7 RID: 31175 RVA: 0x0010E737 File Offset: 0x0010C937
		public static string LDesc(this BaseCardInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liDesc, LanguageCode.none);
		}

		// Token: 0x060079C8 RID: 31176 RVA: 0x0010E74A File Offset: 0x0010C94A
		public static string EngName(this BaseCardInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liName, LanguageCode.en);
		}

		// Token: 0x060079C9 RID: 31177 RVA: 0x0010E75D File Offset: 0x0010C95D
		public static string EngDesc(this BaseCardInfo info)
		{
			return Locator<L10NSystem>.Instance.GetText(info.liDesc, LanguageCode.en);
		}

		// Token: 0x060079CA RID: 31178 RVA: 0x0010E770 File Offset: 0x0010C970
		public static Sprite GetGoldenSprite(this PartType partType)
		{
			return Locator<AssetDB>.Instance.Get<Sprite>(string.Format("part/Golden_{0}", partType));
		}

		// Token: 0x060079CB RID: 31179 RVA: 0x0010E78C File Offset: 0x0010C98C
		public static Sprite GetSprite(this Part part)
		{
			string text;
			switch (part.stage)
			{
			case 0:
				text = "Bronze";
				break;
			case 1:
				text = "Silver";
				break;
			case 2:
				text = "Golden";
				break;
			default:
				text = "Golden";
				break;
			}
			string arg = text;
			return Locator<AssetDB>.Instance.Get<Sprite>(string.Format("part/{0}_{1}", arg, part.type));
		}

		// Token: 0x060079CC RID: 31180 RVA: 0x0010E7F4 File Offset: 0x0010C9F4
		public static Sprite GetSprite(this CardInfo info, CardViewOptions attachment = null)
		{
			CardVisualInfo visualInfo = info.GetVisualInfo(attachment);
			return Locator<AssetDB>.Instance.Get<Sprite>(visualInfo.spriteName);
		}

		// Token: 0x060079CD RID: 31181 RVA: 0x0010E819 File Offset: 0x0010CA19
		public static string LName(this PartType partType)
		{
			return Locator<L10NSystem>.Instance.GetText(string.Format("part.{0}", partType), LanguageCode.none);
		}

		// Token: 0x060079CE RID: 31182 RVA: 0x0010E836 File Offset: 0x0010CA36
		public static bool IsEqual(this CardInfo info, Part part)
		{
			return info.partClass == part.@class && info.partType == part.type && info.partValue == part.value && info.stage == part.stage;
		}

		// Token: 0x060079CF RID: 31183 RVA: 0x0010E872 File Offset: 0x0010CA72
		public static bool IsToolCard(this CardInfo info)
		{
			return info.Id.StartsWith("tool-");
		}

		// Token: 0x060079D0 RID: 31184 RVA: 0x0010E884 File Offset: 0x0010CA84
		public static Part ToPart(this CardInfo info)
		{
			return new Part
			{
				@class = info.partClass,
				type = info.partType,
				index = info.partValue,
				value = info.partValue,
				stage = info.stage
			};
		}

		// Token: 0x060079D1 RID: 31185 RVA: 0x0010E8D2 File Offset: 0x0010CAD2
		public static CardInfo ToCard(this Part part)
		{
			return Locators.DataSystem.Get<CardInfos>(null).Get(part.abilityStageId);
		}
	}
}
