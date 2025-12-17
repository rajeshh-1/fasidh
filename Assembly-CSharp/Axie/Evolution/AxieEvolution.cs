using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using Home.HomePvE;
using Home.UpgradeAxie;
using Newtonsoft.Json.Linq;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.Evolution
{
	// Token: 0x0200131F RID: 4895
	public class AxieEvolution : BaseUIView
	{
		// Token: 0x06008ECC RID: 36556 RVA: 0x00153EFE File Offset: 0x001520FE
		private void Awake()
		{
			this._refUserItemView.SafeActive(false);
			this._refConsumedItem.SafeActive(false);
			this._refStatChange.SafeActive(false);
			this._refCard.SafeActive(false);
			this._tooltip.SafeActive(false);
		}

		// Token: 0x06008ECD RID: 36557 RVA: 0x00153F3C File Offset: 0x0015213C
		private void OnEnable()
		{
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesChanged));
			GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanged));
		}

		// Token: 0x06008ECE RID: 36558 RVA: 0x00153F60 File Offset: 0x00152160
		private void OnDisable()
		{
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesChanged));
			GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnUserItemChanged));
		}

		// Token: 0x06008ECF RID: 36559 RVA: 0x00153F84 File Offset: 0x00152184
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			AxieEvolution.ViewData viewData = initData as AxieEvolution.ViewData;
			if (viewData == null || string.IsNullOrEmpty(viewData.packedId))
			{
				this.Hide();
				return;
			}
			this._packedId = viewData.packedId;
			this._isStarter = viewData.isStarter;
			this._callback = viewData.callback;
			this._axieData = GameServerAPI.AxiesData.Find(this._packedId);
			if (this._axieData == null)
			{
				this.Hide();
				return;
			}
			this._cards.DestroyChildren<SimpleCard>();
			for (int i = 0; i < 6; i++)
			{
				SimpleCard item = this._refCard.CreateInstance(this._refCard.transform.parent, false, true);
				this._cards.Add(item);
			}
			if (this._isStarter)
			{
				this._groupEvolvePart.Execute(false);
			}
			else
			{
				this._groupEvolvePartNFT.Execute(false);
			}
			this._selectedCard = null;
			this.RefreshView();
			if (this._isStarter)
			{
				this.GetMilestoneData();
			}
		}

		// Token: 0x06008ED0 RID: 36560 RVA: 0x0015407D File Offset: 0x0015227D
		protected override void OnHided()
		{
			base.OnHided();
			Action callback = this._callback;
			if (callback == null)
			{
				return;
			}
			callback();
		}

		// Token: 0x06008ED1 RID: 36561 RVA: 0x00154095 File Offset: 0x00152295
		private void OnAxiesChanged(AxiesData oldstate, AxiesData newstate)
		{
			this._axieData = GameServerAPI.AxiesData.Find(this._packedId);
			this.RefreshView();
		}

		// Token: 0x06008ED2 RID: 36562 RVA: 0x001540B3 File Offset: 0x001522B3
		private void OnUserItemChanged(UserItemsData _, UserItemsData __)
		{
			this.RefreshView();
		}

		// Token: 0x06008ED3 RID: 36563 RVA: 0x001540BB File Offset: 0x001522BB
		private void RefreshView()
		{
			this.FillView();
			this.GetMaterials(this._axieData);
			if (this._selectedCard == null)
			{
				this._selectedCard = this._cards[0];
			}
			this.SelectCard(this._selectedCard);
		}

		// Token: 0x06008ED4 RID: 36564 RVA: 0x001540FC File Offset: 0x001522FC
		private void FillView()
		{
			if (this._axieData == null)
			{
				return;
			}
			AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(this._axieData.PackedId);
			if (axieConfig == null)
			{
				axieConfig = new AxieConfig(this._axieData);
			}
			this._axieConfig = JObject.FromObject(axieConfig).ToObject<AxieConfig>();
			if (this._isStarter)
			{
				this.GetMaxStage_Stater();
			}
			else
			{
				this.GetMaxStage_NFT();
			}
			this.FillAxieData(this._axieData);
			this.FillParts();
		}

		// Token: 0x06008ED5 RID: 36565 RVA: 0x00154170 File Offset: 0x00152370
		private void FillAxieData(AxieData axieData)
		{
			int num = axieData.stats.hp;
			this._txtName.SafeText(axieData.Name());
			this._classView.SetClass(axieData.morphOrOriginClass).ShowFrameMorph(axieData.IsClassMorphed());
			this.FillRoleId(axieData);
			this._spineRenderer.RenderAsync(axieData);
			RuneInfos source = Locator<DataSystem>.Instance.Get<RuneInfos>(null);
			using (List<string>.Enumerator enumerator = this._axieConfig.runes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string runeId = enumerator.Current;
					RuneInfo runeInfo = source.FirstOrDefault((RuneInfo x) => x.itemId == runeId);
					if (runeInfo != null)
					{
						num += runeInfo.hp;
						float num2 = (float)(axieData.stats.hp * runeInfo.hpPct) / 100f;
						num += (int)num2;
					}
				}
			}
			CharmInfos source2 = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
			using (Dictionary<PartType, CharmPoint>.Enumerator enumerator2 = this._axieConfig.charmPoints.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					KeyValuePair<PartType, CharmPoint> pair = enumerator2.Current;
					CharmInfo charmInfo = source2.FirstOrDefault((CharmInfo x) => x.itemId == pair.Value.charm);
					if (charmInfo != null)
					{
						num += charmInfo.hp;
						float num3 = (float)(axieData.stats.hp * charmInfo.hpPct) / 100f;
						num += (int)num3;
					}
				}
			}
			this._txtHp.SafeText(num.ToString());
		}

		// Token: 0x06008ED6 RID: 36566 RVA: 0x00154320 File Offset: 0x00152520
		private void FillRoleId(AxieData axieData)
		{
			if (this._isStarter)
			{
				string starterAxieRole = Utils.GetStarterAxieRole((int)axieData.id, axieData.BodyStage);
				this._txtId.SafeText(I2L.SafeGet(starterAxieRole, null, null));
				return;
			}
			this._txtId.SafeText(string.Format("#{0}", axieData.id));
		}

		// Token: 0x06008ED7 RID: 36567 RVA: 0x0015437C File Offset: 0x0015257C
		private void FillParts()
		{
			for (int i = 0; i < this._axieData.parts.Count; i++)
			{
				SimpleCard simpleCard = this._cards[i];
				Part part = this._axieData.parts[i];
				Utils.FillCard(CardInfoDictionary.Find(part.abilityId, part.stage), AxieTypeUtils.GetString(this._axieData.axieType), part, simpleCard);
				simpleCard.OnCardClicked.RemoveListener(new UnityAction<SimpleCard>(this.OnCardClicked));
				simpleCard.OnCardClicked.AddListener(new UnityAction<SimpleCard>(this.OnCardClicked));
			}
			this.CheckUpgradableParts();
		}

		// Token: 0x06008ED8 RID: 36568 RVA: 0x00154428 File Offset: 0x00152628
		private void SelectCard(SimpleCard card)
		{
			foreach (SimpleCard simpleCard in this._cards)
			{
				simpleCard.SetSelected(false);
			}
			card.SetSelected(true);
			if (this.IsAllPartEvolved())
			{
				this.ShowBody_Upgradable();
			}
			else if (this.IsReachedMaxLevel(card))
			{
				this.ShowCard_ReachedMaxLevel(card);
			}
			else if (this.IsReachedBodyLevel(card.Part, this._axieData.BodyStage))
			{
				this.ShowCard_ReachedBodyLevel(card);
			}
			else
			{
				this.ShowCard_Upgradable(card);
			}
			bool flag = UpgradeAxieService.IsFullyAwaken(this._axieData.BodyStage);
			string text = flag ? "fully_awakened" : "awaken";
			this._txtPromote.SafeText(I2L.SafeGet(text, text, null));
			this._imgPromoteIcon.SafeActive(!flag);
			this.RebuildLayout_ForChildren((RectTransform)this._txtPromote.transform.parent, null);
		}

		// Token: 0x06008ED9 RID: 36569 RVA: 0x0015452C File Offset: 0x0015272C
		private void OnCardClicked(SimpleCard card)
		{
			this._selectedCard = card;
			this.SelectCard(this._selectedCard);
		}

		// Token: 0x06008EDA RID: 36570 RVA: 0x00154541 File Offset: 0x00152741
		public void OnClick_Evolve()
		{
			if (this._selectedCard != null && !this._selectedCard.IsUpgraded)
			{
				if (this._isStarter)
				{
					this.Evolve_Starter();
					return;
				}
				this.Evolve_NFT();
			}
		}

		// Token: 0x06008EDB RID: 36571 RVA: 0x00154574 File Offset: 0x00152774
		public void OnClick_Promote()
		{
			if (this.IsBodyFullyEvolved())
			{
				return;
			}
			bool flag = this.IsAllPartEvolved();
			bool flag2 = UpgradeAxieService.CanAwakenAxie(this._axieData.@class, this._axieData.BodyStage, this._axieData.parts);
			if (!flag2 && this._isStarter)
			{
				List<UserItem> materialRequired = UpgradeAxieService.GetMaterialRequired(this._axieData.@class, this._axieData.BodyStage, "awaken");
				if (this.CheckAndShowMaterialConversion(materialRequired))
				{
					return;
				}
			}
			if (!flag2)
			{
				return;
			}
			if (this._isStarter)
			{
				this.Promote_Starter();
				return;
			}
			this.Promote_NFT();
		}

		// Token: 0x06008EDC RID: 36572 RVA: 0x00154609 File Offset: 0x00152809
		private bool IsBodyFullyEvolved()
		{
			return UpgradeAxieService.IsFullyAwaken(this._axieData.BodyStage);
		}

		// Token: 0x06008EDD RID: 36573 RVA: 0x0015461C File Offset: 0x0015281C
		private bool IsAllPartEvolved()
		{
			int bodyStage = this._axieData.BodyStage;
			foreach (Part part in this._axieData.parts)
			{
				if (!this.IsUpgradedPart(part, bodyStage))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06008EDE RID: 36574 RVA: 0x0015468C File Offset: 0x0015288C
		private bool CanEvolvePart(SimpleCard card)
		{
			bool flag = this.IsReachedBodyLevel(card.Part, this._axieData.BodyStage);
			bool flag2 = this.IsReachedMaxLevel(card);
			return !flag && !flag2;
		}

		// Token: 0x06008EDF RID: 36575 RVA: 0x001546C0 File Offset: 0x001528C0
		private bool IsReachedBodyLevel(Part part, int bodyStage)
		{
			if (this._isStarter)
			{
				return this.IsReachedBodyLevel_Stater(part, bodyStage);
			}
			return this.IsReachedBodyLevel_NFT(part, bodyStage);
		}

		// Token: 0x06008EE0 RID: 36576 RVA: 0x001546DC File Offset: 0x001528DC
		private bool IsReachedMaxLevel(SimpleCard card)
		{
			int maxPartLevel = this.GetMaxPartLevel(card);
			return card.Part.stage >= maxPartLevel;
		}

		// Token: 0x06008EE1 RID: 36577 RVA: 0x00154704 File Offset: 0x00152904
		private void ShowBody_Upgradable()
		{
			if (this._isStarter)
			{
				this._groupEvolveBody.Execute(false);
			}
			else
			{
				this._groupEvolveBodyNFT.Execute(false);
			}
			bool flag = UpgradeAxieService.CanAwakenAxie(this._axieData.@class, this._axieData.BodyStage, this._axieData.parts);
			this._grayscalePromote.SetGrayscaleForce(flag ? 0f : 0.5f);
			int axieId = (int)this._axieData.id;
			int bodyStage = this._axieData.BodyStage;
			string starterAxieRole = Utils.GetStarterAxieRole(axieId, bodyStage);
			string starterAxieRole2 = Utils.GetStarterAxieRole(axieId, bodyStage + 1);
			this._txtPromoteRoleBefore.text = I2L.SafeGet(starterAxieRole, "Little Warrior", null);
			this._txtPromoteRoleAfter.text = I2L.SafeGet(starterAxieRole2, "Furious Fighter", null);
			this.FillBody_EvolveStats();
			this.FillConsumedMaterials_ForAwaken();
		}

		// Token: 0x06008EE2 RID: 36578 RVA: 0x001547D8 File Offset: 0x001529D8
		private void ShowCard_Upgradable(SimpleCard card)
		{
			if (card == null)
			{
				return;
			}
			CardInfo cardInfo = card.CardInfo;
			Part part = card.Part;
			bool isUpgraded = card.IsUpgraded;
			PartType partType = cardInfo.partType;
			int stage = part.stage;
			int cardNextLevel = stage + 1;
			if (this._isStarter)
			{
				this._groupEvolvePart.Execute(false);
			}
			else
			{
				this._groupEvolvePartNFT.Execute(false);
			}
			this.FillConsumedMaterials_ForUpgrade(partType);
			this.FillPart_EvolveStats(part, isUpgraded);
			this.ShowCardInfo(cardInfo, part, stage, cardNextLevel, false, false);
			this._grayscalePromote.SetGrayscaleForce(0.5f);
		}

		// Token: 0x06008EE3 RID: 36579 RVA: 0x00154868 File Offset: 0x00152A68
		private void ShowCard_ReachedMaxLevel(SimpleCard card)
		{
			if (this._isStarter)
			{
				this._groupMaxStage.Execute(false);
			}
			else
			{
				this._groupMaxStageNFT.Execute(false);
			}
			Part part = card.Part;
			int stage = part.stage;
			CardInfo cardInfo = this._selectedCard.CardInfo;
			int cardLevel = stage - 1;
			this.ShowCardInfo(cardInfo, part, cardLevel, stage, true, false);
			this._grayscalePromote.SetGrayscaleForce(0.5f);
		}

		// Token: 0x06008EE4 RID: 36580 RVA: 0x001548D4 File Offset: 0x00152AD4
		private void ShowCard_ReachedBodyLevel(SimpleCard card)
		{
			if (this._isStarter)
			{
				this._groupRequireBodyLevel.Execute(false);
			}
			else
			{
				this._groupRequireBodyLevelNFT.Execute(false);
			}
			Part part = card.Part;
			int stage = part.stage;
			CardInfo cardInfo = this._selectedCard.CardInfo;
			int cardNextLevel = stage + 1;
			this.ShowCardInfo(cardInfo, part, stage, cardNextLevel, false, true);
			this._grayscalePromote.SetGrayscaleForce(0.5f);
		}

		// Token: 0x06008EE5 RID: 36581 RVA: 0x00154940 File Offset: 0x00152B40
		private void ShowCardInfo(CardInfo cardInfo, Part part, int cardLevel, int cardNextLevel, bool reachedMaxPartLevel, bool requireBodyLevel)
		{
			string abilityId = cardInfo.abilityId;
			PartType partType = cardInfo.partType;
			CardVisualInfo visualInfo = cardInfo.GetVisualInfo(AxieTypeUtils.GetString(this._axieData.axieType), (part != null) ? part.skin : 0);
			CardInfo cardInfo2 = CardInfoDictionary.Find(abilityId, cardLevel);
			CardInfo cardInfo3 = CardInfoDictionary.Find(abilityId, cardNextLevel);
			this._txtPartName.text = visualInfo.lName;
			this._imgUpgradeCardIcon.SetSpriteFromMasterAssetDB(visualInfo.spriteName);
			this._imgUpgradedCardIcon.SetSpriteFromMasterAssetDB(visualInfo.spriteName);
			if (this._axieData.@class != AxieClass.None && partType != PartType.None)
			{
				string arg = (part.stage + PartLevel.Iron).ToString();
				this._imgPartIcon.sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("part/{0}_{1}.png", arg, partType));
			}
			this.SetLevelText(this._txtLevelBefore, this._isStarter ? (cardLevel + 1) : cardLevel);
			this.SetLevelText(this._txtLevelAfter, this._isStarter ? (cardNextLevel + 1) : cardNextLevel);
			this.SetLevelText(this._txtRewardLevel, this._isStarter ? (cardNextLevel + 1) : cardNextLevel);
			this.FillCard(this._cardBefore, cardInfo2, 210);
			this.FillCard(this._cardAfter, cardInfo3, 210);
			if (requireBodyLevel)
			{
				this._grayscaleBefore.SetGrayscaleForce((float)(requireBodyLevel ? 0 : 1));
				this._grayscaleAfter.SetGrayscaleForce((float)(requireBodyLevel ? 1 : 0));
				return;
			}
			if (reachedMaxPartLevel)
			{
				this._grayscaleBefore.SetGrayscaleForce((float)(reachedMaxPartLevel ? 1 : 0));
				this._grayscaleAfter.SetGrayscaleForce((float)(reachedMaxPartLevel ? 0 : 1));
				return;
			}
			this._grayscaleBefore.SetGrayscaleForce(0f);
			this._grayscaleAfter.SetGrayscaleForce(0f);
		}

		// Token: 0x06008EE6 RID: 36582 RVA: 0x00154B08 File Offset: 0x00152D08
		private void FillCard(CommonCard commonCard, CardInfo cardInfo, int cardHeight)
		{
			Utils.FillCard(this._axieData, this._axieConfig, cardInfo, commonCard, cardHeight);
		}

		// Token: 0x06008EE7 RID: 36583 RVA: 0x00154B20 File Offset: 0x00152D20
		private void FillUserResources(List<UserItem> userItems)
		{
			this._refUserItemView.transform.parent.SafeActive(userItems.Count > 0);
			Utils.ShowCachedViews<UserItem, UserItemView>(this._refUserItemView, userItems, this._userItemViews, delegate(UserItemView view, UserItem item)
			{
				view.itemId = item.itemID;
				view.Reload();
			});
			this.RebuildLayout_ForChildren((RectTransform)this._refUserItemView.transform.parent, null);
		}

		// Token: 0x06008EE8 RID: 36584 RVA: 0x00154B98 File Offset: 0x00152D98
		private void FillPart_EvolveStats(Part part, bool isUpgraded)
		{
			this.changedStats.Clear();
			if (this._isStarter)
			{
				int axieId = (int)this._axieData.id;
				int bodyStage = this._axieData.BodyStage;
				PartType type = part.type;
				int stage = part.stage;
				this.GetPart_EvolveStats_Starter(axieId, bodyStage, type, stage, isUpgraded);
			}
			else
			{
				this.GetPart_EvolveStats_NFT(part, this._axieData.stats);
			}
			this._statChangeItems.DestroyChildren<StatChangeItem>();
			foreach (ValueTuple<StatType, int, int> valueTuple in this.changedStats)
			{
				StatChangeItem statChangeItem = this._refStatChange.CreateInstance(this._refStatChange.transform.parent, false, true);
				statChangeItem.SetValue(valueTuple.Item1.ToString(), valueTuple.Item2, valueTuple.Item3);
				this._statChangeItems.Add(statChangeItem);
			}
		}

		// Token: 0x06008EE9 RID: 36585 RVA: 0x00154CA0 File Offset: 0x00152EA0
		private void FillBody_EvolveStats()
		{
			if (this._isStarter)
			{
				this.FillBody_EvolveStats_Starter();
				return;
			}
			this.FillBody_EvolveStats_NFT();
		}

		// Token: 0x06008EEA RID: 36586 RVA: 0x00154CB7 File Offset: 0x00152EB7
		private void GetMaterials(AxieData axieData)
		{
			if (this._isStarter)
			{
				this.GetMaterials_Starter(axieData);
				return;
			}
			this.GetMaterials_NFT(axieData);
		}

		// Token: 0x06008EEB RID: 36587 RVA: 0x00154CD0 File Offset: 0x00152ED0
		private void FillConsumedMaterials_ForUpgrade(PartType partType)
		{
			List<UserItem> userItems = this._upgradeRequiredMaterials.SafeGet(partType, new List<UserItem>());
			this.FillConsumedMaterials(userItems);
			this.FillUserResources(userItems);
		}

		// Token: 0x06008EEC RID: 36588 RVA: 0x00154CFD File Offset: 0x00152EFD
		private void FillConsumedMaterials_ForAwaken()
		{
			this.FillConsumedMaterials(this._awakenRequiredMaterials);
			this.FillUserResources(this._awakenRequiredMaterials);
		}

		// Token: 0x06008EED RID: 36589 RVA: 0x00154D18 File Offset: 0x00152F18
		private void FillConsumedMaterials(List<UserItem> userItems)
		{
			this._consumedItemViews.DestroyChildren<ConsumedItemView>();
			if (userItems != null)
			{
				foreach (UserItem userItem in userItems)
				{
					ConsumedItemView consumedItemView = this._refConsumedItem.CreateInstance(this._refConsumedItem.transform.parent, false, true);
					if (consumedItemView != null)
					{
						this._consumedItemViews.Add(consumedItemView);
						consumedItemView.gameObject.name = this._refConsumedItem.name + "-" + userItem.itemID;
						consumedItemView.SetItemId(userItem.itemID);
						consumedItemView.SetQuantity(userItem.quantity);
					}
				}
			}
		}

		// Token: 0x06008EEE RID: 36590 RVA: 0x00154DE4 File Offset: 0x00152FE4
		private void GetMilestoneData()
		{
			this._milestone.Reset(this._axieData.BodyStage);
			UpgradeAxieService.GetMilestoneAxie((int)this._axieData.id, delegate(MilestoneStarterAxie responseData)
			{
				if (responseData == null)
				{
					return;
				}
				this.RefreshMilestone(responseData);
				this.CheckMilestoneData();
			});
		}

		// Token: 0x06008EEF RID: 36591 RVA: 0x00154E1C File Offset: 0x0015301C
		private void RefreshMilestone(MilestoneStarterAxie milestoneStarterAxie)
		{
			this._milestoneData = milestoneStarterAxie;
			List<ValueTuple<int, List<UserItem>>> listMilestoneRewardByAxieId = UpgradeAxieService.GetListMilestoneRewardByAxieId((int)this._axieData.id, this._axieData.BodyStage);
			List<Milestone.Data> list = new List<Milestone.Data>();
			if (listMilestoneRewardByAxieId.Count > 0)
			{
				this._progressionContent.SafeActive(true);
				using (List<ValueTuple<int, List<UserItem>>>.Enumerator enumerator = listMilestoneRewardByAxieId.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ValueTuple<int, List<UserItem>> tuple = enumerator.Current;
						MilestoneItemAxie milestoneItemAxie = this._milestoneData.milestones.Find((MilestoneItemAxie r) => r.point == tuple.Item1);
						Milestone.Data item = new Milestone.Data
						{
							star = tuple.Item1,
							rewards = tuple.Item2,
							bodyStage = this._axieData.BodyStage,
							claimed = milestoneItemAxie.isClaimed
						};
						list.Add(item);
					}
				}
				this._milestone.SetData(this._axieData.BodyStage, this._milestoneData.point, list);
				return;
			}
			this._progressionContent.SafeActive(false);
		}

		// Token: 0x06008EF0 RID: 36592 RVA: 0x00154F54 File Offset: 0x00153154
		private void CheckMilestoneData()
		{
			if (!this._milestoneData.IsAllClaimedItem())
			{
				this.ClaimMilestoneData();
			}
		}

		// Token: 0x06008EF1 RID: 36593 RVA: 0x00154F69 File Offset: 0x00153169
		private void ClaimMilestoneData()
		{
			UpgradeAxieService.ClaimMilestoneStarterAxie((int)this._axieData.id, delegate(MilestoneStarterAxie milestoneStarterAxie)
			{
				if (milestoneStarterAxie == null)
				{
					return;
				}
				this.RefreshMilestone(milestoneStarterAxie);
			});
		}

		// Token: 0x06008EF2 RID: 36594 RVA: 0x00154F88 File Offset: 0x00153188
		private void SetLevelText(TextMeshProUGUI text, int level)
		{
			text.text = string.Format("LV.<color=#FFAA2B>{0}</color>", level);
		}

		// Token: 0x06008EF3 RID: 36595 RVA: 0x00154FA0 File Offset: 0x001531A0
		private void UpgradeCompleted(int axieId, List<string> listItemIds)
		{
			GameServerAPI.Dispatch(FluxActions.GetUserItems(listItemIds), delegate(FluxAction action)
			{
				this.CheckUpgradableParts();
				this.CheckMilestoneData();
			});
		}

		// Token: 0x06008EF4 RID: 36596 RVA: 0x00154FBC File Offset: 0x001531BC
		private void CheckUpgradableParts()
		{
			int bodyStage = this._axieData.BodyStage;
			for (int i = 0; i < this._cards.Count; i++)
			{
				SimpleCard simpleCard = this._cards[i];
				Part part = this._axieData.parts[i];
				PartType type = part.type;
				bool flag = this.IsUpgradedPart(part, bodyStage);
				bool upgradable = !flag && AxieEvolution.CanUpgradePart(type, this._axieData);
				simpleCard.Upgradable = upgradable;
				simpleCard.IsUpgraded = flag;
			}
		}

		// Token: 0x06008EF5 RID: 36597 RVA: 0x0015503E File Offset: 0x0015323E
		private bool IsUpgradedPart(Part part, int bodyStage)
		{
			return this.IsReachedBodyLevel(part, bodyStage);
		}

		// Token: 0x06008EF6 RID: 36598 RVA: 0x00155048 File Offset: 0x00153248
		private int GetMaxPartLevel(SimpleCard card)
		{
			Part part = card.Part;
			PartType type = part.type;
			AxieClass @class = part.@class;
			if (this._isStarter)
			{
				return this.GetMaxPartLevel_Stater(type);
			}
			return this.GetMaxPartLevel_NFT(@class);
		}

		// Token: 0x06008EF7 RID: 36599 RVA: 0x00155080 File Offset: 0x00153280
		private static bool CanUpgradePart(PartType partType, AxieData axieData)
		{
			return UpgradeAxieService.ListPartAxieCanUpgrade(axieData.parts, axieData.BodyStage).Find((Part x) => x.type == partType) != null;
		}

		// Token: 0x06008EF8 RID: 36600 RVA: 0x001550C2 File Offset: 0x001532C2
		[Button]
		private void TestCanEvolve()
		{
			this._groupEvolvePart.Execute(false);
			this.ShowCardInfo(this._selectedCard.CardInfo, this._selectedCard.Part, 1, 2, false, false);
		}

		// Token: 0x06008EF9 RID: 36601 RVA: 0x001550F0 File Offset: 0x001532F0
		[Button]
		private void TestReachedPartLevel()
		{
			this._groupMaxStage.Execute(false);
			this.ShowCardInfo(this._selectedCard.CardInfo, this._selectedCard.Part, 2, 2, true, false);
		}

		// Token: 0x06008EFA RID: 36602 RVA: 0x0015511E File Offset: 0x0015331E
		[Button]
		private void TestReachBodyLevel()
		{
			this._groupRequireBodyLevel.Execute(false);
			this.ShowCardInfo(this._selectedCard.CardInfo, this._selectedCard.Part, 2, 2, false, true);
		}

		// Token: 0x06008EFB RID: 36603 RVA: 0x0015514C File Offset: 0x0015334C
		private void GetMaxStage_NFT()
		{
			this._maxStageByClass.Clear();
			foreach (NftAxiePartStageInfo nftAxiePartStageInfo in Locator<DataSystem>.Instance.Get<NftAxiePartStageInfos>(null))
			{
				int partStage = nftAxiePartStageInfo.partStage;
				int num;
				this._maxStageByClass.TryGetValue(nftAxiePartStageInfo.@class, out num);
				this._maxStageByClass[nftAxiePartStageInfo.@class] = ((num > partStage) ? num : partStage);
			}
		}

		// Token: 0x06008EFC RID: 36604 RVA: 0x001551D8 File Offset: 0x001533D8
		private void FillBody_EvolveStats_NFT()
		{
			AxieClass bodyClass = this._axieData.@class;
			int baseHp = Locator<DataSystem>.Instance.Get<NftAxieBodyStageInfos>(null).FirstOrDefault((NftAxieBodyStageInfo e) => e.@class == bodyClass && e.bodyStage == 1).baseHp;
		}

		// Token: 0x06008EFD RID: 36605 RVA: 0x0015521E File Offset: 0x0015341E
		private bool IsReachedBodyLevel_NFT(Part part, int bodyStage)
		{
			return part.stage >= bodyStage + 2;
		}

		// Token: 0x06008EFE RID: 36606 RVA: 0x00155230 File Offset: 0x00153430
		private int GetMaxPartLevel_NFT(AxieClass partClass)
		{
			if (this._maxStageByClass == null)
			{
				return 0;
			}
			int result;
			this._maxStageByClass.TryGetValue(partClass, out result);
			return result;
		}

		// Token: 0x06008EFF RID: 36607 RVA: 0x00155258 File Offset: 0x00153458
		private void GetPart_EvolveStats_NFT(Part part, Stats axieStats)
		{
			IEnumerable<NftAxiePartStageInfo> source = Locator<DataSystem>.Instance.Get<NftAxiePartStageInfos>(null);
			int hp = axieStats.hp;
			int strength = axieStats.strength;
			int speed = axieStats.speed;
			int skill = axieStats.skill;
			int morale = axieStats.morale;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			NftAxiePartStageInfo nftAxiePartStageInfo = source.FirstOrDefault((NftAxiePartStageInfo e) => e.@class == part.@class && e.partStage == part.stage);
			if (nftAxiePartStageInfo != null)
			{
				num += part.stage * nftAxiePartStageInfo.baseHp;
				num2 += part.stage * nftAxiePartStageInfo.baseSpeed;
				num3 += part.stage * nftAxiePartStageInfo.baseSkill;
				num4 += part.stage * nftAxiePartStageInfo.baseMorale;
			}
			if (num > 0)
			{
				this.changedStats.Add(new ValueTuple<StatType, int, int>(StatType.Hp, hp, hp + num));
			}
		}

		// Token: 0x06008F00 RID: 36608 RVA: 0x00155336 File Offset: 0x00153536
		private void GetMaterials_NFT(AxieData axieData)
		{
			this._upgradeRequiredMaterials.Clear();
			this._awakenRequiredMaterials.Clear();
		}

		// Token: 0x06008F01 RID: 36609 RVA: 0x0015534E File Offset: 0x0015354E
		private void Evolve_NFT()
		{
			Application.OpenURL(HttpConstants.Current.axp.urlEvolveAxie.Replace("{id}", this._axieData.id.ToString()));
		}

		// Token: 0x06008F02 RID: 36610 RVA: 0x0015537E File Offset: 0x0015357E
		private void Promote_NFT()
		{
			Application.OpenURL(HttpConstants.Current.axp.urlAscendAxie.Replace("{id}", this._axieData.id.ToString()));
		}

		// Token: 0x06008F03 RID: 36611 RVA: 0x001553AE File Offset: 0x001535AE
		private void GetMaxStage_Stater()
		{
			this._listMaxStage = UpgradeAxieService.GetMaxStageOfPart(this._axieData.BodyStage);
		}

		// Token: 0x06008F04 RID: 36612 RVA: 0x001553C8 File Offset: 0x001535C8
		private void FillBody_EvolveStats_Starter()
		{
			int axieId = (int)this._axieData.id;
			int bodyStage = this._axieData.BodyStage;
			int hp = this._axieData.stats.hp;
			int baseHp = Locator<DataSystem>.Instance.Get<StarterAxiesStageInfos>(null).FindAll((StarterAxiesStageInfo a) => a.axieId == axieId).Find((StarterAxiesStageInfo a) => a.bodyStage == bodyStage + 1).baseHp;
			this.changedStats.Clear();
			this.changedStats.Add(new ValueTuple<StatType, int, int>(StatType.Hp, hp, baseHp));
			Utils.ShowCachedViews<ValueTuple<StatType, int, int>, StatChangeItem>(this._refStatChange, this.changedStats, this._statChangeItems, delegate(StatChangeItem item, [TupleElementNames(new string[]
			{
				"type",
				"curValue",
				"newValue"
			})] ValueTuple<StatType, int, int> tuple)
			{
				item.SetValue(tuple.Item1.ToString(), tuple.Item2, tuple.Item3);
			});
		}

		// Token: 0x06008F05 RID: 36613 RVA: 0x00155496 File Offset: 0x00153696
		private bool IsReachedBodyLevel_Stater(Part part, int bodyStage)
		{
			return part.stage >= bodyStage + 1;
		}

		// Token: 0x06008F06 RID: 36614 RVA: 0x001554A8 File Offset: 0x001536A8
		private int GetMaxPartLevel_Stater(PartType partType)
		{
			if (this._listMaxStage == null)
			{
				return 0;
			}
			int result;
			this._listMaxStage.TryGetValue(partType, out result);
			return result;
		}

		// Token: 0x06008F07 RID: 36615 RVA: 0x001554D0 File Offset: 0x001536D0
		private void GetPart_EvolveStats_Starter(int axieId, int bodyLevel, PartType partType, int partStage, bool isUpgraded)
		{
			Stats stats = this._axieData.stats;
			List<ValueTuple<StatType, int>> list = new List<ValueTuple<StatType, int>>();
			try
			{
				if (!isUpgraded)
				{
					list = UpgradeAxieService.GetBonusStat(axieId, bodyLevel, partType, partStage + 1);
				}
			}
			catch (Exception message)
			{
				Debug.Log(message);
			}
			if (list != null)
			{
				foreach (ValueTuple<StatType, int> valueTuple in list)
				{
					int num = 0;
					switch (valueTuple.Item1)
					{
					case StatType.Hp:
						num = stats.hp;
						break;
					case StatType.Speed:
						num = stats.speed;
						break;
					case StatType.Skill:
						num = stats.skill;
						break;
					case StatType.Morale:
						num = stats.morale;
						break;
					case StatType.Strength:
						num = stats.strength;
						break;
					case StatType.Protection:
						num = stats.protection;
						break;
					case StatType.Wisdom:
						num = stats.wisdom;
						break;
					}
					this.changedStats.Add(new ValueTuple<StatType, int, int>(valueTuple.Item1, num, num + valueTuple.Item2));
				}
			}
		}

		// Token: 0x06008F08 RID: 36616 RVA: 0x001555F0 File Offset: 0x001537F0
		private void GetMaterials_Starter(AxieData axieData)
		{
			this._upgradeRequiredMaterials.Clear();
			this._awakenRequiredMaterials.Clear();
			AxieClass @class = this._axieData.@class;
			int bodyStage = this._axieData.BodyStage;
			foreach (Part part in axieData.parts)
			{
				try
				{
					AxieClass class2 = part.@class;
					int stage = part.stage;
					List<UserItem> materialRequired = UpgradeAxieService.GetMaterialRequired(class2, stage, "upgrade_part");
					this._upgradeRequiredMaterials[part.type] = materialRequired;
				}
				catch (Exception message)
				{
					Debug.LogError(message);
				}
			}
			List<UserItem> materialRequired2 = UpgradeAxieService.GetMaterialRequired(@class, bodyStage, "awaken");
			this._awakenRequiredMaterials.AddRangeSafe(materialRequired2);
		}

		// Token: 0x06008F09 RID: 36617 RVA: 0x001556CC File Offset: 0x001538CC
		private void Evolve_Starter()
		{
			PartType type = this._selectedCard.Part.type;
			int axieId = (int)this._axieData.id;
			List<ValueTuple<StatType, int, int>> upgradedStats = new List<ValueTuple<StatType, int, int>>(this.changedStats);
			List<string> itemIds = new List<string>();
			List<UserItem> list = this._upgradeRequiredMaterials[type];
			foreach (UserItem userItem in list)
			{
				itemIds.Add(userItem.itemID);
			}
			if (HttpConstants.Current.common.enableEvolutionMaterialConversion && this.CheckAndShowMaterialConversion(list))
			{
				return;
			}
			UpgradeAxieService.UpgradePartAxie((int)this._axieData.id, type, delegate(MilestoneStarterAxie data)
			{
				if (data != null)
				{
					AxieEvolution.<>c__DisplayClass114_1 CS$<>8__locals2 = new AxieEvolution.<>c__DisplayClass114_1();
					if (this._isStarter)
					{
						this.RefreshMilestone(data);
					}
					CardInfo cardInfo = CardInfoDictionary.Find(this._selectedCard.Part.abilityId, this._selectedCard.Part.stage);
					CS$<>8__locals2.isPopupClosed = false;
					HomeJobSystem.AddJob(CS$<>8__locals2.<Evolve_Starter>g__WaitForPopupClose|1(), HomeJobPriority.System, false);
					UnitySingleton<UIManager>.instance.Show("NewUI/AxieEvolutionResult", LayerType.Popup, ViewTransitionType.Active, null, new AxieEvolutionResult.ViewData
					{
						type = AxieEvolutionResult.Type.Upgrade,
						axieData = this._axieData,
						axieConfig = this._axieConfig,
						cardInfo = cardInfo,
						stats = upgradedStats
					}, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView _)
					{
						CS$<>8__locals2.isPopupClosed = true;
					});
					this.UpgradeCompleted(axieId, itemIds);
				}
			});
		}

		// Token: 0x06008F0A RID: 36618 RVA: 0x001557B8 File Offset: 0x001539B8
		private bool CheckAndShowMaterialConversion(List<UserItem> requireMaterials)
		{
			UserItemsData userItems = GameServerAPI.UserItems;
			IEnumerable<ItemQuantity> source = from requireItem in requireMaterials
			select new ItemQuantity
			{
				itemId = requireItem.itemID,
				quantity = requireItem.quantity - userItems.GetQuantity(requireItem.itemID)
			} into itemQuantity
			where itemQuantity.quantity > 0
			select itemQuantity;
			if (source.Count<ItemQuantity>() == 0)
			{
				return false;
			}
			DataDict<ItemPackInfo> dataDict = Locators.DataSystem.Get<ItemPackInfos>(null);
			string evolveMaterialConvertBoxId = HttpConstants.Current.common.evolveMaterialConvertBoxId;
			ItemPackInfo itemPackInfo = dataDict.Get(evolveMaterialConvertBoxId);
			if (itemPackInfo == null)
			{
				return false;
			}
			List<string> canConvertItemIds = (from entry in itemPackInfo.entries
			select entry.itemId).ToList<string>();
			if (!source.All((ItemQuantity item) => canConvertItemIds.Contains(item.itemId)))
			{
				return false;
			}
			int num = source.Sum((ItemQuantity item) => item.quantity);
			if (userItems.GetQuantity(evolveMaterialConvertBoxId) < num)
			{
				return false;
			}
			UnitySingleton<UIManager>.instance.Show("MaterialConversionPopup", LayerType.Popup, ViewTransitionType.Active, null, new MaterialConversionPopup.ViewData
			{
				boxId = evolveMaterialConvertBoxId,
				toItems = source.ToList<ItemQuantity>()
			}, LayerQueueType.Normal, "", 0.8f, false, null);
			return true;
		}

		// Token: 0x06008F0B RID: 36619 RVA: 0x001558FC File Offset: 0x00153AFC
		private void Promote_Starter()
		{
			List<ValueTuple<StatType, int, int>> upgradedStats = new List<ValueTuple<StatType, int, int>>(this.changedStats);
			List<string> itemIds = new List<string>();
			foreach (UserItem userItem in this._awakenRequiredMaterials)
			{
				itemIds.Add(userItem.itemID);
			}
			UpgradeAxieService.AwakenPartAxie((int)this._axieData.id, delegate(MilestoneStarterAxie data)
			{
				if (data != null)
				{
					AxieEvolution.<>c__DisplayClass116_1 CS$<>8__locals2 = new AxieEvolution.<>c__DisplayClass116_1();
					if (this._isStarter)
					{
						this.RefreshMilestone(data);
					}
					CS$<>8__locals2.isPopupClosed = false;
					HomeJobSystem.AddJob(CS$<>8__locals2.<Promote_Starter>g__WaitForPopupClose|1(), HomeJobPriority.System, false);
					UnitySingleton<UIManager>.instance.Show("NewUI/AxieEvolutionResult", LayerType.Popup, ViewTransitionType.Active, null, new AxieEvolutionResult.ViewData
					{
						type = AxieEvolutionResult.Type.Awaken,
						axieData = this._axieData,
						stats = upgradedStats
					}, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView _)
					{
						CS$<>8__locals2.isPopupClosed = true;
					});
					this.UpgradeCompleted((int)this._axieData.id, itemIds);
				}
			});
		}

		// Token: 0x0400449B RID: 17563
		[SerializeField]
		private ActiveObjectGroup _groupEvolvePart;

		// Token: 0x0400449C RID: 17564
		[SerializeField]
		private ActiveObjectGroup _groupEvolvePartNFT;

		// Token: 0x0400449D RID: 17565
		[SerializeField]
		private ActiveObjectGroup _groupMaxStage;

		// Token: 0x0400449E RID: 17566
		[SerializeField]
		private ActiveObjectGroup _groupMaxStageNFT;

		// Token: 0x0400449F RID: 17567
		[SerializeField]
		private ActiveObjectGroup _groupRequireBodyLevel;

		// Token: 0x040044A0 RID: 17568
		[SerializeField]
		private ActiveObjectGroup _groupRequireBodyLevelNFT;

		// Token: 0x040044A1 RID: 17569
		[SerializeField]
		private ActiveObjectGroup _groupEvolveBody;

		// Token: 0x040044A2 RID: 17570
		[SerializeField]
		private ActiveObjectGroup _groupEvolveBodyNFT;

		// Token: 0x040044A3 RID: 17571
		[SerializeField]
		private TextMeshProUGUI _txtName;

		// Token: 0x040044A4 RID: 17572
		[SerializeField]
		private TextMeshProUGUI _txtId;

		// Token: 0x040044A5 RID: 17573
		[SerializeField]
		private TextMeshProUGUI _txtHp;

		// Token: 0x040044A6 RID: 17574
		[SerializeField]
		private MorphClassView _classView;

		// Token: 0x040044A7 RID: 17575
		[SerializeField]
		private Image _imgPartIcon;

		// Token: 0x040044A8 RID: 17576
		[SerializeField]
		private TextMeshProUGUI _txtPartName;

		// Token: 0x040044A9 RID: 17577
		[SerializeField]
		private SpineRenderer _spineRenderer;

		// Token: 0x040044AA RID: 17578
		[SerializeField]
		private CommonCard _cardBefore;

		// Token: 0x040044AB RID: 17579
		[SerializeField]
		private CommonCard _cardAfter;

		// Token: 0x040044AC RID: 17580
		[SerializeField]
		private UserItemView _refUserItemView;

		// Token: 0x040044AD RID: 17581
		[SerializeField]
		private ConsumedItemView _refConsumedItem;

		// Token: 0x040044AE RID: 17582
		[SerializeField]
		private StatChangeItem _refStatChange;

		// Token: 0x040044AF RID: 17583
		[SerializeField]
		private SimpleCard _refCard;

		// Token: 0x040044B0 RID: 17584
		[SerializeField]
		private TextMeshProUGUI _txtLevelBefore;

		// Token: 0x040044B1 RID: 17585
		[SerializeField]
		private TextMeshProUGUI _txtLevelAfter;

		// Token: 0x040044B2 RID: 17586
		[SerializeField]
		private TextMeshProUGUI _txtRewardLevel;

		// Token: 0x040044B3 RID: 17587
		[SerializeField]
		private UIGrayScale _grayscaleBefore;

		// Token: 0x040044B4 RID: 17588
		[SerializeField]
		private UIGrayScale _grayscaleAfter;

		// Token: 0x040044B5 RID: 17589
		[SerializeField]
		private Milestone _milestone;

		// Token: 0x040044B6 RID: 17590
		[SerializeField]
		private GameObject _tooltip;

		// Token: 0x040044B7 RID: 17591
		[SerializeField]
		private Image _imgUpgradeCardIcon;

		// Token: 0x040044B8 RID: 17592
		[SerializeField]
		private Image _imgUpgradedCardIcon;

		// Token: 0x040044B9 RID: 17593
		[SerializeField]
		private UIGrayScale _grayscalePromote;

		// Token: 0x040044BA RID: 17594
		[SerializeField]
		private TMP_Text _txtPromote;

		// Token: 0x040044BB RID: 17595
		[SerializeField]
		private Image _imgPromoteIcon;

		// Token: 0x040044BC RID: 17596
		[SerializeField]
		private TextMeshProUGUI _txtPromoteRoleBefore;

		// Token: 0x040044BD RID: 17597
		[SerializeField]
		private TextMeshProUGUI _txtPromoteRoleAfter;

		// Token: 0x040044BE RID: 17598
		[SerializeField]
		private Transform _progressionContent;

		// Token: 0x040044BF RID: 17599
		private List<SimpleCard> _cards = new List<SimpleCard>();

		// Token: 0x040044C0 RID: 17600
		private List<UserItemView> _userItemViews = new List<UserItemView>();

		// Token: 0x040044C1 RID: 17601
		private List<ConsumedItemView> _consumedItemViews = new List<ConsumedItemView>();

		// Token: 0x040044C2 RID: 17602
		private List<StatChangeItem> _statChangeItems = new List<StatChangeItem>();

		// Token: 0x040044C3 RID: 17603
		private Dictionary<PartType, List<UserItem>> _upgradeRequiredMaterials = new Dictionary<PartType, List<UserItem>>();

		// Token: 0x040044C4 RID: 17604
		private List<UserItem> _awakenRequiredMaterials = new List<UserItem>();

		// Token: 0x040044C5 RID: 17605
		[TupleElementNames(new string[]
		{
			"type",
			"curValue",
			"newValue"
		})]
		private List<ValueTuple<StatType, int, int>> changedStats = new List<ValueTuple<StatType, int, int>>();

		// Token: 0x040044C6 RID: 17606
		private string _packedId;

		// Token: 0x040044C7 RID: 17607
		private bool _isStarter;

		// Token: 0x040044C8 RID: 17608
		private Action _callback;

		// Token: 0x040044C9 RID: 17609
		private AxieData _axieData;

		// Token: 0x040044CA RID: 17610
		private AxieConfig _axieConfig;

		// Token: 0x040044CB RID: 17611
		private SimpleCard _selectedCard;

		// Token: 0x040044CC RID: 17612
		private MilestoneStarterAxie _milestoneData;

		// Token: 0x040044CD RID: 17613
		private Dictionary<AxieClass, int> _maxStageByClass = new Dictionary<AxieClass, int>();

		// Token: 0x040044CE RID: 17614
		private Dictionary<PartType, int> _listMaxStage;

		// Token: 0x02001320 RID: 4896
		public class ViewData
		{
			// Token: 0x040044CF RID: 17615
			public string packedId;

			// Token: 0x040044D0 RID: 17616
			public bool isStarter;

			// Token: 0x040044D1 RID: 17617
			public Action callback;
		}
	}
}
