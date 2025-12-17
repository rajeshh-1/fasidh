using System;
using System.Collections.Generic;
using System.Text;
using AxieCore.Singleton;
using UnityEngine.Pool;

namespace Axie
{
	// Token: 0x02000C9A RID: 3226
	public class HomeTooltipProvider : TooltipProvider
	{
		// Token: 0x06007193 RID: 29075 RVA: 0x000F7C80 File Offset: 0x000F5E80
		protected override List<string> RequestTooltipFunction(TooltipSource source)
		{
			List<string> list = base.RequestTooltipFunction(source);
			if (list != null && list.Count > 0)
			{
				return list;
			}
			TooltipType type = source.type;
			if (type != TooltipType.Card)
			{
				switch (type)
				{
				case TooltipType.MenuAxies:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_axie", null, null)
					};
				case TooltipType.MenuTeams:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_team", null, null)
					};
				case TooltipType.MenuCards:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_collection", null, null)
					};
				case TooltipType.MenuRunes:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_rune", null, null)
					};
				case TooltipType.MenuCharms:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_enhance_card", null, null)
					};
				case TooltipType.MenuFriends:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_friend", null, null)
					};
				case TooltipType.MenuStartAxies:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_start_axies", null, null)
					};
				case TooltipType.MenuLeaderboard:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_leader_board", null, null)
					};
				case TooltipType.MenuHistory:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_history", null, null)
					};
				case TooltipType.MenuSettings:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_settings", null, null)
					};
				case TooltipType.MenuInventory:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_inventory", null, null)
					};
				case TooltipType.MenuPvE:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_pve", null, null)
					};
				case TooltipType.MenuPvP:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_pvp", null, null)
					};
				case TooltipType.MenuMailBox:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_mail_box", null, null)
					};
				case TooltipType.MenuEvent:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_event", null, null)
					};
				case TooltipType.MenuAchievement:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_achievement", null, null)
					};
				case TooltipType.MenuQuest:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_quest", null, null)
					};
				case TooltipType.MenuChat:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_chat", null, null)
					};
				case TooltipType.MenuCraft:
					return new List<string>
					{
						I2L.SafeGet("tooltip_menu_crafting", null, null)
					};
				case TooltipType.MenuViewAxieDetail:
				{
					List<string> list2 = new List<string>
					{
						I2L.SafeGet("tooltip_menu_view_axie_detail", null, null)
					};
					string axieTooltip = this.GetAxieTooltip(source);
					if (axieTooltip.IsOk())
					{
						list2.Insert(0, axieTooltip);
					}
					return list2;
				}
				case TooltipType.WarningEndSeason:
					return new List<string>
					{
						I2L.tooltip_end_season_warning
					};
				case TooltipType.MenuNews:
					return new List<string>
					{
						I2L.tooltip_menu_news
					};
				case TooltipType.ItemUncraftable:
					return new List<string>
					{
						I2L.Tooltip.tooltip_item_uncraftable
					};
				case TooltipType.ItemRonin:
					return new List<string>
					{
						I2L.Tooltip.tooltip_item_ronin
					};
				case TooltipType.BanAxie:
					return new List<string>
					{
						I2L.tooltip_banned_axie
					};
				case TooltipType.BanAccount:
					return new List<string>
					{
						I2L.tooltip_banned_account
					};
				case TooltipType.ExpiredRuneCharm:
					return new List<string>
					{
						I2L.Tooltip.tooltip_expired_rune_charm
					};
				case TooltipType.ExpiredItemCollection:
					return new List<string>
					{
						I2L.Tooltip.tooltip_expired_rune_charm_collection
					};
				case TooltipType.ReplayStory:
					return new List<string>
					{
						I2L.tooltip_story_list
					};
				case TooltipType.ItemUnDisenchantable:
					return new List<string>
					{
						I2L.tooltip_item_undisenchantable
					};
				case TooltipType.FriendLiveView:
					return new List<string>
					{
						I2L.tooltip_friend_live_view
					};
				case TooltipType.FriendChat:
					return new List<string>
					{
						I2L.tooltip_friend_chat
					};
				case TooltipType.FriendChallenge:
					return new List<string>
					{
						I2L.tooltip_friend_challenge
					};
				case TooltipType.UpgradeRewardInfo:
					return new List<string>
					{
						I2L.upgrade_starter_reward_description
					};
				case TooltipType.DelegationAxie:
				{
					string axieTooltip2 = this.GetAxieTooltip(source);
					return new List<string>
					{
						axieTooltip2
					};
				}
				case TooltipType.LocalizedText:
					return new List<string>
					{
						I2L.SafeGet(source.staticText, null, null)
					};
				case TooltipType.JugglingDelegationText:
					return this.GetJugglingDelegated();
				}
			}
			else
			{
				CommonCard componentInParent = source.GetComponentInParent<CommonCard>();
				if (componentInParent != null)
				{
					return TooltipHelper.TooltipsFromCard(componentInParent);
				}
			}
			return new List<string>();
		}

		// Token: 0x06007194 RID: 29076 RVA: 0x000F80C0 File Offset: 0x000F62C0
		private string GetAxieTooltip(TooltipSource source)
		{
			AxieView axieView = source.GetComponent<AxieView>();
			axieView = ((axieView != null) ? axieView : source.GetComponentInParent<AxieView>());
			if (axieView == null || axieView.Axie == null)
			{
				return null;
			}
			StringBuilder stringBuilder;
			string result;
			using (GenericPool<StringBuilder>.Get(out stringBuilder))
			{
				stringBuilder.Clear();
				AxieData axie = axieView.Axie;
				if (axie.HasDelegation())
				{
					stringBuilder.AppendLine(DelegationUtils.GetDelegationTooltip(axie));
				}
				if (axie.IsExceedMaxMorph())
				{
					stringBuilder.AppendLine(I2L.SafeGet("tooltip_devolve_axie_warning", null, null).Replace("{num}", axie.GetMaxMorphedPart().ToString()));
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06007195 RID: 29077 RVA: 0x000F8184 File Offset: 0x000F6384
		private List<string> GetJugglingDelegated()
		{
			SeasonInfo currentSeason = UnitySingleton<SeasonService>.instance.GetCurrentSeason();
			if (currentSeason != null)
			{
				string text = I2L.SafeGet("text_delegation_juggling", null, null);
				string text2 = TimestampUtils.Format_Remaining(currentSeason.endDate, DateTime.UtcNow, " ", 2);
				text = text.Replace("{time}", text2 ?? "");
				return new List<string>
				{
					text
				};
			}
			return new List<string>();
		}
	}
}
