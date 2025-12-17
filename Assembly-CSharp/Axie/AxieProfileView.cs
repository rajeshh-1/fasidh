using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using Home.HomePvE;
using Newtonsoft.Json.Linq;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B2D RID: 2861
	public class AxieProfileView : BaseUIView
	{
		// Token: 0x06006A17 RID: 27159 RVA: 0x000DCF10 File Offset: 0x000DB110
		private void OnAxieConfigsChanged(AxieConfigsData oldstate, AxieConfigsData newstate)
		{
			if (this.viewData.axieData == null)
			{
				return;
			}
			this.viewData.axieData = GameServerAPI.AxiesData.Find(this.viewData.axieData.PackedId);
			if (this.viewData.axieData == null)
			{
				this.Hide();
				return;
			}
			this.FillViewData(this.viewData);
		}

		// Token: 0x06006A18 RID: 27160 RVA: 0x000DCF70 File Offset: 0x000DB170
		private void FillConfigData(AxieConfig config)
		{
			this.changedRunes = false;
			this.changedCharms = false;
			this.axieConfigOrigin = config;
			this.axieConfig = JObject.FromObject(config).ToObject<AxieConfig>();
			this.FillStats();
			this.UpdateRuneViews();
			this.enhanceAxie.Setup(new EnhanceAxieCards.ViewData
			{
				axieData = this.viewData.axieData,
				axieConfig = this.axieConfig,
				charmToEquip = this.viewData.charmToEquip,
				onLastCharmToEquip = this.viewData.onLastCharmToEquip,
				onConfigChanged = delegate(AxieConfig conf)
				{
					this.changedCharms = true;
					this.axieConfig.charmPoints = conf.charmPoints;
				}
			});
			foreach (RectTransform rectTransform in from r in this.layoutGroups
			where r != null
			select r)
			{
				this.RebuildLayout_ForChildren(rectTransform, null);
			}
		}

		// Token: 0x06006A19 RID: 27161 RVA: 0x000DD078 File Offset: 0x000DB278
		private void FixAxieConfig()
		{
			bool flag = false;
			CharmInfos source = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
			int i = 0;
			while (i < this.axieConfig.runes.Count)
			{
				if (UnitySingleton<UserItemService>.instance.IsItemExpired(this.axieConfig.runes[i]))
				{
					this.axieConfig.runes.RemoveAt(i);
					flag = true;
				}
				else
				{
					i++;
				}
			}
			List<PartType> list = new List<PartType>();
			using (Dictionary<PartType, CharmPoint>.Enumerator enumerator = this.axieConfig.charmPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<PartType, CharmPoint> pair = enumerator.Current;
					CharmInfo charmInfo = source.FirstOrDefault((CharmInfo x) => x.itemId == pair.Value.charm);
					if (charmInfo != null && UnitySingleton<UserItemService>.instance.IsItemExpired(charmInfo.itemId))
					{
						list.Add(pair.Key);
					}
				}
			}
			foreach (PartType key in list)
			{
				this.axieConfig.charmPoints.Remove(key);
				flag = true;
			}
			if (flag)
			{
				this.Save(null);
			}
		}

		// Token: 0x06006A1A RID: 27162 RVA: 0x000DD1D0 File Offset: 0x000DB3D0
		private void FillStats()
		{
			int num = this.axieData.stats.hp;
			RuneInfos source = Locator<DataSystem>.Instance.Get<RuneInfos>(null);
			using (List<string>.Enumerator enumerator = this.axieConfig.runes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string runeId = enumerator.Current;
					RuneInfo runeInfo = source.FirstOrDefault((RuneInfo x) => x.itemId == runeId);
					if (runeInfo != null)
					{
						num += runeInfo.hp;
						float num2 = (float)(this.axieData.stats.hp * runeInfo.hpPct) / 100f;
						num += (int)num2;
					}
				}
			}
			CharmInfos source2 = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
			using (Dictionary<PartType, CharmPoint>.Enumerator enumerator2 = this.axieConfig.charmPoints.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					KeyValuePair<PartType, CharmPoint> pair = enumerator2.Current;
					CharmInfo charmInfo = source2.FirstOrDefault((CharmInfo x) => x.itemId == pair.Value.charm);
					if (charmInfo != null)
					{
						num += charmInfo.hp;
						float num3 = (float)(this.axieData.stats.hp * charmInfo.hpPct) / 100f;
						num += (int)num3;
					}
				}
			}
			this.tmpHp.SafeText(num);
		}

		// Token: 0x06006A1B RID: 27163 RVA: 0x000DD34C File Offset: 0x000DB54C
		public void OnClickAddRune()
		{
			if (this.viewData.runeToEquip != null)
			{
				return;
			}
			bool isEsportMode = ClientData.CommonData.IsEsportMode;
			RuneCollectionView.ViewData viewData = new RuneCollectionView.ViewData
			{
				viewMode = RuneCollectionView.ViewMode.Equip,
				filterClasses = new List<AxieClass>
				{
					AxieClass.None,
					this.axieData.@class
				},
				showQuantity = !isEsportMode,
				showToggleUnequip = !isEsportMode,
				onSelect = delegate(RuneCollectionView collectionView, RuneInfo selectedRuneInfo)
				{
					if (collectionView.ToggleUnequip.isOn)
					{
						this.EquipRuneToAxie(selectedRuneInfo.Id);
						collectionView.Hide();
						return;
					}
					UnitySingleton<UIManager>.instance.Show("NewUI/AxieTakeRunePopup", LayerType.Popup, ViewTransitionType.Active, null, new AxieTakeRunePopup.ViewData
					{
						runeInfo = selectedRuneInfo,
						takeToAxie = this.axieData,
						onTaken = delegate()
						{
							collectionView.Hide();
						}
					}, LayerQueueType.Normal, "", 0.8f, false, null);
				}
			};
			DataFilter<RuneInfo> dataFilter = new DataFilter<RuneInfo>();
			dataFilter.GetRuleAndModify<RuneFilterByUnowned>().include = isEsportMode;
			dataFilter.GetRuleAndModify<RuneFilterByClasses>().classes = new List<AxieClass>
			{
				AxieClass.None,
				this.axieData.@class
			};
			dataFilter.GetRuleAndModify<RuneFilterByExcludeRegexes>().excludeRegexes = HttpConstants.Current.common.excludeEquipRuneRegexes;
			dataFilter.SetItems(Locators.DataSystem.Get<RuneInfos>(null).Items, true);
			viewData.dataFilter.SetItems(dataFilter.FilteredItems, true);
			UnitySingleton<UIManager>.instance.ShowPanel("NewUI/RuneCollection", viewData, null, null);
		}

		// Token: 0x06006A1C RID: 27164 RVA: 0x000DD459 File Offset: 0x000DB659
		public void OnClickRemoveRune()
		{
			this.axieConfig.runes.Clear();
			this.UpdateRuneViews();
			this.changedRunes = true;
		}

		// Token: 0x06006A1D RID: 27165 RVA: 0x000DD478 File Offset: 0x000DB678
		public void OnToggleFavoriteAxie()
		{
			if (this.axieData == null)
			{
				return;
			}
			ClientData.CommonData.MarkFavoriteAxie(this.axieData.id, !ClientData.CommonData.IsFavoriteAxie(this.axieData.id));
			ClientData.CheckSave();
			GameServerAPI.DispatchStateChanged(GameServerAPI.AxiesData);
			this.FillViewData(this.viewData);
		}

		// Token: 0x06006A1E RID: 27166 RVA: 0x000DD4D8 File Offset: 0x000DB6D8
		private void EquipRuneToAxie(string runeId)
		{
			if (!this.axieConfig.runes.Contains(runeId))
			{
				this.axieConfig.runes.Clear();
				this.axieConfig.runes.Add(runeId);
				this.UpdateRuneViews();
				this.changedRunes = true;
			}
		}

		// Token: 0x06006A1F RID: 27167 RVA: 0x000DD528 File Offset: 0x000DB728
		private void UpdateRuneViews()
		{
			this.FillStats();
			if (this.axieConfig.runes.Count > 0)
			{
				ItemInfo theItem = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(this.axieConfig.runes[0]);
				this.runeView.SetupRuneView(theItem, null);
			}
			this.runeExpiredBanner.SafeActive(this.axieConfig.runes.Count > 0 && UnitySingleton<UserItemService>.instance.IsItemExpired(this.axieConfig.runes[0]));
			this.runeView.SafeActive(this.axieConfig.runes.Count > 0);
			this.btnAddRune.Button.SafeEnable(this.axieConfig.runes.Count == 0);
		}

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06006A20 RID: 27168 RVA: 0x000DD5FA File Offset: 0x000DB7FA
		private AxieData axieData
		{
			get
			{
				return this.viewData.axieData;
			}
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x06006A21 RID: 27169 RVA: 0x000DD607 File Offset: 0x000DB807
		private bool anyChanged
		{
			get
			{
				return this.changedRunes || this.changedCharms;
			}
		}

		// Token: 0x06006A22 RID: 27170 RVA: 0x000DD61C File Offset: 0x000DB81C
		private void Start()
		{
			this.useXpPotion.OnBeforeShow.AddListener(new UnityAction(this.OnUsePotionBeforeShow));
			this.useXpPotion.OnShowed.AddListener(new UnityAction(this.OnUsePotionShowed));
			this.useXpPotion.OnHided.AddListener(new UnityAction(this.OnUsePotionHided));
			this.useXpPotion.OnUsePotionChanged.AddListener(new UnityAction<int>(this.OnUsePotionChanged));
		}

		// Token: 0x06006A23 RID: 27171 RVA: 0x000DD699 File Offset: 0x000DB899
		protected override void OnBeforeShow(object initData)
		{
			this.tmpEsport.SafeActive(ClientData.CommonData.IsEsportMode);
			this.viewData = (AxieProfileView.ViewData)initData;
		}

		// Token: 0x06006A24 RID: 27172 RVA: 0x000DD6BC File Offset: 0x000DB8BC
		protected override void OnShown()
		{
			GameServerAPI.RegisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesChanged));
			GameServerAPI.RegisterStateChangeEvent<AxieConfigsData>(new Action<AxieConfigsData, AxieConfigsData>(this.OnAxieConfigsChanged));
			this.FillViewData(this.viewData);
			this.FixAxieConfig();
		}

		// Token: 0x06006A25 RID: 27173 RVA: 0x000DD6F2 File Offset: 0x000DB8F2
		protected override void OnHided()
		{
			base.OnHided();
			GameServerAPI.UnregisterStateChangeEvent<AxiesData>(new Action<AxiesData, AxiesData>(this.OnAxiesChanged));
			GameServerAPI.UnregisterStateChangeEvent<AxieConfigsData>(new Action<AxieConfigsData, AxieConfigsData>(this.OnAxieConfigsChanged));
		}

		// Token: 0x06006A26 RID: 27174 RVA: 0x000DD71C File Offset: 0x000DB91C
		private void OnAxiesChanged(AxiesData oldstate, AxiesData newstate)
		{
			if (this.viewData.axieData == null)
			{
				return;
			}
			this.viewData.axieData = GameServerAPI.AxiesData.Find(this.viewData.axieData.PackedId);
			if (this.viewData.totalAxies != null)
			{
				this.viewData.totalAxies = (from axie in this.viewData.totalAxies
				select GameServerAPI.AxiesData.Find(axie.PackedId)).ToList<AxieData>();
			}
			if (this.viewData.axieData == null)
			{
				this.Hide();
				return;
			}
			this.FillViewData(this.viewData);
		}

		// Token: 0x06006A27 RID: 27175 RVA: 0x000DD7C8 File Offset: 0x000DB9C8
		private void FillViewData(AxieProfileView.ViewData data)
		{
			if (data.axieData == null)
			{
				return;
			}
			this.viewData = data;
			bool active = !this.viewData.totalAxies.IsNullOrEmpty<AxieData>();
			this.buttonPrevious.SafeActive(active);
			this.buttonNext.SafeActive(active);
			this.btnAddRune.Button.SafeActive(this.viewData.isMine);
			this.btnAddRune.SetInteractable(this.viewData.isMine);
			this.buttonSelectAxie.SafeActive(this.viewData.onSelectAxie != null);
			bool isOnWithoutNotify = ClientData.CommonData.IsFavoriteAxie(this.viewData.axieData.id);
			this.toggleFavoriteAxie.SetIsOnWithoutNotify(isOnWithoutNotify);
			this.classBackgrounds.Set(this.viewData.axieData.@class);
			bool flag = AxieTypeUtils.IsStarter(this.axieData.axieType);
			bool enableXPPotionUpgade = HttpConstants.Current.common.enableXPPotionUpgade;
			bool active2 = !flag && this.axieData.xp.ascendable && enableXPPotionUpgade;
			bool active3 = !flag && !this.axieData.xp.ascendable && enableXPPotionUpgade;
			this.tmpName.SafeText(this.axieData.Name());
			this.tmpLevel.SafeText(flag ? string.Empty : this.axieData.xp.currentLevel.ToString());
			this.xpCanvasGroup.alpha = (flag ? 0.3f : 1f);
			this.xpCanvasGroup.interactable = !flag;
			this.xpCanvasGroup.blocksRaycasts = !flag;
			this.noticeUseXpPotion.Setup(this.axieData);
			this.noticeEvolveAxie.Setup(this.axieData);
			this.useXpPotion.Setup(this.axieData);
			this.capacityPopup.Setup(this.axieData);
			this.buttonAscend.SafeActive(active2);
			this.buttonUsePotions.SafeActive(active3);
			this.buttonComingSoon.SafeActive(flag || !enableXPPotionUpgade);
			this.buttonLevelInfo.SafeActive(!flag);
			bool flag2 = UpgradeAxieService.IsFullyAwaken(this.axieData.BodyStage);
			string text = flag2 ? "evolved" : "evolve_button";
			this.txtEvolve.SafeText(I2L.SafeGet(text, text, null));
			this.imgEvolveIcon.SafeActive(!flag2);
			this.RebuildLayout_ForChildren((RectTransform)this.txtEvolve.transform.parent, null);
			AxieLevelInfo byLevel = XPService.GetByLevel((long)this.axieData.xp.currentLevel);
			this.tmpLevelFuture.SafeActive(false);
			this.xpSlider.value = (float)this.axieData.xp.currentXP / (float)byLevel.nextLevelAxp;
			this.tmpXp.SafeText(this.axieData.xp.currentXP.Format() + " / " + byLevel.nextLevelAxp.Format());
			this.poolTag.Clear();
			List<string> allTags = this.axieData.GetAllTags();
			bool iconOnly = allTags.Count > HttpConstants.Current.common.axieFullTagLimit;
			AssetDB instance = Locator<AssetDB>.Instance;
			foreach (string tag in allTags)
			{
				string tagSpriteName = Utils.GetTagSpriteName(tag, iconOnly);
				Sprite sprite = instance.Get<Sprite>(tagSpriteName);
				if (!(sprite == null))
				{
					Image image = this.poolTag.Get<Image>();
					image.sprite = sprite;
					image.GetComponent<LayoutElement>().preferredWidth = sprite.bounds.size.x / sprite.bounds.size.y * 22f;
				}
			}
			if (flag)
			{
				string starterAxieRole = Utils.GetStarterAxieRole((int)this.axieData.id, this.axieData.BodyStage);
				this.tmpId.SafeText(I2L.SafeGet(starterAxieRole, null, null));
			}
			else
			{
				this.tmpId.SafeText(string.Format("#{0}", this.axieData.id));
			}
			this.roninIcon.SafeActive(!flag);
			this.classView.SetClass(this.axieData.morphOrOriginClass).HideAllFrames().ShowFrameMorph(this.axieData.IsClassMorphed());
			this.spineRenderer.RenderAsync(this.axieData);
			if (this.banAxieView != null)
			{
				this.banAxieView.BanInfo = this.axieData.bannedInfo;
			}
			AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(this.viewData.axieData.PackedId);
			if (axieConfig == null)
			{
				axieConfig = new AxieConfig(this.viewData.axieData);
			}
			this.titleEquip.SafeActive(this.viewData.runeToEquip != null);
			this.buttonEquipRune.SafeActive(this.viewData.runeToEquip != null && !axieConfig.runes.Contains(this.viewData.runeToEquip.itemId));
			if (this.viewData.runeToEquip != null)
			{
				bool flag3 = axieConfig.runes.Count == 0;
				this.imageReplaceRune.SafeActive(!flag3);
				this.imageAddRune.SafeActive(flag3);
				string newValue = this.viewData.runeToEquip.Item().LName();
				this.txtTitleEquip.SafeText(I2L.SafeGet("equip_rune_to_axie", null, null).Replace("{name}", newValue));
				this.equipRuneView.Setup(this.viewData.runeToEquip.Item());
			}
			this.groupCharms.interactable = (this.viewData.runeToEquip == null);
			this.groupCharms.blocksRaycasts = (this.viewData.runeToEquip == null);
			this.groupStats.interactable = (this.viewData.charmToEquip == null);
			this.groupStats.blocksRaycasts = (this.viewData.charmToEquip == null);
			this.FillConfigData(axieConfig);
			this.UpdateMorphPetal();
			if (this.axieData.HasDelegation())
			{
				bool enableMorphOption = HttpConstants.Current.common.enableMorphOption;
				bool flag4 = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - this.axieData.ownership.morphPermissionFetchTime > HttpConstants.Current.common.morphPermissionFetchTime;
				if (enableMorphOption && flag4)
				{
					Locator<GameAPIService>.Instance.GetDelegateeAxieMorphPermission(new List<AxieData>
					{
						this.axieData
					});
				}
				this.txtDelegation.text = DelegationUtils.GetDelegationMessage(this.axieData, true);
				if (this.axieData.IsDelegating())
				{
					this.SetDelegatingMode();
				}
				else if (this.axieData.IsDelegated())
				{
					this.SetDelegatedMode();
				}
			}
			else
			{
				this.SetNormalMode();
			}
			if (ClientData.Delegation.HasWarning(this.axieData))
			{
				ClientData.Delegation.MarkWarning(this.axieData, false);
				ClientData.Save(null);
			}
		}

		// Token: 0x06006A28 RID: 27176 RVA: 0x000DDEE8 File Offset: 0x000DC0E8
		[Button]
		private void SetDelegatingMode()
		{
			this.enhanceAxie.ShowCharmViews(false);
			this.potentailPointContent.SafeActive(false);
			this.delegationText.SafeActive(true);
			this.grayscaleEvolve.SetGrayscaleForce(0f);
			this.grayscaleUsePotion.SetGrayscaleForce(0f);
			this.grayscaleAscend.SetGrayscaleForce(0f);
			this.btnEvolve.SafeInteractable(true);
			this.tooltipEvolve.SafeEnable(false);
			this.tooltipAscend.SafeEnable(false);
			this.tooltipUsePotion.SafeEnable(false);
			this.btnAddRune.SetInteractable(false);
			this.delegationText.SetModeDelegating();
			this.runeView.SafeActive(false);
			UIGrayScale uigrayScale;
			if (this.classBackgrounds.GetComponent(out uigrayScale))
			{
				uigrayScale.SetGrayscaleForce(1f);
			}
			Vector2 sizeDelta = this.panelCharms.sizeDelta;
			this.panelCharms.sizeDelta = new Vector2(sizeDelta.x, 240f);
		}

		// Token: 0x06006A29 RID: 27177 RVA: 0x000DDFE0 File Offset: 0x000DC1E0
		private void SetDelegatedMode()
		{
			this.enhanceAxie.ShowCharmViews(true);
			this.potentailPointContent.SafeActive(true);
			this.delegationText.SafeActive(true);
			this.grayscaleEvolve.SetGrayscaleForce(0.1f);
			this.grayscaleUsePotion.SetGrayscaleForce(0.1f);
			this.grayscaleAscend.SetGrayscaleForce(0.1f);
			this.btnEvolve.SafeInteractable(false);
			this.tooltipEvolve.SafeEnable(true);
			this.tooltipAscend.SafeEnable(true);
			this.tooltipUsePotion.SafeEnable(true);
			this.btnAddRune.SetInteractable(true);
			this.delegationText.SetModeDelegated();
			UIGrayScale uigrayScale;
			if (this.classBackgrounds.GetComponent(out uigrayScale))
			{
				uigrayScale.SetGrayscaleForce(0f);
			}
			Vector2 sizeDelta = this.panelCharms.sizeDelta;
			this.panelCharms.sizeDelta = new Vector2(sizeDelta.x, 320f);
		}

		// Token: 0x06006A2A RID: 27178 RVA: 0x000DE0CC File Offset: 0x000DC2CC
		private void SetNormalMode()
		{
			this.enhanceAxie.ShowCharmViews(true);
			this.potentailPointContent.SafeActive(true);
			this.delegationText.SafeActive(false);
			this.grayscaleEvolve.SetGrayscaleForce(0f);
			this.grayscaleUsePotion.SetGrayscaleForce(0f);
			this.grayscaleAscend.SetGrayscaleForce(0f);
			this.btnEvolve.SafeInteractable(true);
			this.tooltipEvolve.SafeEnable(false);
			this.tooltipAscend.SafeEnable(false);
			this.tooltipUsePotion.SafeEnable(false);
			this.btnAddRune.SetInteractable(true);
			UIGrayScale uigrayScale;
			if (this.classBackgrounds.GetComponent(out uigrayScale))
			{
				uigrayScale.SetGrayscaleForce(0f);
			}
			Vector2 sizeDelta = this.panelCharms.sizeDelta;
			this.panelCharms.sizeDelta = new Vector2(sizeDelta.x, 320f);
		}

		// Token: 0x06006A2B RID: 27179 RVA: 0x000DE1AC File Offset: 0x000DC3AC
		private void UpdateMorphPetal()
		{
			if (!HttpConstants.Current.metamorph.enableButtonInAxieProfile)
			{
				this.morphPetal.gameObject.SetActive(false);
				return;
			}
			if (this.axieData.IsCollectible())
			{
				this.morphPetal.gameObject.SetActive(true);
				this.morphPetal.Button.onClick.RemoveAllListeners();
				this.morphPetal.Button.onClick.AddListener(new UnityAction(this.OnMorphPetalClicked));
				this.morphPetal.Setup(this.axieData.GetMaxMorphedPart(), this.axieData.GetTotalMorphedPart());
				bool flag = this.axieData.CanMorph();
				this.morphPetal.Button.interactable = flag;
				this.morphPetal.Grayscale.SetGrayscaleForce(flag ? 0f : 0.9f);
				this.morphPetal.Tooltip.staticText = (flag ? string.Empty : I2L.SafeGet("metamorph_tooltip_can_not_morph", null, null));
				return;
			}
			this.morphPetal.gameObject.SetActive(false);
		}

		// Token: 0x06006A2C RID: 27180 RVA: 0x000DE2C8 File Offset: 0x000DC4C8
		private void OnMorphPetalClicked()
		{
			UnitySingleton<UIManager>.instance.ShowPanel("Metamorph/MetamorphDetail", new MetamorphDetailView.ViewData
			{
				axieData = this.axieData
			}, null, null);
		}

		// Token: 0x06006A2D RID: 27181 RVA: 0x000DE2EC File Offset: 0x000DC4EC
		public void OnNext()
		{
			AxieProfileView.<>c__DisplayClass72_0 CS$<>8__locals1 = new AxieProfileView.<>c__DisplayClass72_0();
			CS$<>8__locals1.<>4__this = this;
			AxieProfileView.<>c__DisplayClass72_0 CS$<>8__locals2 = CS$<>8__locals1;
			AxieProfileView.ViewData viewData = this.viewData;
			CS$<>8__locals2.totalAxies = ((viewData != null) ? viewData.totalAxies : null);
			AxieProfileView.ViewData viewData2 = this.viewData;
			AxieData axieData = (viewData2 != null) ? viewData2.axieData : null;
			if (CS$<>8__locals1.totalAxies == null || axieData == null)
			{
				return;
			}
			CS$<>8__locals1.index = CS$<>8__locals1.totalAxies.IndexOf(axieData);
			CS$<>8__locals1.index = ((CS$<>8__locals1.index < CS$<>8__locals1.totalAxies.Count - 1) ? (CS$<>8__locals1.index + 1) : 0);
			this.CheckSaveToLeave(delegate
			{
				CS$<>8__locals1.<>4__this.viewData.axieData = CS$<>8__locals1.totalAxies[CS$<>8__locals1.index];
				CS$<>8__locals1.<>4__this.FillViewData(CS$<>8__locals1.<>4__this.viewData);
			});
		}

		// Token: 0x06006A2E RID: 27182 RVA: 0x000DE388 File Offset: 0x000DC588
		public void OnPrevious()
		{
			AxieProfileView.<>c__DisplayClass73_0 CS$<>8__locals1 = new AxieProfileView.<>c__DisplayClass73_0();
			CS$<>8__locals1.<>4__this = this;
			AxieProfileView.<>c__DisplayClass73_0 CS$<>8__locals2 = CS$<>8__locals1;
			AxieProfileView.ViewData viewData = this.viewData;
			CS$<>8__locals2.totalAxies = ((viewData != null) ? viewData.totalAxies : null);
			AxieProfileView.ViewData viewData2 = this.viewData;
			AxieData axieData = (viewData2 != null) ? viewData2.axieData : null;
			if (CS$<>8__locals1.totalAxies == null || axieData == null)
			{
				return;
			}
			CS$<>8__locals1.index = CS$<>8__locals1.totalAxies.IndexOf(axieData);
			CS$<>8__locals1.index = ((CS$<>8__locals1.index > 0) ? (CS$<>8__locals1.index - 1) : (CS$<>8__locals1.totalAxies.Count - 1));
			this.CheckSaveToLeave(delegate
			{
				CS$<>8__locals1.<>4__this.viewData.axieData = CS$<>8__locals1.totalAxies[CS$<>8__locals1.index];
				CS$<>8__locals1.<>4__this.FillViewData(CS$<>8__locals1.<>4__this.viewData);
			});
		}

		// Token: 0x06006A2F RID: 27183 RVA: 0x000DE424 File Offset: 0x000DC624
		public void OnClickParts()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/AxieParts", LayerType.Popup, ViewTransitionType.Active, null, this.viewData.axieData, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06006A30 RID: 27184 RVA: 0x000DE45C File Offset: 0x000DC65C
		public void OnClickEquipRune()
		{
			if (this.viewData.runeToEquip == null)
			{
				return;
			}
			if (this.axieConfig.runes.Contains(this.viewData.runeToEquip.itemId))
			{
				return;
			}
			this.EquipRuneToAxie(this.viewData.runeToEquip.itemId);
			bool flag = true;
			UserItem userItem = GameServerAPI.UserItems.Find(this.viewData.runeToEquip.itemId);
			if (userItem != null)
			{
				flag = ((from x in GameServerAPI.AxieConfigs.Items
				where x.packedId != this.viewData.axieData.PackedId
				select x).Count((AxieConfig x) => x.runes.Contains(this.viewData.runeToEquip.itemId)) + 1 >= userItem.quantity);
			}
			if (flag)
			{
				this.Save(delegate
				{
					this.Hide();
					Action onLastRuneToEquip = this.viewData.onLastRuneToEquip;
					if (onLastRuneToEquip == null)
					{
						return;
					}
					onLastRuneToEquip();
				});
			}
		}

		// Token: 0x06006A31 RID: 27185 RVA: 0x000DE522 File Offset: 0x000DC722
		public void OnClickPutAxieInTeam()
		{
			if (this.axieData != null)
			{
				this.Hide();
				Action<AxieData> onSelectAxie = this.viewData.onSelectAxie;
				if (onSelectAxie == null)
				{
					return;
				}
				onSelectAxie(this.axieData);
			}
		}

		// Token: 0x06006A32 RID: 27186 RVA: 0x000DE550 File Offset: 0x000DC750
		private void Save(Action callback)
		{
			GameServerAPI.Dispatch(FluxActions.UpsertAxieConfig(this.axieData.PackedId, this.axieConfig), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					this.FillConfigData(this.axieConfigOrigin);
					return;
				}
				Action callback2 = callback;
				if (callback2 == null)
				{
					return;
				}
				callback2();
			});
			this.changedCharms = (this.changedRunes = false);
		}

		// Token: 0x06006A33 RID: 27187 RVA: 0x000DE5A8 File Offset: 0x000DC7A8
		public override void Hide()
		{
			this.CheckSaveToLeave(new Action(base.Hide));
		}

		// Token: 0x06006A34 RID: 27188 RVA: 0x000DE5BC File Offset: 0x000DC7BC
		private void CheckSaveToLeave(Action callback)
		{
			if (this.anyChanged)
			{
				this.Save(callback);
				return;
			}
			if (callback != null)
			{
				callback();
			}
		}

		// Token: 0x06006A35 RID: 27189 RVA: 0x000DE5D7 File Offset: 0x000DC7D7
		private void Update()
		{
			if (this.anyChanged)
			{
				this.Save(null);
			}
			this.enhanceAxie.CheckChangeAndUpdateConfig();
		}

		// Token: 0x06006A36 RID: 27190 RVA: 0x000DE5F3 File Offset: 0x000DC7F3
		public void OnClickEvolve()
		{
			Utils.ShowAxieEvolution(this.axieData, new Action(this.OnAxieEvolutionHided));
		}

		// Token: 0x06006A37 RID: 27191 RVA: 0x000DE60C File Offset: 0x000DC80C
		public void OnClickAscend()
		{
			if (AxieTypeUtils.IsRonin(this.axieData.axieType))
			{
				Application.OpenURL(HttpConstants.Current.axp.urlAscendAxie.Replace("{id}", this.axieData.id.ToString()));
			}
		}

		// Token: 0x06006A38 RID: 27192 RVA: 0x000DE65C File Offset: 0x000DC85C
		public void ResetPreviousUpgradeXp()
		{
			AxieLevelInfo byLevel = XPService.GetByLevel((long)this.axieData.xp.currentLevel);
			this.previousUpgradeXp = byLevel.totalAxp + this.axieData.xp.currentXP;
		}

		// Token: 0x06006A39 RID: 27193 RVA: 0x000DE69D File Offset: 0x000DC89D
		private void OnAxieEvolutionHided()
		{
			this.viewData.axieData = GameServerAPI.AxiesData.Find(this.viewData.axieData.PackedId);
			this.FillViewData(this.viewData);
		}

		// Token: 0x06006A3A RID: 27194 RVA: 0x000DE6D0 File Offset: 0x000DC8D0
		private void OnUsePotionBeforeShow()
		{
			this.ResetPreviousUpgradeXp();
		}

		// Token: 0x06006A3B RID: 27195 RVA: 0x000DE6D8 File Offset: 0x000DC8D8
		private void OnUsePotionShowed()
		{
			this.tmpLevelFuture.SafeActive(true);
			this.xpFutureSlider.SafeActive(true);
		}

		// Token: 0x06006A3C RID: 27196 RVA: 0x000DE6F2 File Offset: 0x000DC8F2
		private void OnUsePotionHided()
		{
			this.tmpLevelFuture.SafeActive(false);
			this.xpFutureSlider.SafeActive(false);
			this.ShowFillXp(true);
			this.ResetPreviousUpgradeXp();
		}

		// Token: 0x06006A3D RID: 27197 RVA: 0x000DE71C File Offset: 0x000DC91C
		private void OnUsePotionChanged(int increaseXp)
		{
			AxieLevelInfo byLevel = XPService.GetByLevel((long)this.axieData.xp.currentLevel);
			int totalXp = byLevel.totalAxp + this.axieData.xp.currentXP + increaseXp;
			int xp = this.previousUpgradeXp;
			DOTween.To(() => xp, delegate(int x)
			{
				xp = x;
			}, totalXp, 0.5f).OnUpdate(delegate
			{
				this.SetUpgradeXp(xp);
			}).OnComplete(delegate
			{
				AxieLevelInfo byTotalXP = XPService.GetByTotalXP((long)totalXp);
				bool flag = byTotalXP.axieLevel != this.axieData.xp.currentLevel;
				this.tmpLevelFuture.SafeText(byTotalXP.axieLevel);
				this.tmpLevelFuture.SafeActive(flag);
				this.ShowFillXp(!flag);
			}).Play<TweenerCore<int, int, NoOptions>>();
		}

		// Token: 0x06006A3E RID: 27198 RVA: 0x000DE7C8 File Offset: 0x000DC9C8
		private void SetUpgradeXp(int totalXp)
		{
			AxieLevelInfo byTotalXP = XPService.GetByTotalXP((long)totalXp);
			bool flag = byTotalXP.axieLevel != this.axieData.xp.currentLevel;
			this.xpFutureSlider.SafeValue((float)(totalXp - byTotalXP.totalAxp) / (float)byTotalXP.nextLevelAxp);
			this.previousUpgradeXp = totalXp;
			this.ShowFillXp(!flag);
		}

		// Token: 0x06006A3F RID: 27199 RVA: 0x000DE828 File Offset: 0x000DCA28
		private void ShowFillXp(bool isShow)
		{
			if (Mathf.Approximately(this.xpSliderFill.alpha, 1f) && !isShow)
			{
				this.xpSliderFill.alpha = 0.9f;
				DOTween.To(() => this.xpSliderFill.alpha, delegate(float x)
				{
					this.xpSliderFill.alpha = x;
				}, 0f, 0.3f);
				return;
			}
			if (Mathf.Approximately(this.xpSliderFill.alpha, 0f) && isShow)
			{
				this.xpSliderFill.alpha = 0.1f;
				DOTween.To(() => this.xpSliderFill.alpha, delegate(float x)
				{
					this.xpSliderFill.alpha = x;
				}, 1f, 0.4f);
			}
		}

		// Token: 0x04002A47 RID: 10823
		[Header("General Common")]
		public MorphClassView classView;

		// Token: 0x04002A48 RID: 10824
		public CanvasGroup groupStats;

		// Token: 0x04002A49 RID: 10825
		public CanvasGroup groupCharms;

		// Token: 0x04002A4A RID: 10826
		public Image roninIcon;

		// Token: 0x04002A4B RID: 10827
		public TextMeshProUGUI tmpName;

		// Token: 0x04002A4C RID: 10828
		public TextMeshProUGUI tmpId;

		// Token: 0x04002A4D RID: 10829
		public TextMeshProUGUI tmpHp;

		// Token: 0x04002A4E RID: 10830
		public TextMeshProUGUI tmpEsport;

		// Token: 0x04002A4F RID: 10831
		public Button buttonNext;

		// Token: 0x04002A50 RID: 10832
		public Button buttonPrevious;

		// Token: 0x04002A51 RID: 10833
		public Button buttonSelectAxie;

		// Token: 0x04002A52 RID: 10834
		public Button buttonLevelInfo;

		// Token: 0x04002A53 RID: 10835
		public StatefulButton btnAddRune;

		// Token: 0x04002A54 RID: 10836
		public EnhanceAxieCards enhanceAxie;

		// Token: 0x04002A55 RID: 10837
		public RuneView runeView;

		// Token: 0x04002A56 RID: 10838
		public SpineRenderer spineRenderer;

		// Token: 0x04002A57 RID: 10839
		public BanAxieView banAxieView;

		// Token: 0x04002A58 RID: 10840
		public Toggle toggleFavoriteAxie;

		// Token: 0x04002A59 RID: 10841
		public GameObject runeExpiredBanner;

		// Token: 0x04002A5A RID: 10842
		public ClassBackgrounds classBackgrounds;

		// Token: 0x04002A5B RID: 10843
		public RectTransform[] layoutGroups = new RectTransform[0];

		// Token: 0x04002A5C RID: 10844
		[Header("Quick Equip Rune")]
		public RuneView equipRuneView;

		// Token: 0x04002A5D RID: 10845
		public GameObject titleEquip;

		// Token: 0x04002A5E RID: 10846
		public TextMeshProUGUI txtTitleEquip;

		// Token: 0x04002A5F RID: 10847
		public Button buttonEquipRune;

		// Token: 0x04002A60 RID: 10848
		public Image imageReplaceRune;

		// Token: 0x04002A61 RID: 10849
		public Image imageAddRune;

		// Token: 0x04002A62 RID: 10850
		public Button btnEvolve;

		// Token: 0x04002A63 RID: 10851
		public UIGrayScale grayscaleEvolve;

		// Token: 0x04002A64 RID: 10852
		public UIGrayScale grayscaleUsePotion;

		// Token: 0x04002A65 RID: 10853
		public UIGrayScale grayscaleAscend;

		// Token: 0x04002A66 RID: 10854
		public TooltipSource tooltipEvolve;

		// Token: 0x04002A67 RID: 10855
		public TooltipSource tooltipAscend;

		// Token: 0x04002A68 RID: 10856
		public TooltipSource tooltipUsePotion;

		// Token: 0x04002A69 RID: 10857
		public TMP_Text txtEvolve;

		// Token: 0x04002A6A RID: 10858
		public Image imgEvolveIcon;

		// Token: 0x04002A6B RID: 10859
		public MetamorphPetalView morphPetal;

		// Token: 0x04002A6C RID: 10860
		public MonoBehaviourPool poolTag;

		// Token: 0x04002A6D RID: 10861
		public Transform potentailPointContent;

		// Token: 0x04002A6E RID: 10862
		public RectTransform panelCharms;

		// Token: 0x04002A6F RID: 10863
		public TMP_Text txtDelegation;

		// Token: 0x04002A70 RID: 10864
		public DelegationText delegationText;

		// Token: 0x04002A71 RID: 10865
		private AxieConfig axieConfig;

		// Token: 0x04002A72 RID: 10866
		private AxieConfig axieConfigOrigin;

		// Token: 0x04002A73 RID: 10867
		private bool changedRunes;

		// Token: 0x04002A74 RID: 10868
		private bool changedCharms;

		// Token: 0x04002A75 RID: 10869
		private AxieProfileView.ViewData viewData;

		// Token: 0x04002A76 RID: 10870
		[Header("Upgrade and Evolve")]
		public CanvasGroup xpCanvasGroup;

		// Token: 0x04002A77 RID: 10871
		public NoticeUseXPPotion noticeUseXpPotion;

		// Token: 0x04002A78 RID: 10872
		public NoticeEvolveAxie noticeEvolveAxie;

		// Token: 0x04002A79 RID: 10873
		public UseXpPotionPopup useXpPotion;

		// Token: 0x04002A7A RID: 10874
		public XpCapacityPopup capacityPopup;

		// Token: 0x04002A7B RID: 10875
		public TextMeshProUGUI tmpXp;

		// Token: 0x04002A7C RID: 10876
		public TextMeshProUGUI tmpLevel;

		// Token: 0x04002A7D RID: 10877
		public TextMeshProUGUI tmpLevelFuture;

		// Token: 0x04002A7E RID: 10878
		public Slider xpSlider;

		// Token: 0x04002A7F RID: 10879
		public Slider xpFutureSlider;

		// Token: 0x04002A80 RID: 10880
		public CanvasGroup xpSliderFill;

		// Token: 0x04002A81 RID: 10881
		public Button buttonAscend;

		// Token: 0x04002A82 RID: 10882
		public Button buttonUsePotions;

		// Token: 0x04002A83 RID: 10883
		public Button buttonComingSoon;

		// Token: 0x04002A84 RID: 10884
		private int previousUpgradeXp = -1;

		// Token: 0x02000B2E RID: 2862
		public class ViewData
		{
			// Token: 0x04002A85 RID: 10885
			public AxieData axieData;

			// Token: 0x04002A86 RID: 10886
			public List<AxieData> totalAxies;

			// Token: 0x04002A87 RID: 10887
			public bool isMine = true;

			// Token: 0x04002A88 RID: 10888
			public Action<AxieData> onSelectAxie;

			// Token: 0x04002A89 RID: 10889
			public RuneInfo runeToEquip;

			// Token: 0x04002A8A RID: 10890
			public Action onLastRuneToEquip;

			// Token: 0x04002A8B RID: 10891
			public CharmInfo charmToEquip;

			// Token: 0x04002A8C RID: 10892
			public Action onLastCharmToEquip;
		}
	}
}
