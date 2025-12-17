using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using AxieCore.Singleton;
using Core;
using Home.HomePvE;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000AE8 RID: 2792
	public class EnhanceAxieCards : MonoBehaviour
	{
		// Token: 0x06006872 RID: 26738 RVA: 0x000D7E68 File Offset: 0x000D6068
		private void FillData()
		{
			this.titleEquip.SafeActive(this.viewData.charmToEquip != null);
			if (this.viewData.charmToEquip != null)
			{
				string newValue = this.viewData.charmToEquip.Item().LName();
				this.txtTitleEquip.SafeText(I2L.equip_charm_to_card.Replace("{name}", newValue));
				this.equipCharmView.Setup(this.viewData.charmToEquip.Item());
			}
			List<Part> parts = this.axieData.GetParts();
			Dictionary<PartType, CharmPoint> charmPoints = this.axieConfig.charmPoints;
			for (int i = 0; i < parts.Count; i++)
			{
				Part part = parts[i];
				string text = charmPoints.ContainsKey(part.type) ? charmPoints[part.type].charm : string.Empty;
				CardInfo card = CardInfoDictionary.Find(part.abilityId, part.stage);
				CharmInfo charm = text.IsOk() ? Locator<DataSystem>.Instance.Get<CharmInfos>(null).Get(text) : null;
				this.slots[i].Setup(card, AxieTypeUtils.GetString(this.axieData.axieType), charm, charmPoints.ContainsKey(part.type) ? charmPoints[part.type] : new CharmPoint(), part);
				if (this.viewData.charmToEquip == null)
				{
					this.slots[i].OnSelectCharm = new Action<CharmSlot>(this.SlotOnSelectCharm);
					this.slots[i].OnRemoved = new Action<CharmSlot>(this.SlotOnRemoved);
				}
				else
				{
					this.slots[i].OnSelectCharm = new Action<CharmSlot>(this.OnEquipCharm);
					this.slots[i].OnRemoved = new Action<CharmSlot>(this.OnEquipCharm);
				}
			}
			this.UpdateRemainPPUI();
			this.UpdateSlotsAlpha();
		}

		// Token: 0x06006873 RID: 26739 RVA: 0x000D805C File Offset: 0x000D625C
		private void UpdateRemainPPUI()
		{
			List<KeyValuePair<AxieClass, int>> datas = (from item in this.axieConfig.GetTotalPPs()
			orderby Array.IndexOf<AxieClass>(HttpConstants.Current.home.classesByOrder, item.Key)
			select item).ToList<KeyValuePair<AxieClass, int>>();
			Utils.ShowCachedViews<KeyValuePair<AxieClass, int>, ClassPotentialPoint>(this.potentialPointPrefab, datas, this.potentialPoints, delegate(ClassPotentialPoint point, KeyValuePair<AxieClass, int> grouping)
			{
				point.Setup(grouping.Key, grouping.Value);
			});
			this.potentialPoints.ForEach(delegate(ClassPotentialPoint item)
			{
				if (item.gameObject.activeSelf)
				{
					item.Setup(item.@class, this.GetRemainPotentialPoint(item.@class));
				}
			});
		}

		// Token: 0x06006874 RID: 26740 RVA: 0x000D80E8 File Offset: 0x000D62E8
		private void EquipCharmToSlot(CharmSlot slot, CharmInfo charmInfo)
		{
			if (slot.charmInfo == charmInfo)
			{
				return;
			}
			if (!this.axieConfig.CanEquipCharm(charmInfo, slot.partType))
			{
				return;
			}
			Dictionary<AxieClass, int> equipedCharmPP = this.axieConfig.GetEquipedCharmPP(charmInfo, slot.partType);
			CharmPoint charmPoint = new CharmPoint
			{
				charm = charmInfo.itemId,
				points = equipedCharmPP
			};
			this.axieConfig.charmPoints[slot.partType] = charmPoint;
			this.axieConfigDirty = true;
			slot.SetupItem(charmInfo, charmPoint);
			this.potentialPoints.ForEach(delegate(ClassPotentialPoint potentialPoint)
			{
				if (potentialPoint.gameObject.activeSelf)
				{
					int remainPotentialPoint = this.GetRemainPotentialPoint(potentialPoint.@class);
					potentialPoint.Setup(potentialPoint.@class, remainPotentialPoint);
				}
			});
			this.UpdateRemainPPUI();
		}

		// Token: 0x06006875 RID: 26741 RVA: 0x000D8183 File Offset: 0x000D6383
		private int GetTotalRemainPotentialPoint()
		{
			return this.axieConfig.GetFreePPs().Values.Sum();
		}

		// Token: 0x06006876 RID: 26742 RVA: 0x000D819C File Offset: 0x000D639C
		private int GetRemainPotentialPoint(AxieClass partClass)
		{
			Dictionary<AxieClass, int> freePPs = this.axieConfig.GetFreePPs();
			if (!freePPs.ContainsKey(partClass))
			{
				return 0;
			}
			return freePPs[partClass];
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06006877 RID: 26743 RVA: 0x000D81C7 File Offset: 0x000D63C7
		private AxieData axieData
		{
			get
			{
				return this.viewData.axieData;
			}
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06006878 RID: 26744 RVA: 0x000D81D4 File Offset: 0x000D63D4
		private AxieConfig axieConfig
		{
			get
			{
				return this.viewData.axieConfig;
			}
		}

		// Token: 0x06006879 RID: 26745 RVA: 0x000D81E1 File Offset: 0x000D63E1
		private void OnValidate()
		{
			this.slots = base.GetComponentsInChildren<CharmSlot>().ToList<CharmSlot>();
			this.slots.Sort((CharmSlot x, CharmSlot y) => string.Compare(x.name, y.name, StringComparison.Ordinal));
		}

		// Token: 0x0600687A RID: 26746 RVA: 0x000D8220 File Offset: 0x000D6420
		public void Setup(EnhanceAxieCards.ViewData initData)
		{
			this.viewData = initData;
			if (this.viewData.axieConfig != null)
			{
				string value = JsonConvert.SerializeObject(this.viewData.axieConfig.charmPoints);
				this.originCharms = JsonConvert.DeserializeObject<Dictionary<PartType, CharmPoint>>(value);
			}
			this.FillData();
		}

		// Token: 0x0600687B RID: 26747 RVA: 0x000D826C File Offset: 0x000D646C
		public void ShowCharmViews(bool isShow)
		{
			foreach (RectTransform trans in this.charmViews)
			{
				trans.SafeActive(isShow);
			}
		}

		// Token: 0x0600687C RID: 26748 RVA: 0x000D82C0 File Offset: 0x000D64C0
		private void UpdateSlotsAlpha()
		{
			foreach (CharmSlot charmSlot in this.slots)
			{
				bool flag = true;
				if (this.viewData.charmToEquip != null)
				{
					flag = this.IsValidToEquip(charmSlot).Item1;
				}
				charmSlot.buttonAdd.SafeActive(flag || charmSlot.charmInfo == null);
				charmSlot.buttonRemove.SafeActive(charmSlot.charmInfo != null);
				charmSlot.slotCanvasGroup.alpha = (flag ? 1f : 0.4f);
			}
		}

		// Token: 0x0600687D RID: 26749 RVA: 0x000D8370 File Offset: 0x000D6570
		private void OnEquipCharm(CharmSlot slot)
		{
			EnhanceAxieCards.<>c__DisplayClass24_0 CS$<>8__locals1 = new EnhanceAxieCards.<>c__DisplayClass24_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.slot = slot;
			ValueTuple<bool, string> valueTuple = this.IsValidToEquip(CS$<>8__locals1.slot);
			if (!valueTuple.Item1)
			{
				if (!valueTuple.Item2.IsNullOrEmpty())
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, valueTuple.Item2, true, null, true);
					return;
				}
			}
			else
			{
				ValueTuple<bool, string> valueTuple2 = this.IsValidToEquipCharm(CS$<>8__locals1.slot);
				bool item = valueTuple2.Item1;
				string item2 = valueTuple2.Item2;
				if (!item)
				{
					if (!item2.IsNullOrEmpty())
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, item2, true, null, true);
						return;
					}
				}
				else
				{
					if (CS$<>8__locals1.slot.charmInfo != null)
					{
						UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, I2L.confirm_replace_this_charm, false, I2L.replace, delegate(bool ok)
						{
							if (ok)
							{
								base.<OnEquipCharm>g__EquipCharmInventory|0();
							}
						}, true);
						return;
					}
					CS$<>8__locals1.<OnEquipCharm>g__EquipCharmInventory|0();
				}
			}
		}

		// Token: 0x0600687E RID: 26750 RVA: 0x000D8448 File Offset: 0x000D6648
		private ValueTuple<bool, string> IsValidToEquip(CharmSlot slot)
		{
			if (this.viewData.charmToEquip == null)
			{
				return new ValueTuple<bool, string>(false, string.Empty);
			}
			if (!new List<AxieClass>
			{
				slot.cardInfo.partClass,
				AxieClass.None
			}.Contains(this.viewData.charmToEquip.@class))
			{
				return new ValueTuple<bool, string>(false, I2L.card_not_compatible_with_charm);
			}
			ReadOnlyCollection<string> tags = slot.cardInfo.Tags;
			if (tags.Count > 0)
			{
				List<string> tags2 = this.viewData.charmToEquip.tags;
				if (tags2.Count > 0 && !tags.Intersect(tags2).Any<string>())
				{
					return new ValueTuple<bool, string>(false, I2L.card_not_compatible_with_charm);
				}
			}
			CharmInfo charmInfo = slot.charmInfo;
			int num = (charmInfo != null) ? charmInfo.potentialPoint : 0;
			if (this.viewData.charmToEquip.@class == AxieClass.None)
			{
				num += this.GetTotalRemainPotentialPoint();
			}
			else
			{
				num += this.GetRemainPotentialPoint(slot.cardInfo.partClass);
			}
			if (num < this.viewData.charmToEquip.potentialPoint)
			{
				return new ValueTuple<bool, string>(false, I2L.not_enough_points);
			}
			return new ValueTuple<bool, string>(true, string.Empty);
		}

		// Token: 0x0600687F RID: 26751 RVA: 0x000D8568 File Offset: 0x000D6768
		private ValueTuple<bool, string> IsValidToEquipCharm(CharmSlot slot)
		{
			if (slot.charmInfo == null)
			{
				UserItem userItem = GameServerAPI.UserItems.Find(this.viewData.charmToEquip.itemId);
				if (userItem != null)
				{
					if ((from x in GameServerAPI.AxieConfigs.Items
					where x.packedId != this.viewData.axieData.PackedId
					select x).SelectMany((AxieConfig x) => x.charmPoints.ToList<KeyValuePair<PartType, CharmPoint>>()).Count((KeyValuePair<PartType, CharmPoint> x) => x.Value.charm == this.viewData.charmToEquip.itemId) + this.slots.Count((CharmSlot x) => x.charmInfo != null && x.charmInfo.itemId == this.viewData.charmToEquip.itemId) >= userItem.quantity)
					{
						return new ValueTuple<bool, string>(false, I2L.no_unequipped_copies_available);
					}
				}
			}
			else if (slot.charmInfo.itemId == this.viewData.charmToEquip.itemId)
			{
				return new ValueTuple<bool, string>(false, I2L.already_equipped_charm);
			}
			return new ValueTuple<bool, string>(true, string.Empty);
		}

		// Token: 0x06006880 RID: 26752 RVA: 0x000D8658 File Offset: 0x000D6858
		private void SlotOnSelectCharm(CharmSlot slot)
		{
			bool isEsportMode = ClientData.CommonData.IsEsportMode;
			AxieClass @class = slot.partInfo.@class;
			PartType type = slot.partInfo.type;
			CharmCollectionView.ViewData viewData = new CharmCollectionView.ViewData
			{
				viewMode = CharmCollectionView.ViewMode.Equip,
				transitionInName = "transition_switch",
				showQuantity = !isEsportMode,
				showToggleUnequip = !ClientData.CommonData.IsEsportMode,
				keepSelectedClass = false,
				filterClasses = new List<AxieClass>
				{
					@class,
					AxieClass.None
				},
				onSelect = delegate(CharmCollectionView collectionView, CharmInfo selectedCharmInfo)
				{
					if (collectionView.ToggleUnequip.isOn)
					{
						this.EquipCharmToSlot(slot, selectedCharmInfo);
						this.UpdateRemainPPUI();
						collectionView.Hide();
						return;
					}
					UnitySingleton<UIManager>.instance.Show("NewUI/AxieTakeCharmPopup", LayerType.Popup, ViewTransitionType.Active, null, new AxieTakeCharmPopup.ViewData
					{
						charmInfo = selectedCharmInfo,
						takeToAxie = this.axieData,
						takeToPartType = slot.cardInfo.partType,
						onTaken = delegate()
						{
							collectionView.Hide();
						}
					}, LayerQueueType.Normal, "", 0.8f, false, null);
				}
			};
			DataFilter<CharmInfo> dataFilter = new DataFilter<CharmInfo>();
			dataFilter.GetRuleAndModify<CharmFilterByUnowned>().include = isEsportMode;
			dataFilter.GetRuleAndModify<CharmFilterByClasses>().classes = new List<AxieClass>
			{
				AxieClass.None,
				@class
			};
			dataFilter.GetRuleAndModify<CharmFilterByTags>().tags = slot.cardInfo.tags;
			dataFilter.GetRuleAndModify<CharmFilterByExcludeRegexes>().excludeRegexes = HttpConstants.Current.common.excludeEquipCharmRegexes;
			CharmFilterByPotentialPoint ruleAndModify = dataFilter.GetRuleAndModify<CharmFilterByPotentialPoint>();
			ruleAndModify.Set(AxieClass.None, this.GetTotalRemainPotentialPoint());
			ruleAndModify.Set(@class, this.GetRemainPotentialPoint(@class));
			dataFilter.SetItems(Locators.DataSystem.Get<CharmInfos>(null).Items, true);
			viewData.dataFilter.SetItems(dataFilter.FilteredItems, true);
			UnitySingleton<UIManager>.instance.ShowPanel("NewUI/CharmCollection", viewData, null, delegate(BaseUIView baseView)
			{
				((CharmCollectionView)baseView).ScrollView.FocusOnItem(0, false);
			});
		}

		// Token: 0x06006881 RID: 26753 RVA: 0x000D87F8 File Offset: 0x000D69F8
		private void SlotOnRemoved(CharmSlot slot)
		{
			this.axieConfig.charmPoints[slot.partType] = new CharmPoint();
			this.axieConfigDirty = true;
			slot.SetupItem(null, this.axieConfig.charmPoints[slot.partType]);
			this.potentialPoints.ForEach(delegate(ClassPotentialPoint x)
			{
				if (x.gameObject.activeSelf)
				{
					x.Setup(x.@class, this.GetRemainPotentialPoint(x.@class));
				}
			});
			this.UpdateRemainPPUI();
		}

		// Token: 0x06006882 RID: 26754 RVA: 0x000D8864 File Offset: 0x000D6A64
		public void OnClickClear()
		{
			if (this.viewData.charmToEquip != null)
			{
				foreach (CharmSlot slot in this.slots)
				{
					this.SlotOnRemoved(slot);
				}
				this.UpdateSlotsAlpha();
			}
			else
			{
				foreach (CharmSlot charmSlot in this.slots)
				{
					charmSlot.OnClickRemove();
				}
			}
			this.potentialPoints.ForEach(delegate(ClassPotentialPoint x)
			{
				if (x.gameObject.activeSelf)
				{
					x.Setup(x.@class, this.GetRemainPotentialPoint(x.@class));
				}
			});
		}

		// Token: 0x06006883 RID: 26755 RVA: 0x000D8924 File Offset: 0x000D6B24
		public void OnClickPotentialInfo()
		{
			UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Potential_Point", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006884 RID: 26756 RVA: 0x000D8951 File Offset: 0x000D6B51
		public void CheckChangeAndUpdateConfig()
		{
			if (!this.axieConfigDirty)
			{
				return;
			}
			this.axieConfigDirty = false;
			Action<AxieConfig> onConfigChanged = this.viewData.onConfigChanged;
			if (onConfigChanged == null)
			{
				return;
			}
			onConfigChanged(this.axieConfig);
		}

		// Token: 0x0400298D RID: 10637
		public ClassPotentialPoint potentialPointPrefab;

		// Token: 0x0400298E RID: 10638
		public List<CharmSlot> slots = new List<CharmSlot>();

		// Token: 0x0400298F RID: 10639
		[SerializeField]
		private List<RectTransform> charmViews = new List<RectTransform>();

		// Token: 0x04002990 RID: 10640
		[Header("Quick Equip Charm")]
		public GameObject titleEquip;

		// Token: 0x04002991 RID: 10641
		public TextMeshProUGUI txtTitleEquip;

		// Token: 0x04002992 RID: 10642
		public CharmView equipCharmView;

		// Token: 0x04002993 RID: 10643
		private EnhanceAxieCards.ViewData viewData;

		// Token: 0x04002994 RID: 10644
		private readonly List<ClassPotentialPoint> potentialPoints = new List<ClassPotentialPoint>();

		// Token: 0x04002995 RID: 10645
		private Dictionary<PartType, CharmPoint> originCharms = new Dictionary<PartType, CharmPoint>();

		// Token: 0x04002996 RID: 10646
		private bool axieConfigDirty;

		// Token: 0x02000AE9 RID: 2793
		public class ViewData
		{
			// Token: 0x04002997 RID: 10647
			public AxieData axieData;

			// Token: 0x04002998 RID: 10648
			public AxieConfig axieConfig;

			// Token: 0x04002999 RID: 10649
			public Action<AxieConfig> onConfigChanged;

			// Token: 0x0400299A RID: 10650
			public CharmInfo charmToEquip;

			// Token: 0x0400299B RID: 10651
			public Action onLastCharmToEquip;
		}
	}
}
