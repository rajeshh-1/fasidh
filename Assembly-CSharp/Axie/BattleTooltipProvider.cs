using System;
using System.Collections.Generic;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200070E RID: 1806
	public class BattleTooltipProvider : TooltipProvider
	{
		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x060057A7 RID: 22439 RVA: 0x000980C9 File Offset: 0x000962C9
		private BattleState battleState
		{
			get
			{
				if (!this.controller)
				{
					return null;
				}
				return this.controller.battleState;
			}
		}

		// Token: 0x060057A8 RID: 22440 RVA: 0x000980E5 File Offset: 0x000962E5
		protected override void Start()
		{
			this.RunAfterSeconds(1f, delegate
			{
				this.controller = UnityEngine.Object.FindObjectOfType<BattleController>();
			});
		}

		// Token: 0x060057A9 RID: 22441 RVA: 0x00098100 File Offset: 0x00096300
		protected override List<string> RequestTooltipFunction(TooltipSource source)
		{
			List<string> list = base.RequestTooltipFunction(source);
			if (list != null && list.Count > 0)
			{
				return list;
			}
			if (this.battleState == null)
			{
				return new List<string>();
			}
			PlayerState playerState = this.battleState.Players[this.controller.mainViewTeam];
			PlayerState playerState2 = this.battleState.Players[1 - this.controller.mainViewTeam];
			TooltipType type = source.type;
			if (type <= TooltipType.MainMana)
			{
				if (type != TooltipType.Card)
				{
					switch (type)
					{
					case TooltipType.MainUser:
						return new List<string>
						{
							I2L.Tooltip.tooltip_battle_MainUser
						};
					case TooltipType.MainEnergy:
						return new List<string>
						{
							I2L.Tooltip.tooltip_battle_MainEnergy
						};
					case TooltipType.MainDrawPile:
						return new List<string>
						{
							I2L.Tooltip.tooltip_battle_MainDrawPile
						};
					case TooltipType.MainDiscardPile:
						return new List<string>
						{
							I2L.Tooltip.tooltip_battle_MainDiscardPile
						};
					case TooltipType.MainBanishPile:
						return new List<string>
						{
							I2L.Tooltip.tooltip_battle_MainBanishPile.Replace("{BanishPileSize}", playerState.BanishPileSize.ToString())
						};
					case TooltipType.MainEndturn:
						return new List<string>
						{
							I2L.Tooltip.tooltip_battle_MainEndturn
						};
					case TooltipType.MainMana:
						return null;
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
			}
			else
			{
				switch (type)
				{
				case TooltipType.EnemyUser:
					return new List<string>
					{
						I2L.Tooltip.tooltip_battle_EnemyUser
					};
				case TooltipType.EnemyEnergy:
					return new List<string>
					{
						I2L.Tooltip.tooltip_battle_EnemyEnergy.Replace("{Energy}", playerState2.Energy.ToString())
					};
				case TooltipType.EnemyHandPile:
					return new List<string>
					{
						I2L.Tooltip.tooltip_battle_EnemyHandPile.Replace("{CardsInHandSize}", playerState2.CardsInHandSize.ToString())
					};
				case TooltipType.EnemyDrawPile:
					return new List<string>
					{
						I2L.Tooltip.tooltip_battle_EnemyDrawPile.Replace("{DrawPileSize}", playerState2.DrawPileSize.ToString())
					};
				case TooltipType.EnemyDiscardPile:
					return new List<string>
					{
						I2L.Tooltip.tooltip_battle_EnemyDiscardPile.Replace("{DiscardPileSize}", playerState2.DiscardPileSize.ToString())
					};
				case TooltipType.EnemyBanishPile:
					return new List<string>
					{
						I2L.Tooltip.tooltip_battle_EnemyBanishPile.Replace("{BanishPileSize}", playerState2.BanishPileSize.ToString())
					};
				case TooltipType.EnemySecretPile:
				case TooltipType.EnemyEndturn:
					break;
				case TooltipType.EnemyMana:
					return null;
				default:
					switch (type)
					{
					case TooltipType.Menu:
						return new List<string>
						{
							I2L.Tooltip.tooltip_battle_Menu
						};
					case TooltipType.History:
						return new List<string>
						{
							I2L.Tooltip.tooltip_battle_History
						};
					case TooltipType.LunarTribute:
						return new List<string>
						{
							I2L.Tooltip.tooltip_battle_LunarTribute
						};
					default:
						if (type == TooltipType.ShareButton)
						{
							return new List<string>
							{
								I2L.tooltip_share_replay
							};
						}
						break;
					}
					break;
				}
			}
			return new List<string>();
		}

		// Token: 0x04001985 RID: 6533
		private BattleController controller;
	}
}
