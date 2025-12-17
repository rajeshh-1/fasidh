using System;
using Core;

namespace Axie
{
	// Token: 0x02000E8C RID: 3724
	public static class CardVisualReplacementInfoExt
	{
		// Token: 0x060079D3 RID: 31187 RVA: 0x0010E8EA File Offset: 0x0010CAEA
		public static CardVisualInfo GetVisualInfo(this CardInfo cardInfo, string axieType = null, int skin = 0)
		{
			return CardVisualReplacementInfoExt.GetCardVisualInfo(new CardVisualReplacementInfo.Condition(cardInfo, axieType, skin));
		}

		// Token: 0x060079D4 RID: 31188 RVA: 0x0010E8F9 File Offset: 0x0010CAF9
		public static CardVisualInfo GetVisualInfo(this CardInfo cardInfo, CardViewOptions attachment)
		{
			return CardVisualReplacementInfoExt.GetCardVisualInfo(new CardVisualReplacementInfo.Condition(cardInfo, (attachment != null) ? attachment.axieType : null, (attachment != null) ? attachment.skin : 0));
		}

		// Token: 0x060079D5 RID: 31189 RVA: 0x0010E920 File Offset: 0x0010CB20
		public static CardVisualInfo GetCardVisualInfo(CardVisualReplacementInfo.Condition condition)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			L10NSystem instance2 = Locator<L10NSystem>.Instance;
			DataList<CardVisualReplacementInfo> dataList = instance.Get<CardVisualReplacementInfos>(null);
			CardVisualReplacementInfo cardVisualReplacementInfo = null;
			foreach (CardVisualReplacementInfo cardVisualReplacementInfo2 in dataList)
			{
				if (cardVisualReplacementInfo2.IsMatch(condition))
				{
					cardVisualReplacementInfo = cardVisualReplacementInfo2;
					break;
				}
			}
			string lName = string.IsNullOrEmpty((cardVisualReplacementInfo != null) ? cardVisualReplacementInfo.overrideNameKey : null) ? condition.cardInfo.LName() : instance2.GetText(cardVisualReplacementInfo.overrideNameKey, LanguageCode.none);
			string lDesc = string.IsNullOrEmpty((cardVisualReplacementInfo != null) ? cardVisualReplacementInfo.overrideDescKey : null) ? condition.cardInfo.LDesc() : instance2.GetText(cardVisualReplacementInfo.overrideDescKey, LanguageCode.none);
			return new CardVisualInfo
			{
				lName = lName,
				lDesc = lDesc,
				spriteName = (((cardVisualReplacementInfo != null) ? cardVisualReplacementInfo.overrideCardImage : null) ?? ("card/" + condition.cardInfo.abilityId + "-00"))
			};
		}

		// Token: 0x060079D6 RID: 31190 RVA: 0x0010EA28 File Offset: 0x0010CC28
		public static bool IsMatch(this CardVisualReplacementInfo info, CardVisualReplacementInfo.Condition condition)
		{
			return condition != null && condition.cardInfo != null && (info.cardId == -1 || info.cardId == condition.cardInfo.id) && (info.axieType == null || !(info.axieType != condition.axieType)) && (info.abilityId == null || !(info.abilityId != condition.cardInfo.abilityId)) && (info.skin == -1 || info.skin == condition.skin) && (info.stage == -1 || info.stage == condition.cardInfo.stage);
		}
	}
}
