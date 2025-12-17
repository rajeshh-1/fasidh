using System;
using System.Collections;
using System.Collections.Generic;
using Axie;
using AxieCore.Singleton;
using AxieMixer.Unity.Helper;
using Core;
using DG.Tweening;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x020000E2 RID: 226
	public class ChooseRoguelikeBuff : BaseUIView
	{
		// Token: 0x060006CB RID: 1739 RVA: 0x00012870 File Offset: 0x00010A70
		public static void ShowPopup(ChooseRoguelikeBuff.ViewData viewData, LayerType layerType = LayerType.Popup)
		{
			UnitySingleton<UIManager>.instance.Show("Battle/ChooseRoguelikeBuff", layerType, ViewTransitionType.Active, null, viewData, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x000128A0 File Offset: 0x00010AA0
		private void Awake()
		{
			this.View.btnNextStage.SetClickListener(new UnityAction(this.OnClick_NextStage));
			this.View.btnGotoMap.SetClickListener(new UnityAction(this.OnClick_GotoMap));
			this.View.btnReroll.SetClickListener(new UnityAction(this.OnClick_Reroll));
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00012904 File Offset: 0x00010B04
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (ChooseRoguelikeBuff.ViewData)initData;
			RoguelikeData roguelikeData = Locators.RoguelikeData;
			int level = this._viewData.level;
			int lastNodeId = roguelikeData.GetMapData(level).LastNodeId;
			if (this._viewData != null)
			{
				this.FillBuffItems(this._viewData.buffData);
				this.FillFighters(this._viewData.fighters);
				this._hasNextNode = (this._viewData.nodeId + 1 <= lastNodeId);
				this._buffViews.ForEach(delegate(BuffItemView v)
				{
					v.View.imgSelected.SafeActive(false);
				});
				this._axieViews.ForEach(delegate(AxieAvatarView v)
				{
					v.View.imgSelected.SafeActive(false);
				});
				bool interactable = this._viewData.buffData.game_buff_candidates.Length == 0;
				this.View.btnNextStage.SafeInteractable(interactable);
				this.View.btnGotoMap.SafeInteractable(interactable);
			}
			this.View.txtBuffDesc.SafeActive(false);
			this.View.txtHint.SafeActive(true);
			Axie.Runner.StartCoroutine(this.RunCountdown(), null);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00012A41 File Offset: 0x00010C41
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			Axie.Runner.StartCoroutine(this.RunCountdown(), null);
			Axie.Runner.StartCoroutine(this.CheckPlayerStats(), null);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00012A64 File Offset: 0x00010C64
		private void FillBuffItems(GauntletChooseBuffData buffData)
		{
			string[] game_buff_candidates = buffData.game_buff_candidates;
			Utils.ShowCachedViews<string, BuffItemView>(this.View.PrefabBuff, game_buff_candidates, this._buffViews, delegate(BuffItemView buffView, string buffId)
			{
				StatusInfo statusInfo = Locators.DataSystem.Get<StatusInfos>(null).Get(buffId);
				buffView.BuffId = buffId;
				buffView.View.tooltipSource.staticText = buffId;
				buffView.View.imgIcon.LoadSpriteAsync((statusInfo != null) ? statusInfo.image : null, null);
				buffView.View.button.SetClickListener(delegate
				{
					this.OnClick_Buff(buffView);
				});
			});
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00012A9C File Offset: 0x00010C9C
		private void FillFighters(List<RoguelikeBuffFighter> fighters)
		{
			fighters.Sort((RoguelikeBuffFighter a, RoguelikeBuffFighter b) => b.position.CompareTo(a.position));
			if (!fighters.IsNullOrEmpty<RoguelikeBuffFighter>())
			{
				Utils.ShowCachedViews<RoguelikeBuffFighter, AxieAvatarView>(this.View.PrefabAxie, fighters, this._axieViews, delegate(AxieAvatarView axieView, RoguelikeBuffFighter data)
				{
					string fighterId = data.fighterId;
					int hp = data.hp;
					int maxHp = data.maxHp;
					AxieFigure graphicAxie = axieView.View.graphicAxie;
					AxieData axieData = GameServerAPI.AxiesData.Find(fighterId);
					if (axieData != null)
					{
						string genes = axieData.genes;
						if (maxHp <= 0)
						{
							AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(fighterId);
							maxHp = AxieUtils.GetMaxHp(axieData, axieConfig);
						}
						axieView.FighterPackedId = fighterId;
						axieView.FighterId = axieData.id;
						axieView.Genes = genes;
						axieView.AxieType = AxieTypeUtils.GetString(axieData.axieType);
						axieView.View.imgHp.SafeActive(hp > 0);
						axieView.View.txtDead.SafeActive(hp <= 0);
						axieView.View.txtHp.SafeText(string.Format("{0}/{1}", hp, maxHp));
						axieView.View.button.SetClickListener(delegate
						{
							this.OnClick_Axie(axieView);
						});
						new AxieFigure.Builder(fighterId, GeneStore.ParseGene(genes)).SetScale(30f).Build(graphicAxie);
						return;
					}
					axieView.SafeActive(false);
				});
			}
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00012AF9 File Offset: 0x00010CF9
		private IEnumerator RunCountdown()
		{
			this.View.imgTimer.DOKill(false);
			this.View.cvgSelecting.interactable = true;
			Sequence sequence = DOTween.Sequence();
			sequence.Append(this.View.imgTimer.transform.DORotate(new Vector3(0f, 0f, -180f), 0.5f, RotateMode.LocalAxisAdd));
			sequence.AppendInterval(1f);
			sequence.Append(this.View.imgTimer.transform.DORotate(new Vector3(0f, 0f, -180f), 0.5f, RotateMode.LocalAxisAdd));
			sequence.SetLoops(-1);
			sequence.SetTarget(this.View.imgTimer);
			int countdown = (int)HttpConstants.Current.roguelike.chooseBuffTimeout;
			WaitForSeconds wait = new WaitForSeconds(1f);
			while (countdown > 0)
			{
				this.View.txtCountdown.SafeText(Utils.FormatTime(countdown, 2, true));
				yield return wait;
				countdown--;
			}
			this.View.cvgSelecting.interactable = false;
			this.Hide();
			yield break;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00012B08 File Offset: 0x00010D08
		private void OnClick_Buff(BuffItemView buffView)
		{
			this._selectedBuffView = buffView;
			this._buffViews.ForEach(delegate(BuffItemView v)
			{
				bool flag2 = v == buffView;
				v.View.button.interactable = !flag2;
				v.View.imgSelected.SafeActive(flag2);
			});
			StatusInfo statusInfo = Locators.DataSystem.Get<StatusInfos>(null).Get(this._selectedBuffView.BuffId);
			this.View.txtBuffDesc.text = ((statusInfo != null) ? statusInfo.LDesc() : null);
			this.View.txtBuffDesc.SafeActive(true);
			this.View.txtHint.SafeActive(false);
			bool flag = this._viewData.buffData.game_buff_candidates.Length == 0 || (this._selectedBuffView != null && this._selectedAxieView != null);
			this.View.btnNextStage.SafeInteractable(this._hasNextNode && flag);
			this.View.btnGotoMap.SafeInteractable(flag);
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00012C00 File Offset: 0x00010E00
		private void OnClick_Axie(AxieAvatarView axieView)
		{
			this._selectedAxieView = axieView;
			this._axieViews.ForEach(delegate(AxieAvatarView v)
			{
				bool flag2 = v == axieView;
				v.View.button.interactable = !flag2;
				v.View.imgSelected.SafeActive(flag2);
			});
			bool flag = this._viewData.buffData.game_buff_candidates.Length == 0 || (this._selectedBuffView != null && this._selectedAxieView != null);
			this.View.btnNextStage.SafeInteractable(this._hasNextNode && flag);
			this.View.btnGotoMap.SafeInteractable(flag);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00012CA0 File Offset: 0x00010EA0
		private void OnClick_GotoMap()
		{
			this._nextAction = ChooseRoguelikeBuff.NextAction.GotoMap;
			if (!(this._selectedBuffView != null) || !(this._selectedAxieView != null))
			{
				this.Hide();
				return;
			}
			string axieType = this._selectedAxieView.AxieType;
			long fighterId = this._selectedAxieView.FighterId;
			string buffId = this._selectedBuffView.BuffId;
			Action<RequestJson> requester = this._viewData.requester;
			if (requester == null)
			{
				return;
			}
			requester(RequestJsons.ChooseRoguelikeBuff(buffId, fighterId, axieType));
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00012D18 File Offset: 0x00010F18
		private void OnClick_NextStage()
		{
			this._nextAction = ChooseRoguelikeBuff.NextAction.NextStage;
			if (!(this._selectedBuffView != null) || !(this._selectedAxieView != null))
			{
				this.Hide();
				return;
			}
			string axieType = this._selectedAxieView.AxieType;
			long fighterId = this._selectedAxieView.FighterId;
			string buffId = this._selectedBuffView.BuffId;
			Action<RequestJson> requester = this._viewData.requester;
			if (requester == null)
			{
				return;
			}
			requester(RequestJsons.ChooseRoguelikeBuff(buffId, fighterId, axieType));
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00012D90 File Offset: 0x00010F90
		private void OnClick_Reroll()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup("Info", "Unimplemented", true, null, true);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00012DAA File Offset: 0x00010FAA
		private IEnumerator CheckPlayerStats()
		{
			ChooseRoguelikeBuff.<>c__DisplayClass22_0 CS$<>8__locals1 = new ChooseRoguelikeBuff.<>c__DisplayClass22_0();
			UnitySingleton<UIManager>.instance.ShowLoading("delay_get_player_stats", -1f, null);
			CS$<>8__locals1.battleStats = GameServerAPI.PlayerStats.pveBattleStats;
			PlayerStats.PveBattleStats battleStats = CS$<>8__locals1.battleStats;
			int oldPveStage = (battleStats != null) ? battleStats.pveStage : 0;
			int num;
			for (int i = 0; i < 10; i = num)
			{
				ChooseRoguelikeBuff.<>c__DisplayClass22_1 CS$<>8__locals2 = new ChooseRoguelikeBuff.<>c__DisplayClass22_1();
				CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
				CS$<>8__locals2.finish = false;
				CS$<>8__locals2.newStage = 0;
				yield return new WaitForSeconds(1f);
				GameServerAPI.Dispatch(FluxActions.GetPlayerStats(), delegate(FluxAction fluxAction)
				{
					CS$<>8__locals2.finish = true;
					CS$<>8__locals2.CS$<>8__locals1.battleStats = GameServerAPI.PlayerStats.pveBattleStats;
					PlayerStats.PveBattleStats battleStats2 = CS$<>8__locals2.CS$<>8__locals1.battleStats;
					CS$<>8__locals2.newStage = ((battleStats2 != null) ? battleStats2.pveStage : 0);
				});
				yield return new WaitUntil(() => CS$<>8__locals2.finish);
				if (oldPveStage != CS$<>8__locals2.newStage)
				{
					break;
				}
				CS$<>8__locals2 = null;
				num = i + 1;
			}
			UnitySingleton<UIManager>.instance.HideLoading("delay_get_player_stats");
			Action closeCallback = this._viewData.closeCallback;
			if (closeCallback != null)
			{
				closeCallback();
			}
			yield break;
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00012DB9 File Offset: 0x00010FB9
		public ChooseRoguelikeBuff.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new ChooseRoguelikeBuff.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x040003EA RID: 1002
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040003EB RID: 1003
		private ChooseRoguelikeBuff.ViewData _viewData;

		// Token: 0x040003EC RID: 1004
		private bool _hasNextNode;

		// Token: 0x040003ED RID: 1005
		private BuffItemView _selectedBuffView;

		// Token: 0x040003EE RID: 1006
		private AxieAvatarView _selectedAxieView;

		// Token: 0x040003EF RID: 1007
		private ChooseRoguelikeBuff.NextAction _nextAction = ChooseRoguelikeBuff.NextAction.GotoMap;

		// Token: 0x040003F0 RID: 1008
		private List<BuffItemView> _buffViews = new List<BuffItemView>();

		// Token: 0x040003F1 RID: 1009
		private List<AxieAvatarView> _axieViews = new List<AxieAvatarView>();

		// Token: 0x040003F2 RID: 1010
		private ChooseRoguelikeBuff.LinkerView _view;

		// Token: 0x020000E3 RID: 227
		public class ViewData
		{
			// Token: 0x040003F3 RID: 1011
			public int level;

			// Token: 0x040003F4 RID: 1012
			public int nodeId;

			// Token: 0x040003F5 RID: 1013
			public GauntletChooseBuffData buffData;

			// Token: 0x040003F6 RID: 1014
			public List<RoguelikeBuffFighter> fighters;

			// Token: 0x040003F7 RID: 1015
			public Action<RequestJson> requester;

			// Token: 0x040003F8 RID: 1016
			public Action closeCallback;
		}

		// Token: 0x020000E4 RID: 228
		private enum NextAction
		{
			// Token: 0x040003FA RID: 1018
			NextStage,
			// Token: 0x040003FB RID: 1019
			GotoMap
		}

		// Token: 0x020000E5 RID: 229
		[Serializable]
		public class LinkerView
		{
			// Token: 0x060006DD RID: 1757 RVA: 0x0001300B File Offset: 0x0001120B
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17000322 RID: 802
			// (get) Token: 0x060006DE RID: 1758 RVA: 0x0001301A File Offset: 0x0001121A
			public RectTransform tfBuffGroup
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(0);
				}
			}

			// Token: 0x17000323 RID: 803
			// (get) Token: 0x060006DF RID: 1759 RVA: 0x00013028 File Offset: 0x00011228
			public BuffItemView PrefabBuff
			{
				get
				{
					return this._linker.UnsafeGet<BuffItemView>(1);
				}
			}

			// Token: 0x17000324 RID: 804
			// (get) Token: 0x060006E0 RID: 1760 RVA: 0x00013036 File Offset: 0x00011236
			public RectTransform tfRerollGroup
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(2);
				}
			}

			// Token: 0x17000325 RID: 805
			// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00013044 File Offset: 0x00011244
			public TextMeshProUGUI txtRerollPrice
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(3);
				}
			}

			// Token: 0x17000326 RID: 806
			// (get) Token: 0x060006E2 RID: 1762 RVA: 0x00013052 File Offset: 0x00011252
			public Button btnReroll
			{
				get
				{
					return this._linker.UnsafeGet<Button>(4);
				}
			}

			// Token: 0x17000327 RID: 807
			// (get) Token: 0x060006E3 RID: 1763 RVA: 0x00013060 File Offset: 0x00011260
			public Button btnNextStage
			{
				get
				{
					return this._linker.UnsafeGet<Button>(5);
				}
			}

			// Token: 0x17000328 RID: 808
			// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0001306E File Offset: 0x0001126E
			public TextMeshProUGUI txtBuffDesc
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(6);
				}
			}

			// Token: 0x17000329 RID: 809
			// (get) Token: 0x060006E5 RID: 1765 RVA: 0x0001307C File Offset: 0x0001127C
			public AxieAvatarView PrefabAxie
			{
				get
				{
					return this._linker.UnsafeGet<AxieAvatarView>(7);
				}
			}

			// Token: 0x1700032A RID: 810
			// (get) Token: 0x060006E6 RID: 1766 RVA: 0x0001308A File Offset: 0x0001128A
			public Button btnGotoMap
			{
				get
				{
					return this._linker.UnsafeGet<Button>(8);
				}
			}

			// Token: 0x1700032B RID: 811
			// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00013098 File Offset: 0x00011298
			public TextMeshProUGUI txtCountdown
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(9);
				}
			}

			// Token: 0x1700032C RID: 812
			// (get) Token: 0x060006E8 RID: 1768 RVA: 0x000130A7 File Offset: 0x000112A7
			public CanvasGroup cvgSelecting
			{
				get
				{
					return this._linker.UnsafeGet<CanvasGroup>(10);
				}
			}

			// Token: 0x1700032D RID: 813
			// (get) Token: 0x060006E9 RID: 1769 RVA: 0x000130B6 File Offset: 0x000112B6
			public Image imgTimer
			{
				get
				{
					return this._linker.UnsafeGet<Image>(11);
				}
			}

			// Token: 0x1700032E RID: 814
			// (get) Token: 0x060006EA RID: 1770 RVA: 0x000130C5 File Offset: 0x000112C5
			public TextMeshProUGUI txtHint
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(12);
				}
			}

			// Token: 0x040003FC RID: 1020
			private ComponentLinker _linker;
		}
	}
}
