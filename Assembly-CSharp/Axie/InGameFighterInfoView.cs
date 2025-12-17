using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using Home.HomePvE;
using Origin.State;
using SkyMavis.AxieMixer.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000839 RID: 2105
	public class InGameFighterInfoView : InGameFighterInfoDialog
	{
		// Token: 0x06005CFD RID: 23805 RVA: 0x000AECD3 File Offset: 0x000ACED3
		private void OnEnable()
		{
			base.StartCoroutine(this.OnEnableCoroutine());
		}

		// Token: 0x06005CFE RID: 23806 RVA: 0x000AECE2 File Offset: 0x000ACEE2
		private IEnumerator OnEnableCoroutine()
		{
			yield return null;
			foreach (StatusView statusView in this.poolStatuses)
			{
				LayoutRebuilder.MarkLayoutForRebuild(statusView.transform.parent.GetComponent<RectTransform>());
			}
			yield return new WaitForSeconds(0.15f);
			using (List<StatusView>.Enumerator enumerator = this.poolStatuses.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					StatusView statusView2 = enumerator.Current;
					LayoutRebuilder.ForceRebuildLayoutImmediate(statusView2.transform.parent.GetComponent<RectTransform>());
				}
				yield break;
			}
			yield break;
		}

		// Token: 0x06005CFF RID: 23807 RVA: 0x000AECF4 File Offset: 0x000ACEF4
		protected override void OnBeforeShow(object initData)
		{
			FighterState fighterState = initData as FighterState;
			if (fighterState == null)
			{
				return;
			}
			this.fighter = fighterState;
			this._controller = UnityEngine.Object.FindObjectOfType<BattleController>();
			this._battleState = this._controller.battleState;
			this.FillPassiveStatus();
			this.FillStatuses();
			this.FillCards();
			if (this._battleState.BattleInfo.BattleType == "pve")
			{
				base.EnableTimmer = false;
			}
			if (this.fighter.Info.Runes.Count > 0)
			{
				for (int i = 0; i < this.fighter.Info.Runes.Count; i++)
				{
					RuneInfo rune = this.fighter.Info.Runes[i];
					RuneInfo runeInfo = Locator<DataSystem>.Instance.Get<RuneInfos>(null).FirstOrDefault((RuneInfo x) => x.itemId == rune.ItemId);
					if (runeInfo != null)
					{
						this.runeView.SafeActive(true);
						this.runeView.SetupRuneView(runeInfo.Item(), null);
						this.runeView.tmpDescription.text = string.Concat(new string[]
						{
							"<color=#33ee22>",
							runeInfo.Item().LName(),
							"</color> : <color=#FFFFFF>",
							runeInfo.Item().LDesc(),
							"</color>"
						});
					}
					else
					{
						Log.Error("Not found rune with code: " + rune.runeCode, null);
					}
				}
			}
			else if (this.fighter.Info.FighterCode == "Chimera")
			{
				this.runeView.SafeActive(false);
			}
			else
			{
				this.runeView.SafeActive(true);
				this.runeView.rawImage.SafeSprite(this.noRuneTexture);
				this.runeView.StarImg.SafeActive(false);
				this.runeView.tmpDescription.SafeText("<color=#FDE5D2>" + I2L.axie_no_rune + "</color>");
				this.runeView.item = null;
			}
			this.tmpSummon.SafeActive(this.fighter.IsSummon());
			if (this.fighter.IsSummon())
			{
				this.runeView.SafeActive(false);
				TooltipInfos tooltipInfos = Locators.DataSystem.GetTooltipInfos();
				TooltipInfo tooltipInfo = tooltipInfos.Get(this.fighter.Info.Name) ?? tooltipInfos.Get(this.fighter.Info.FighterCode.SnakeCase().Replace("_", " ").ToTitleCase());
				this.tmpSummon.SafeText((tooltipInfo != null) ? tooltipInfo.LDesc().Replace(" | ", "\n") : null);
			}
			this.fighterInfoView.fighterIdText.SafeText(this.fighter.Info.Id);
			this.fighterInfoView.nameText.SafeText(InGameFighterInfoView.GetFighterName(this.fighter));
			this.fighterInfoView.levelText.SafeText(I2L.level.Replace("{x}", Mathf.Max(1, (int)this.fighter.Info.Level).ToString()));
			this.fighterInfoView.hpBar.UpdateHP((int)this.fighter.Hp, (int)this.fighter.MaxHp);
			this.fighterInfoView.hpBar.UpdateShield((int)this.fighter.ShieldPublic);
			this.fighterInfoView.fighterClass.SetClass(this.fighter.Info.GetMorphedOrNormalClass()).ShowFrameMorph(this.fighter.Info.IsClassMorphed());
			this.dynamicAxieFigure.fighterId = this.fighter.FighterId;
			this.dynamicAxieFigure.loadingCircle.SafeActive(true);
			this.dynamicAxieFigure.destroyTick = 0;
			this.dynamicAxieFigure.spine.SafeActive(false);
			float d = 1.4f;
			this.spineRenderer.SafeActive(false);
			this.dynamicAxieFigure.SafeActive(true);
			if (this.fighter.Info.FighterCode == "Axie")
			{
				ValueTuple<AxieType, long, string> valueTuple = this.fighter.Info.Id.UnpackId();
				AxieType item = valueTuple.Item1;
				long item2 = valueTuple.Item2;
				string item3 = valueTuple.Item3;
				bool flag = this.fighter.Info.IsMorphed();
				string genes = flag ? this.fighter.Info.GenesMetamorph : this.fighter.Info.Genes;
				if (item.IsStarter() && flag)
				{
					Locator<Axie2dSpineGenerator>.Instance.RenderAxieAsync(this.dynamicAxieFigure.spine, this.fighter.FighterId, genes, null, delegate(string id, Axie2dBuilderResult result)
					{
						this.<OnBeforeShow>g__onRendered|11_0();
					}, false, "", flag);
				}
				else
				{
					this.spineRenderer.SafeActive(true);
					this.dynamicAxieFigure.SafeActive(false);
					this.spineRenderer.RenderAsync(new AxieCustomRenderData
					{
						genes = genes,
						axieType = item,
						id = item2,
						userID = item3,
						isMoprhed = flag,
						accessoryScale = 100f
					});
				}
			}
			else if (this.fighter.Info.FighterCode == "Chimera")
			{
				Chimera2dSpineFetcher.RenderAsync(this.dynamicAxieFigure.spine, this.fighter.FighterId, delegate(string id, SkeletonAsset asset)
				{
					this.<OnBeforeShow>g__onRendered|11_0();
				});
			}
			else
			{
				d = 1.8f;
				Summoner2dFetcher.RenderAsync(this.dynamicAxieFigure.spine, this.fighter.Info.FighterCode, delegate(string id, SkeletonAsset asset)
				{
					this.<OnBeforeShow>g__onRendered|11_0();
				}, false);
			}
			this.dynamicAxieFigure.transform.localScale = Vector3.one * d;
		}

		// Token: 0x06005D00 RID: 23808 RVA: 0x000AF2CC File Offset: 0x000AD4CC
		private static string GetFighterName(FighterState fighterState)
		{
			if (fighterState.Info.IsChimera())
			{
				string text = I2L.SafeGet("Chimera/chimera.name." + fighterState.Info.Id, null, null);
				if (text.IsOk())
				{
					return text;
				}
			}
			if (!fighterState.Info.IsAxie())
			{
				return fighterState.Info.Name;
			}
			ValueTuple<AxieType, long, string> valueTuple = fighterState.Info.Id.UnpackId();
			AxieType item = valueTuple.Item1;
			long item2 = valueTuple.Item2;
			if (AxieTypeUtils.IsRonin(item))
			{
				AxieData axieData = GameServerAPI.AxiesData.Find(fighterState.Info.Id);
				if (axieData == null)
				{
					return string.Format("Axie #{0}", item2);
				}
				return axieData.Name();
			}
			else
			{
				StarterAxieInfo starterAxieInfo = Locator<DataSystem>.Instance.Get<StarterAxieInfos>(null).Get((int)item2);
				if (starterAxieInfo == null)
				{
					return fighterState.Info.Name;
				}
				return starterAxieInfo.name;
			}
		}

		// Token: 0x06005D01 RID: 23809 RVA: 0x000AF3A8 File Offset: 0x000AD5A8
		private void FillPassiveStatus()
		{
			this._passiveStatus.SafeActive(false);
			if (this.fighter.Info.FighterCode == "Chimera")
			{
				ChimeraInfo chimeraInfo = Locators.DataSystem.Get<ChimeraInfos>(null).Find((ChimeraInfo e) => e.chimeraId == this.fighter.Info.Id);
				if (chimeraInfo != null && chimeraInfo.passiveIcon.IsOk())
				{
					Sprite sprite = Locators.AssetDB.Get<Sprite>(chimeraInfo.passiveIcon);
					string text = Locator<L10NSystem>.Instance.GetText(chimeraInfo.passiveDesc, LanguageCode.none);
					if (text.IsNotOk())
					{
						text = chimeraInfo.passiveDesc;
					}
					this._imgPassiveIcon.SafeSprite(sprite);
					this._txtPassiveDesc.SafeText(text);
					this._passiveStatus.SafeActive(true);
					this.runeView.SafeActive(false);
				}
			}
		}

		// Token: 0x06005D02 RID: 23810 RVA: 0x000AF470 File Offset: 0x000AD670
		private void FillStatuses()
		{
			uint fighterIndex = (uint)this.fighter.FighterIndex;
			List<StatusState> list = (from x in this.fighter.battleState.GetAllStatuses()
			where (x.ShouldShowStacks || x.ShouldShowTurns) && x.AffectedFighterIndices.Contains(fighterIndex)
			select x).ToList<StatusState>();
			list.AddRange(this.fighter.GetRuneStatuses());
			list = list.Where(delegate(StatusState x)
			{
				StatusInfo statusInfo = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(x.Info.statusCode);
				return statusInfo != null && statusInfo.image.IsOk();
			}).ToList<StatusState>();
			int num = 0;
			while (num < this.poolStatuses.Count && num < list.Count)
			{
				StatusView statusView = this.poolStatuses[num];
				statusView.Setup(list[num]);
				statusView.SetTooltipVisible(true);
				statusView.SetupStackAndNameFighterInfo(list.Count, 99);
				num++;
			}
			for (int i = 0; i < this.poolStatuses.Count; i++)
			{
				this.poolStatuses[i].SafeActive(i < list.Count);
			}
		}

		// Token: 0x06005D03 RID: 23811 RVA: 0x000AF574 File Offset: 0x000AD774
		private void FillCards()
		{
			bool flag = this.fighter.Info.FighterCode == "Chimera";
			List<string> list = new List<string>();
			foreach (PlayerState playerState in this._battleState.Players)
			{
				foreach (FighterState fighterState in playerState.Fighters)
				{
					if (fighterState.FighterId == this.fighter.FighterId)
					{
						list = (from x in fighterState.Cards
						select x.uniqueId.ToString() ?? "").ToList<string>();
						break;
					}
				}
				if (list.Count > 0)
				{
					break;
				}
			}
			List<BattleCardInfo> list2 = (from x in list
			select UnitySingleton<BattleCardDictionary>.instance.Find(x) into x
			where x != null && !x.master.IsToolCard()
			orderby (int)x.master.partType
			group x by x.master.abilityId into x
			select x.First<BattleCardInfo>()).ToList<BattleCardInfo>();
			for (int i = 0; i < list2.Count; i++)
			{
				BattleCardInfo battleCardInfo = list2[i];
				if (this.poolCards.Count > i)
				{
					this.poolCards[i].Reset();
					this.poolCards[i].SetBattleCardInfo(battleCardInfo);
					this.poolCards[i].ShowAvatar(false).ShowPart(!this.fighter.ChimeraInfo.IsSome);
					this.poolCards[i].ShowCharmInfo(true);
					this.poolCards[i].ShowOutlineMorph(battleCardInfo.isMorphed && this._battleState.BattleInfo.BattleType != "haunted");
				}
				if (this.partTypeViews.Count > i)
				{
					this.partTypeViews[i].Setup(battleCardInfo.master.partClass, battleCardInfo.master.partType);
				}
			}
			for (int j = 0; j < this.poolCards.Count; j++)
			{
				this.poolCards[j].transform.parent.SafeActive(j < list2.Count);
			}
			for (int k = 0; k < this.partTypeViews.Count; k++)
			{
				this.partTypeViews[k].transform.SafeActive(k < list2.Count && !flag);
			}
		}

		// Token: 0x06005D05 RID: 23813 RVA: 0x000AF8D4 File Offset: 0x000ADAD4
		[CompilerGenerated]
		private void <OnBeforeShow>g__onRendered|11_0()
		{
			this.dynamicAxieFigure.loadingCircle.SafeActive(false);
			this.dynamicAxieFigure.spine.AnimationState.SetAnimation(0, "action/idle/normal", true);
		}

		// Token: 0x04001E1A RID: 7706
		[SerializeField]
		private InGameFighterInfoView.FighterInfoView fighterInfoView;

		// Token: 0x04001E1B RID: 7707
		[SerializeField]
		private RuneView runeView;

		// Token: 0x04001E1C RID: 7708
		[SerializeField]
		private Sprite noRuneTexture;

		// Token: 0x04001E1D RID: 7709
		[SerializeField]
		private TextMeshProUGUI tmpSummon;

		// Token: 0x04001E1E RID: 7710
		[SerializeField]
		private RectTransform _passiveStatus;

		// Token: 0x04001E1F RID: 7711
		[SerializeField]
		private Image _imgPassiveIcon;

		// Token: 0x04001E20 RID: 7712
		[SerializeField]
		private TMP_Text _txtPassiveDesc;

		// Token: 0x04001E21 RID: 7713
		private BattleController _controller;

		// Token: 0x04001E22 RID: 7714
		private BattleState _battleState;

		// Token: 0x0200083A RID: 2106
		[Serializable]
		public class FighterInfoView
		{
			// Token: 0x04001E23 RID: 7715
			public TextMeshProUGUI fighterIdText;

			// Token: 0x04001E24 RID: 7716
			public MorphClassView fighterClass;

			// Token: 0x04001E25 RID: 7717
			public TextMeshProUGUI nameText;

			// Token: 0x04001E26 RID: 7718
			public TextMeshProUGUI levelText;

			// Token: 0x04001E27 RID: 7719
			public FighterHpBar hpBar;
		}
	}
}
