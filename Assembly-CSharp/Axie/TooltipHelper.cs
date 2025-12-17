using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x020010A2 RID: 4258
	public static class TooltipHelper
	{
		// Token: 0x060082D3 RID: 33491 RVA: 0x0012BF24 File Offset: 0x0012A124
		public static List<CardInfo> CardsFromCard(CommonCard card)
		{
			List<CardInfo> list = new List<CardInfo>();
			if (card == null || card.cardInfo == null)
			{
				return list;
			}
			list.AddRange(TooltipHelper.CardsFromITooltip(card.cardInfo));
			if (card.CharmInfo != null)
			{
				list.AddRange(TooltipHelper.CardsFromITooltip(card.CharmInfo.Item()));
			}
			return list.Distinct<CardInfo>().ToList<CardInfo>();
		}

		// Token: 0x060082D4 RID: 33492 RVA: 0x0012BF84 File Offset: 0x0012A184
		public static List<CardInfo> CardsFromCard(CardView cardView)
		{
			List<CardInfo> list = new List<CardInfo>();
			if (cardView == null || cardView.CardInfo == null)
			{
				return list;
			}
			list.AddRange(TooltipHelper.CardsFromITooltip(cardView.CardInfo));
			if (cardView.CharmInfo != null)
			{
				list.AddRange(TooltipHelper.CardsFromITooltip(cardView.CharmInfo.Item()));
			}
			return list.Distinct<CardInfo>().ToList<CardInfo>();
		}

		// Token: 0x060082D5 RID: 33493 RVA: 0x0012BFE4 File Offset: 0x0012A1E4
		public static List<CardInfo> CardsFromITooltip(ITooltip info, HashSet<string> addedValues = null)
		{
			if (addedValues == null)
			{
				addedValues = new HashSet<string>();
			}
			return new List<CardInfo>();
		}

		// Token: 0x060082D6 RID: 33494 RVA: 0x0012BFF8 File Offset: 0x0012A1F8
		public static List<CardInfo> CardsFromITooltip(TooltipRefInfo info)
		{
			List<CardInfo> list = new List<CardInfo>();
			DataSystem instance = Locator<DataSystem>.Instance;
			CardInfos cardInfos = instance.Get<CardInfos>(null);
			foreach (string id in info.refOtherCards)
			{
				CardInfo cardInfo = cardInfos.Get(id);
				if (cardInfo != null)
				{
					list.Add(cardInfo);
				}
			}
			ToolCardInfos toolCardInfos = instance.Get<ToolCardInfos>(null);
			foreach (string id2 in info.refToolCards)
			{
				ToolCardInfo toolCardInfo = toolCardInfos.Get(id2);
				if (toolCardInfo != null)
				{
					list.Add(toolCardInfo);
				}
			}
			return list;
		}

		// Token: 0x060082D7 RID: 33495 RVA: 0x0012C0CC File Offset: 0x0012A2CC
		public static List<string> TooltipsFromCard(CommonCard card)
		{
			List<string> list = new List<string>();
			if (card == null || card.cardInfo == null)
			{
				return list;
			}
			TooltipHelper.GetTooltipFrom(card.cardInfo, list);
			if (card.CharmInfo != null)
			{
				list.Add(TooltipHelper.format(I2L.Tooltip.tooltip_name_EnhancedEffect, card.CharmInfo.Item().LDesc(), "00d0ff"));
				TooltipHelper.AppendTooltipsFromITooltip(card.CharmInfo.Item(), list);
			}
			return list.Distinct<string>().ToList<string>();
		}

		// Token: 0x060082D8 RID: 33496 RVA: 0x0012C148 File Offset: 0x0012A348
		public static List<string> TooltipsFromCard(CardView cardView)
		{
			List<string> list = new List<string>();
			if (cardView == null || cardView.CardInfo == null)
			{
				return list;
			}
			TooltipHelper.GetTooltipFrom(cardView.CardInfo, list);
			if (cardView.CharmInfo != null)
			{
				list.Add(TooltipHelper.format(I2L.Tooltip.tooltip_name_EnhancedEffect, cardView.CharmInfo.Item().LDesc(), "00d0ff"));
				TooltipHelper.AppendTooltipsFromITooltip(cardView.CharmInfo.Item(), list);
			}
			return list.Distinct<string>().ToList<string>();
		}

		// Token: 0x060082D9 RID: 33497 RVA: 0x0012C1C4 File Offset: 0x0012A3C4
		public static void GetTooltipFrom(TooltipRefInfo info, List<string> list)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			if (info.refTooltips != null)
			{
				TooltipInfos tooltipInfos = instance.Get<TooltipInfos>(null);
				foreach (string id in info.refTooltips)
				{
					TooltipInfo info2 = tooltipInfos.Get(id);
					string item = TooltipHelper.format(info2.LName(), info2.LDesc(), "ffdd00");
					list.Add(item);
				}
			}
			if (info.refStatuses != null)
			{
				StatusInfos statusInfos = instance.Get<StatusInfos>(null);
				foreach (string id2 in info.refStatuses)
				{
					StatusInfo info3 = statusInfos.Get(id2);
					string item2 = info3.TMPSpriteIcon() + TooltipHelper.format(info3.LName(), info3.LDesc(), "ffdd00");
					list.Add(item2);
				}
			}
		}

		// Token: 0x060082DA RID: 33498 RVA: 0x0012C2D8 File Offset: 0x0012A4D8
		public static void AppendTooltipsFromITooltip(TooltipRefInfo info, List<string> list)
		{
			if (info == null || list == null || info.refTooltips == null)
			{
				return;
			}
			DataSystem instance = Locator<DataSystem>.Instance;
			TooltipInfos tooltipInfos = instance.Get<TooltipInfos>(null);
			foreach (string id in info.refTooltips)
			{
				TooltipInfo info2 = tooltipInfos.Get(id);
				string item = TooltipHelper.format(info2.LName(), info2.LDesc(), "ffdd00");
				list.Add(item);
			}
			foreach (string id2 in info.refStatuses)
			{
				StatusInfo info3 = instance.Get<StatusInfos>(null).Get(id2);
				string item2 = info3.TMPSpriteIcon() + TooltipHelper.format(info3.LName(), info3.LDesc(), "ffdd00");
				list.Add(item2);
			}
			ItemInfo itemInfo = info as ItemInfo;
			if (itemInfo != null)
			{
				if (!itemInfo.IsUsable())
				{
					list.Add(I2L.available_after.Replace("{time}", itemInfo.usableAt.ToString("MMM dd, yyyy HH:mm")));
				}
				if (itemInfo.CanExpire())
				{
					if (itemInfo.WillExpireSoon())
					{
						string newValue = (itemInfo.expiresAt - DateTime.UtcNow).FormatTime();
						list.Add(I2L.tooltip_expires_after.Replace("{time}", newValue));
					}
					else
					{
						string newValue2 = itemInfo.expiresAt.ToString("MMM dd, yyyy HH:mm");
						list.Add(I2L.tooltip_expires_at.Replace("{time}", newValue2));
					}
				}
				if (itemInfo.seasonal)
				{
					list.Add(I2L.resets_when_next_season_starts);
				}
			}
		}

		// Token: 0x060082DB RID: 33499 RVA: 0x0012C4A0 File Offset: 0x0012A6A0
		public static string format(string key, string value, string colo = "ffdd00")
		{
			return string.Concat(new string[]
			{
				"<color=#",
				colo,
				"><b>",
				key,
				"</b></color>: ",
				value
			});
		}

		// Token: 0x04003C12 RID: 15378
		public const string color = "ffdd00";

		// Token: 0x04003C13 RID: 15379
		public const string colorEnhance = "00d0ff";
	}
}
