using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Home.HomePvE;
using MissionUI.Common;
using UnityEngine;

namespace Axie
{
	// Token: 0x020010A8 RID: 4264
	public class TooltipProvider : MonoBehaviour
	{
		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x060082F4 RID: 33524 RVA: 0x0012CF71 File Offset: 0x0012B171
		// (set) Token: 0x060082F5 RID: 33525 RVA: 0x0012CF78 File Offset: 0x0012B178
		public static TooltipProvider Default { get; private set; }

		// Token: 0x060082F6 RID: 33526 RVA: 0x0012CF80 File Offset: 0x0012B180
		private void Awake()
		{
			TooltipProvider.Default = this;
		}

		// Token: 0x060082F7 RID: 33527 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void Start()
		{
		}

		// Token: 0x060082F8 RID: 33528 RVA: 0x0012CF88 File Offset: 0x0012B188
		public List<CardInfo> GetTooltipCard(TooltipSource source)
		{
			return this.RequestCardFunction(source);
		}

		// Token: 0x060082F9 RID: 33529 RVA: 0x0012CF91 File Offset: 0x0012B191
		public List<string> GetTooltipText(TooltipSource source)
		{
			return this.RequestTooltipFunction(source);
		}

		// Token: 0x060082FA RID: 33530 RVA: 0x0012CF9C File Offset: 0x0012B19C
		protected virtual List<CardInfo> RequestCardFunction(TooltipSource source)
		{
			TooltipType type = source.type;
			if (type == TooltipType.Card)
			{
				return TooltipHelper.CardsFromCard(source.GetComponentInParent<CommonCard>());
			}
			if (type != TooltipType.CardView)
			{
				switch (type)
				{
				case TooltipType.Item:
				{
					string staticText = source.staticText;
					ItemInfo itemInfo = Locators.DataSystem.Get<ItemInfos>(null).Get(staticText);
					if (itemInfo != null)
					{
						return TooltipHelper.CardsFromITooltip(itemInfo);
					}
					break;
				}
				case TooltipType.Rune:
				case TooltipType.RuneInCollection:
				{
					RuneView componentInParent = source.GetComponentInParent<RuneView>();
					if (componentInParent != null && componentInParent.item != null)
					{
						return TooltipHelper.CardsFromITooltip(componentInParent.item);
					}
					break;
				}
				case TooltipType.Charm:
				case TooltipType.CharmInCollection:
				{
					CharmView componentInParent2 = source.GetComponentInParent<CharmView>();
					if (componentInParent2 != null && componentInParent2.item != null && componentInParent2.CharmInfo != null)
					{
						return TooltipHelper.CardsFromITooltip(componentInParent2.item);
					}
					break;
				}
				}
				return new List<CardInfo>();
			}
			return TooltipHelper.CardsFromCard(source.GetComponent<CardView>());
		}

		// Token: 0x060082FB RID: 33531 RVA: 0x0012D084 File Offset: 0x0012B284
		protected virtual List<string> RequestTooltipFunction(TooltipSource source)
		{
			TooltipType type = source.type;
			if (type <= TooltipType.CardView)
			{
				if (type != TooltipType.None)
				{
					switch (type)
					{
					case TooltipType.Card:
					{
						CommonCard componentInParent = source.GetComponentInParent<CommonCard>();
						if (componentInParent != null)
						{
							return TooltipHelper.TooltipsFromCard(componentInParent);
						}
						break;
					}
					case TooltipType.Status:
						if (!source.staticText.IsNullOrEmpty())
						{
							StatusInfo info = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(source.staticText);
							List<string> list = new List<string>
							{
								info.TMPSpriteIcon() + TooltipHelper.format(info.LName(), info.LDesc(), "ffdd00")
							};
							TooltipHelper.AppendTooltipsFromITooltip(info, list);
							return list;
						}
						break;
					case TooltipType.CardView:
					{
						CardView componentInParent2 = source.GetComponentInParent<CardView>();
						if (componentInParent2 != null)
						{
							return TooltipHelper.TooltipsFromCard(componentInParent2);
						}
						break;
					}
					}
				}
				else
				{
					string text = I2L.SafeGet(source.staticText, null, null);
					if (!string.IsNullOrEmpty(text))
					{
						return new List<string>
						{
							text
						};
					}
				}
			}
			else
			{
				switch (type)
				{
				case TooltipType.Item:
				{
					ItemInfos itemInfos = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
					string staticText = source.staticText;
					ItemInfo info2;
					if (staticText.IsOk() && itemInfos.TryGet(staticText, out info2))
					{
						List<string> list2 = new List<string>
						{
							TooltipHelper.format(info2.LName(), info2.LDesc(), "ffdd00")
						};
						TooltipHelper.AppendTooltipsFromITooltip(info2, list2);
						return list2;
					}
					IItemView component = source.GetComponent<IItemView>();
					if (component != null && component.Item != null)
					{
						List<string> list3 = new List<string>
						{
							TooltipHelper.format(component.Item.LName(), component.Item.LDesc(), "ffdd00")
						};
						TooltipHelper.AppendTooltipsFromITooltip(component.Item, list3);
						return list3;
					}
					break;
				}
				case TooltipType.Chimera:
				{
					IChimeraView component2 = source.GetComponent<IChimeraView>();
					if (component2 != null && component2.Chimera != null)
					{
						return this.GetChimeraTooltips(component2.Chimera);
					}
					break;
				}
				case TooltipType.Node:
				case TooltipType.Location:
					break;
				case TooltipType.Intent:
				{
					StatusInfo info3 = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(source.staticText);
					List<string> list4 = new List<string>
					{
						TooltipHelper.format(info3.LName(), info3.LDesc(), "ffdd00")
					};
					TooltipHelper.AppendTooltipsFromITooltip(info3, list4);
					return list4;
				}
				case TooltipType.Rune:
				{
					RuneView component3 = source.GetComponent<RuneView>();
					if (component3 != null && component3.item != null)
					{
						List<string> list5 = new List<string>
						{
							TooltipHelper.format(component3.item.LName(), component3.item.LDesc(), "ffdd00")
						};
						TooltipHelper.AppendTooltipsFromITooltip(component3.item, list5);
						return list5;
					}
					break;
				}
				case TooltipType.Charm:
				{
					CharmView component4 = source.GetComponent<CharmView>();
					if (component4 != null && component4.item != null && component4.CharmInfo != null)
					{
						List<string> list6 = new List<string>
						{
							TooltipHelper.format(component4.item.LName(), component4.item.LDesc(), "ffdd00")
						};
						TooltipHelper.AppendTooltipsFromITooltip(component4.item, list6);
						return list6;
					}
					break;
				}
				case TooltipType.RuneInCollection:
				{
					RuneView component5 = source.GetComponent<RuneView>();
					if (component5 != null && component5.item != null)
					{
						List<string> list7 = new List<string>();
						TooltipHelper.AppendTooltipsFromITooltip(component5.item, list7);
						return list7;
					}
					break;
				}
				case TooltipType.CharmInCollection:
				{
					CharmView component6 = source.GetComponent<CharmView>();
					if (component6 != null && component6.item != null)
					{
						List<string> list8 = new List<string>();
						TooltipHelper.AppendTooltipsFromITooltip(component6.item, list8);
						return list8;
					}
					break;
				}
				default:
					switch (type)
					{
					case TooltipType.LockScholar:
						return I2L.lock_scholar_craft.Split('\n', StringSplitOptions.None).ToList<string>();
					case TooltipType.ItemUncraftable:
					case TooltipType.ItemRonin:
						break;
					case TooltipType.ItemRecipe:
					{
						ItemRecipeView component7 = source.GetComponent<ItemRecipeView>();
						if (component7 != null)
						{
							List<string> list9 = new List<string>();
							TooltipHelper.AppendTooltipsFromITooltip(component7.recipeInfo.Item(), list9);
							list9.Insert(0, TooltipHelper.format(component7.recipeInfo.Item().LName(), component7.recipeInfo.Item().LDesc(), "ffdd00"));
							return list9;
						}
						break;
					}
					case TooltipType.RuneCharmRecipe:
					{
						RuneCharmRecipeView component8 = source.GetComponent<RuneCharmRecipeView>();
						if (component8 != null)
						{
							return new List<string>
							{
								TooltipHelper.format(component8.recipeInfo.LName(), component8.recipeInfo.LDesc(), "ffdd00")
							};
						}
						break;
					}
					default:
						switch (type)
						{
						case TooltipType.CraftingPity:
						{
							if (string.IsNullOrEmpty(source.staticText))
							{
								return new List<string>
								{
									I2L.tooltip_crafting_pity
								};
							}
							Rarity rarity;
							if (!Enum.TryParse<Rarity>(source.staticText, out rarity))
							{
								return new List<string>
								{
									I2L.tooltip_crafting_pity
								};
							}
							string str = string.Format("tooltip_{0}_moment", rarity).ToLower();
							string item = I2L.SafeGet("Tooltip/" + str, null, null) ?? I2L.tooltip_crafting_pity;
							return new List<string>
							{
								item
							};
						}
						case TooltipType.Cosmetic:
						{
							CosmeticView component9 = source.GetComponent<CosmeticView>();
							if (component9 != null)
							{
								IItemRef itemRef = component9.data as IItemRef;
								if (itemRef != null)
								{
									return new List<string>
									{
										TooltipHelper.format(itemRef.Item().LName(), itemRef.Item().LDesc(), "ffdd00")
									};
								}
							}
							break;
						}
						case TooltipType.MissionItem:
						{
							ItemView_Mission component10 = source.GetComponent<ItemView_Mission>();
							if (component10 != null && component10.Item != null)
							{
								List<string> list10 = new List<string>
								{
									TooltipHelper.format(component10.Item.LName(), component10.Item.LDesc(), "ffdd00")
								};
								TooltipHelper.AppendTooltipsFromITooltip(component10.Item, list10);
								return list10;
							}
							break;
						}
						case TooltipType.LiveContestPoint:
							return new List<string>
							{
								TooltipHelper.format(I2L.tooltip_event_point_name, I2L.tooltip_event_point_desc, "ffdd00")
							};
						case TooltipType.MissionPoint:
						{
							string additionType = source.additionType;
							if (additionType.IsOk())
							{
								return new List<string>
								{
									TooltipHelper.format(I2L.SafeGet("Tooltip/tooltip.name.mission_" + additionType + "_point", null, null), I2L.SafeGet("Tooltip/tooltip.description.mission_" + additionType + "_point", null, null), "ffdd00")
								};
							}
							break;
						}
						case TooltipType.Blessings:
							return TooltipProvider.GetBlessings();
						}
						break;
					}
					break;
				}
			}
			return new List<string>();
		}

		// Token: 0x060082FC RID: 33532 RVA: 0x0012D6F4 File Offset: 0x0012B8F4
		private static List<string> GetBlessings()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			IEnumerable<BlessingInfo> source = instance.Get<BlessingInfos>(null);
			UserBlessingData userBlessings = instance.Get<UserBlessingData>(null);
			return (from info in source
			where userBlessings.Any((UserBlessing active) => active.stack > 0 && active.blessingID == info.blessingId)
			select info).Select(delegate(BlessingInfo info)
			{
				UserBlessing userBlessing = userBlessings.Get(info.blessingId);
				return I2L.tooltip_blessing_format.Replace("{id}", info.blessingId).Replace("{name}", info.LName()).Replace("{stack}", userBlessing.stack.ToString()).Replace("{desc}", userBlessing.LDesc() ?? info.LDesc());
			}).ToList<string>();
		}

		// Token: 0x060082FD RID: 33533 RVA: 0x0012D748 File Offset: 0x0012B948
		protected virtual List<string> GetChimeraTooltips(ChimeraInfo chimera)
		{
			return new List<string>();
		}
	}
}
