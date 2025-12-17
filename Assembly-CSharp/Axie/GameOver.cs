using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie.Toast.Core;
using Axie.Toast.Origin;
using AxieCore.Singleton;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using Origin.State;
using Spine;
using Spine.Unity;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008BF RID: 2239
	public class GameOver : BaseUIView
	{
		// Token: 0x06005FBA RID: 24506 RVA: 0x000B86A4 File Offset: 0x000B68A4
		public static void ShowPopup(BattleController controller, BattleResult battleResult, UnityAction<BaseUIView> showedCallback, System.Action hideCallback)
		{
			UIManager instance = UnitySingleton<UIManager>.instance;
			string viewName = "GameOver";
			LayerType layerType = LayerType.Popup;
			ViewTransitionType transitionType = ViewTransitionType.Active;
			object initData = new GameOver.ViewData
			{
				battleResult = battleResult,
				controller = controller,
				hideCallback = hideCallback
			};
			instance.Show(viewName, layerType, transitionType, showedCallback, initData, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06005FBB RID: 24507 RVA: 0x000B86EC File Offset: 0x000B68EC
		private void OnEnable()
		{
			this.startTime = Time.realtimeSinceStartup;
			this.winBanner.SetActive(false);
			this.loseBanner.SetActive(false);
			this.drawBanner.SetActive(false);
			this.btnNextAction.SafeActive(false);
			this.panelSelectStage.SafeActive(false);
			this.panelImproveTeam.SafeActive(false);
			this.panelRewards.SafeActive(false);
			this.panelAxp.SafeActive(false);
			this.panelButtons.SafeActive(false);
			this.spineRenderers.ForEach(delegate(SpineRenderer x)
			{
				x.SafeActive(false);
			});
			this.tmpAxps.ForEach(delegate(TextMeshProUGUI x)
			{
				x.SafeActive(false);
			});
			this.tmpLimits.ForEach(delegate(TextMeshProUGUI x)
			{
				x.SafeActive(false);
			});
		}

		// Token: 0x06005FBC RID: 24508 RVA: 0x000B87F0 File Offset: 0x000B69F0
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (GameOver.ViewData)initData;
			this.controller = this.viewData.controller;
			this.rewardTitle.SafeActive(false);
		}

		// Token: 0x06005FBD RID: 24509 RVA: 0x000B881C File Offset: 0x000B6A1C
		protected override void OnShown()
		{
			base.StartCoroutine(GameOver.ScheduleGetMyState());
			BattleResultType type = this.viewData.battleResult.type;
			if (type != BattleResultType.Win)
			{
				if (type != BattleResultType.Draw)
				{
					UnitySingleton<AudioManager>.instance.PlayMusic("defeat", false);
				}
				else
				{
					UnitySingleton<AudioManager>.instance.PlayMusic("draw", false);
				}
			}
			else
			{
				UnitySingleton<AudioManager>.instance.PlayMusic("victory", false);
			}
			this.ShowEndGameReason();
			base.StartCoroutine(this.WaitForAnimation(this.viewData.battleResult));
			if (BattleData.instance.liveMode == LiveMode.Live)
			{
				this.CheckShowImproveTeam();
				base.StartCoroutine(this.ShowRewards(delegate
				{
					this.ShowAxpChanges();
					this.SyncUserDataChanges();
					this.SetupButtonNextMatch();
				}));
			}
			else
			{
				this.tapToContinue.SafeActive(false);
				this.panelButtons.SafeActive(true);
			}
			bool isTutorial = BattleType.isTutorial(this.viewData.controller.battleState.BattleInfo.BattleType);
			this.tutorialObjects.ForEach(delegate(GameObject x)
			{
				x.SafeActive(isTutorial);
			});
		}

		// Token: 0x06005FBE RID: 24510 RVA: 0x000B8934 File Offset: 0x000B6B34
		private void ShowEndGameReason()
		{
			this.txtEndReason.SafeActive(false);
			foreach (PlayerState playerState in this.viewData.controller.battleState.Players)
			{
				if (playerState.Afk)
				{
					this.txtEndReason.text = I2L.lost_by_afk;
					this.txtEndReason.SafeActive(true);
					break;
				}
				if (playerState.Surrendered)
				{
					this.txtEndReason.text = I2L.lost_by_surrendered;
					this.txtEndReason.SafeActive(true);
					break;
				}
			}
		}

		// Token: 0x06005FBF RID: 24511 RVA: 0x000B89E8 File Offset: 0x000B6BE8
		private bool ShouldShowAxp()
		{
			if (BattleData.instance.liveMode != LiveMode.Live)
			{
				return false;
			}
			if (this.viewData.controller.battleState.Players[this.viewData.controller.mainViewTeam].Info.UserId != GameServerAPI.ProfileState.userID)
			{
				return false;
			}
			EndBattleData.Data reward = this.viewData.controller.reward;
			return reward != null && reward.axp != null;
		}

		// Token: 0x06005FC0 RID: 24512 RVA: 0x000B8A74 File Offset: 0x000B6C74
		private void ShowAxpChanges()
		{
			if (!this.ShouldShowAxp())
			{
				return;
			}
			BattleState bs = this.viewData.controller.battleState;
			List<FighterState> list = (from x in bs.Fighters
			where x.Info.IsAxie()
			where (ulong)x.PlayerIndex == (ulong)((long)bs.myIndex)
			select x).ToList<FighterState>();
			for (int i = 0; i < this.spineRenderers.Count; i++)
			{
				this.spineRenderers[i].SafeActive(i < list.Count);
				this.tmpAxps[i].SafeActive(i < list.Count);
				this.tmpLimits[i].SafeActive(i < list.Count);
			}
			int num = 0;
			while (num < this.spineRenderers.Count && num < list.Count)
			{
				FighterState fighter = list[num];
				SpineRenderer spineRenderer = this.spineRenderers[num];
				ValueTuple<AxieType, long, string> valueTuple = fighter.Info.Id.UnpackId();
				AxieType item = valueTuple.Item1;
				long item2 = valueTuple.Item2;
				string item3 = valueTuple.Item3;
				string genes = string.IsNullOrEmpty(fighter.Info.GenesMetamorph) ? fighter.Info.Genes : fighter.Info.GenesMetamorph;
				spineRenderer.RenderAsync(new FighterAxieData
				{
					genes = genes,
					axieType = item,
					id = item2,
					userID = item3,
					isMoprhed = list[num].Info.IsMorphed()
				});
				spineRenderer.GetComponent<Button>().AddClickListener(delegate
				{
					this.OnClickAxie(fighter.FighterId);
				});
				EndBattleData.Data reward = this.viewData.controller.reward;
				int valueOrDefault = ((reward != null) ? reward.axp : null).GetValueOrDefault();
				this.tmpAxps[num].SafeText("+" + valueOrDefault.ToString());
				this.tmpAxps[num].SafeColor((valueOrDefault > 0) ? this.colorAxpNormal : this.colorNoAxp);
				AxieData axieData = GameServerAPI.AxiesData.Find(list[num].Info.Id);
				if (axieData != null)
				{
					this.tmpLimits[num].SafeActive(axieData.xp.LimitReached);
				}
				num++;
			}
			if (!HttpConstants.Current.axp.gameOverAXP)
			{
				this.axpWarning.SafeActive(false);
				this.axpTitle.SafeActive(false);
				this.tmpAxps.ForEach(delegate(TextMeshProUGUI x)
				{
					x.SafeActive(false);
				});
				this.tmpLimits.ForEach(delegate(TextMeshProUGUI x)
				{
					x.SafeActive(false);
				});
			}
		}

		// Token: 0x06005FC1 RID: 24513 RVA: 0x000B8D88 File Offset: 0x000B6F88
		private void OnClickAxie(string fighterId)
		{
			if (!this.IsAnimFinished())
			{
				return;
			}
			BattleState bs = this.viewData.controller.battleState;
			List<AxieData> totalAxies = (from x in bs.Fighters
			where (ulong)x.PlayerIndex == (ulong)((long)bs.myIndex)
			where x.Info.IsAxie()
			select GameServerAPI.AxiesData.Find(x.FighterId) into x
			where x != null
			select x).ToList<AxieData>();
			AxieData axieData = GameServerAPI.AxiesData.Find(fighterId);
			AxieProfileView.ViewData initData = new AxieProfileView.ViewData
			{
				axieData = axieData,
				totalAxies = totalAxies
			};
			this.BackToLobbyAndShowView("NewUI/AxieProfile", initData);
		}

		// Token: 0x06005FC2 RID: 24514 RVA: 0x000B8E74 File Offset: 0x000B7074
		private void SetupButtonNextMatch()
		{
			GameOver.<>c__DisplayClass41_0 CS$<>8__locals1 = new GameOver.<>c__DisplayClass41_0();
			CS$<>8__locals1.<>4__this = this;
			if (this.viewData.controller.battleState.BattleInfo.BattleType == "pve")
			{
				return;
			}
			if (BattleData.instance.liveMode != LiveMode.Live)
			{
				return;
			}
			CS$<>8__locals1.gameMode = this.viewData.controller.battleState.gameMode;
			GameModeVisual gameModeVisual;
			HttpConstants.Current.gameModeVisualDictV2.TryGetValue(CS$<>8__locals1.gameMode.stateMode, out gameModeVisual);
			if (CS$<>8__locals1.gameMode == null || string.IsNullOrEmpty((gameModeVisual != null) ? gameModeVisual.nextMatch : null))
			{
				this.btnNextAction.SafeActive(false);
				return;
			}
			this.SetupNextActionButton(new System.Action(CS$<>8__locals1.<SetupButtonNextMatch>g__OnClickNextMatch|0), I2L.SafeGet(gameModeVisual.nextMatch, gameModeVisual.nextMatch, null));
		}

		// Token: 0x06005FC3 RID: 24515 RVA: 0x000B8F48 File Offset: 0x000B7148
		private void SetupNextActionButton(System.Action onClick, string btnTxt)
		{
			this.btnNextAction.onClick.RemoveAllListeners();
			this.btnNextAction.onClick.AddListener(delegate
			{
				System.Action onClick2 = onClick;
				if (onClick2 == null)
				{
					return;
				}
				onClick2();
			});
			this.txtNextAction.SafeText(btnTxt);
			this.btnNextAction.SafeActive(true);
		}

		// Token: 0x06005FC4 RID: 24516 RVA: 0x000B8FA6 File Offset: 0x000B71A6
		private IEnumerator ShowRewards(System.Action callback)
		{
			if (BattleType.hasReward(this.viewData.controller.gameInfo.battleType))
			{
				float begin = Time.realtimeSinceStartup;
				while (this.viewData.controller.reward == null)
				{
					yield return null;
					if (Time.realtimeSinceStartup - begin >= 10f)
					{
						if (!string.IsNullOrEmpty(I2L.battle_reward_timeout))
						{
							ToastManager.Queue(new NotificationToast(I2L.battle_reward_timeout, 4f));
							break;
						}
						break;
					}
				}
			}
			List<UserItem> rewards = this.controller.GetRewards();
			this.rewardTitle.SafeActive(rewards.Count > 0);
			if (rewards.Count > 0)
			{
				Utils.ShowCachedViews<UserItem, ItemView>(this.rewardTemplate, rewards, this.listItemView, delegate(ItemView v, UserItem i)
				{
					v.Setup(i);
				});
			}
			if (callback != null)
			{
				callback();
			}
			yield break;
		}

		// Token: 0x06005FC5 RID: 24517 RVA: 0x000B8FBC File Offset: 0x000B71BC
		private void SyncUserDataChanges()
		{
			if (this.syncUserDataChange)
			{
				return;
			}
			this.syncUserDataChange = true;
			GameServerAPI.Dispatch(FluxActions.GetPlayerStats());
			this.FetchAllItemAndMonitor();
		}

		// Token: 0x06005FC6 RID: 24518 RVA: 0x000B8FE0 File Offset: 0x000B71E0
		private void FetchAllItemAndMonitor()
		{
			GameOver.<FetchAllItemAndMonitor>d__45 <FetchAllItemAndMonitor>d__;
			<FetchAllItemAndMonitor>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<FetchAllItemAndMonitor>d__.<>1__state = -1;
			<FetchAllItemAndMonitor>d__.<>t__builder.Start<GameOver.<FetchAllItemAndMonitor>d__45>(ref <FetchAllItemAndMonitor>d__);
		}

		// Token: 0x06005FC7 RID: 24519 RVA: 0x000B900F File Offset: 0x000B720F
		private IEnumerator WaitForAnimation(BattleResult result)
		{
			yield return new WaitForSeconds(0.5f);
			BattleResultType type = result.type;
			GameObject gameObject;
			if (type != BattleResultType.Win)
			{
				if (type != BattleResultType.Lose)
				{
					gameObject = this.drawBanner;
				}
				else
				{
					gameObject = this.loseBanner;
				}
			}
			else
			{
				gameObject = this.winBanner;
			}
			GameObject gameObject2 = gameObject;
			if (result.isLiveView && result.type != BattleResultType.Draw)
			{
				gameObject2 = this.winBanner;
				AddressBookStateCache.GetProfile(result.winnerId, delegate(IProfileData profile)
				{
					this.winnerInfoGroup.gameObject.SetActive(true);
					this.winnerInfoGroup.alpha = 0f;
					this.winnerInfoGroup.DOFade(1f, 0.2f).SetDelay(0.5f);
					this.txtWinnerName.SafeText((profile != null) ? profile.name : null);
					this.winnerAvatar.Setup(profile);
				});
			}
			gameObject2.SafeActive(true);
			SkeletonGraphic component = gameObject2.GetComponent<SkeletonGraphic>();
			Spine.AnimationState animationState = component.AnimationState;
			if (animationState != null)
			{
				animationState.SetEmptyAnimation(0, 0f);
			}
			Spine.AnimationState animationState2 = component.AnimationState;
			if (animationState2 != null)
			{
				animationState2.SetAnimation(0, "start", false);
			}
			Spine.AnimationState animationState3 = component.AnimationState;
			if (animationState3 != null)
			{
				animationState3.AddAnimation(0, "idle", true, 0f);
			}
			bool flag = BattleType.isTutorial(this.viewData.controller.battleState.BattleInfo.BattleType);
			this.panelRewards.SafeActive(!flag);
			this.tapToContinue.SafeActive(BattleData.instance.liveMode == LiveMode.Live);
			yield break;
		}

		// Token: 0x06005FC8 RID: 24520 RVA: 0x000B9028 File Offset: 0x000B7228
		public void OnShare()
		{
			string userId = (from x in this.viewData.controller.battleState.Players
			select x.Info.UserId).FirstOrDefault((string x) => x.isUuid());
			string newValue = DeeplinkUtils.GenerateLinkReplay(this.viewData.controller.battleState.BattleInfo.BattleUuid, userId);
			Utils.Share(I2L.share_replay_battle_link.Replace("{link}", newValue), null, null, Application.productName, "text/plain", true, I2L.replay_link_copied);
		}

		// Token: 0x06005FC9 RID: 24521 RVA: 0x000B90DB File Offset: 0x000B72DB
		private bool IsAnimFinished()
		{
			return Time.realtimeSinceStartup - this.startTime >= 1.5f;
		}

		// Token: 0x06005FCA RID: 24522 RVA: 0x000B90F3 File Offset: 0x000B72F3
		private void BackToLobby()
		{
			UnityAction unityAction = this.onConfirmed;
			if (unityAction != null)
			{
				unityAction();
			}
			if (BattleData.instance.liveMode == LiveMode.Live)
			{
				this.SyncUserDataChanges();
			}
		}

		// Token: 0x06005FCB RID: 24523 RVA: 0x000B9118 File Offset: 0x000B7318
		public void OnClickBackToLobby()
		{
			if (!this.IsAnimFinished())
			{
				return;
			}
			this.BackToLobby();
		}

		// Token: 0x06005FCC RID: 24524 RVA: 0x000B912C File Offset: 0x000B732C
		[Button]
		public void OnClickNext()
		{
			if (!this.IsAnimFinished())
			{
				return;
			}
			if (BattleType.isTutorial(this.viewData.controller.battleState.BattleInfo.BattleType))
			{
				List<UserItem> rewards = this.controller.GetRewards();
				if (rewards.Count == 0)
				{
					this.BackToLobby();
					return;
				}
				this.Hide();
				UnitySingleton<UIManager>.instance.Show("Home/Rewards", LayerType.Popup, ViewTransitionType.Active, null, new RewardsView.ViewData
				{
					items = rewards,
					onHide = new System.Action(this.BackToLobby)
				}, LayerQueueType.Normal, "", 0.8f, false, null);
				return;
			}
			else
			{
				if (!this.panelRewards.activeSelf && !this.panelButtons.activeSelf)
				{
					this.panelRewards.SetActive(true);
					this.tapToContinue.SafeActive(true);
					return;
				}
				if (!this.panelButtons.activeSelf)
				{
					this.panelButtons.SetActive(true);
					this.tapToContinue.SafeActive(false);
					this.panelRewards.SetActive(!this.ShouldShowAxp());
					this.panelAxp.SetActive(this.ShouldShowAxp());
					return;
				}
				this.BackToLobby();
				return;
			}
		}

		// Token: 0x06005FCD RID: 24525 RVA: 0x000B9246 File Offset: 0x000B7446
		public void OnClickChangeYourTeam()
		{
			if (!this.IsAnimFinished())
			{
				return;
			}
			this.BackToLobbyAndShowView("NewUI/MyTeam", null);
		}

		// Token: 0x06005FCE RID: 24526 RVA: 0x000B925D File Offset: 0x000B745D
		public void OnClickEquipYourAxie()
		{
			if (!this.IsAnimFinished())
			{
				return;
			}
			this.BackToLobbyAndShowView("NewUI/RuneCollection", null);
		}

		// Token: 0x06005FCF RID: 24527 RVA: 0x000B9274 File Offset: 0x000B7474
		public void OnClickCraftRuneCharm()
		{
			if (!this.IsAnimFinished())
			{
				return;
			}
			this.BackToLobbyAndShowView("NewUI/CraftingV2", null);
		}

		// Token: 0x06005FD0 RID: 24528 RVA: 0x000B928B File Offset: 0x000B748B
		private void BackToLobbyAndShowView(string viewName, object initData = null)
		{
			HomeJobSystem.AddJob(HomeBoostrap.ShowView(viewName, initData), HomeJobPriority.ImproveTeam, false);
			this.BackToLobby();
		}

		// Token: 0x06005FD1 RID: 24529 RVA: 0x000B92A4 File Offset: 0x000B74A4
		private void CheckShowImproveTeam()
		{
			if (this.viewData.battleResult.isLiveView || !HttpConstants.Current.battle.showSuggestionImproveTeam)
			{
				return;
			}
			if (BattleType.isTutorial(this.viewData.controller.battleState.BattleInfo.BattleType))
			{
				return;
			}
			if (BattleData.instance.liveMode != LiveMode.Live)
			{
				return;
			}
			this.panelImproveTeam.alpha = 0f;
			if (this.viewData.battleResult.type == BattleResultType.Lose)
			{
				UserItem userItem = GameServerAPI.UserItems.Find("feature_crafting_tutorial");
				bool flag = userItem != null && userItem.quantity > 0;
				if (flag)
				{
					this.panelImproveTeam.DOFade(1f, 0.5f).SetEase(Ease.OutSine).SetDelay(0.5f);
				}
				this.panelImproveTeam.SafeActive(flag);
			}
			if (ClientData.CommonData.IsEsportMode)
			{
				this.panelImproveTeam.SafeActive(false);
			}
		}

		// Token: 0x06005FD2 RID: 24530 RVA: 0x000B9394 File Offset: 0x000B7594
		private void SyncAxieData()
		{
			if (BattleType.isTutorial(this.viewData.controller.battleState.BattleInfo.BattleType))
			{
				return;
			}
			if (BattleData.instance.liveMode != LiveMode.Live)
			{
				return;
			}
			(from x in this.viewData.controller.battleState.Fighters
			where x.Info.IsAxie()
			select x).ForEach(delegate(FighterState x)
			{
				ValueTuple<AxieType, long, string> valueTuple = x.Info.Id.UnpackId();
				AxieType item = valueTuple.Item1;
				long item2 = valueTuple.Item2;
				if (valueTuple.Item3 == GameServerAPI.ProfileState.userID)
				{
					GameServerAPI.Dispatch(FluxActions.GetMyAxie(item, item2));
				}
			});
		}

		// Token: 0x06005FD3 RID: 24531 RVA: 0x000B942E File Offset: 0x000B762E
		private void OnDestroy()
		{
			this.SyncAxieData();
		}

		// Token: 0x06005FD4 RID: 24532 RVA: 0x000B9436 File Offset: 0x000B7636
		private static IEnumerator ScheduleGetMyState()
		{
			WaitForSeconds wait = new WaitForSeconds(4f);
			for (;;)
			{
				GameServerAPI.Dispatch(FluxActions.GetMyState());
				yield return wait;
			}
			yield break;
		}

		// Token: 0x06005FD5 RID: 24533 RVA: 0x000B943E File Offset: 0x000B763E
		protected override void OnBeforeHide()
		{
			GameServerAPI.Dispatch(FluxActions.GetMyState());
		}

		// Token: 0x040020BA RID: 8378
		[Header("General")]
		[SerializeField]
		private GameObject winBanner;

		// Token: 0x040020BB RID: 8379
		[SerializeField]
		private GameObject loseBanner;

		// Token: 0x040020BC RID: 8380
		[SerializeField]
		private GameObject drawBanner;

		// Token: 0x040020BD RID: 8381
		[SerializeField]
		private TextMeshProUGUI txtEndReason;

		// Token: 0x040020BE RID: 8382
		[SerializeField]
		private CanvasGroup panelImproveTeam;

		// Token: 0x040020BF RID: 8383
		[SerializeField]
		[Header("Winner")]
		private CanvasGroup winnerInfoGroup;

		// Token: 0x040020C0 RID: 8384
		[SerializeField]
		private TextMeshProUGUI txtWinnerName;

		// Token: 0x040020C1 RID: 8385
		[SerializeField]
		private UserAvatarView winnerAvatar;

		// Token: 0x040020C2 RID: 8386
		[Header("PvE")]
		[SerializeField]
		private GameObject panelSelectStage;

		// Token: 0x040020C3 RID: 8387
		[SerializeField]
		private Button templateStage;

		// Token: 0x040020C4 RID: 8388
		[SerializeField]
		[Header("Panel Rewards")]
		private GameObject panelRewards;

		// Token: 0x040020C5 RID: 8389
		[SerializeField]
		private GameObject rewardTitle;

		// Token: 0x040020C6 RID: 8390
		[SerializeField]
		private ItemView rewardTemplate;

		// Token: 0x040020C7 RID: 8391
		[SerializeField]
		private GameObject tapToContinue;

		// Token: 0x040020C8 RID: 8392
		[SerializeField]
		[Header("Panel Axp")]
		private GameObject panelAxp;

		// Token: 0x040020C9 RID: 8393
		[SerializeField]
		private GameObject axpTitle;

		// Token: 0x040020CA RID: 8394
		[SerializeField]
		private GameObject axpWarning;

		// Token: 0x040020CB RID: 8395
		[SerializeField]
		private List<SpineRenderer> spineRenderers;

		// Token: 0x040020CC RID: 8396
		[SerializeField]
		private TextMeshProUGUI[] tmpAxps;

		// Token: 0x040020CD RID: 8397
		[SerializeField]
		private TextMeshProUGUI[] tmpLimits;

		// Token: 0x040020CE RID: 8398
		public Color colorAxpNormal;

		// Token: 0x040020CF RID: 8399
		public Color colorNoAxp;

		// Token: 0x040020D0 RID: 8400
		[Header("Panel Buttons")]
		[SerializeField]
		private GameObject panelButtons;

		// Token: 0x040020D1 RID: 8401
		[SerializeField]
		private Button btnNextAction;

		// Token: 0x040020D2 RID: 8402
		[SerializeField]
		private TextMeshProUGUI txtNextAction;

		// Token: 0x040020D3 RID: 8403
		[SerializeField]
		[Header("Tutorial")]
		private GameObject[] tutorialObjects;

		// Token: 0x040020D4 RID: 8404
		public UnityAction onConfirmed;

		// Token: 0x040020D5 RID: 8405
		private List<Button> stageViews;

		// Token: 0x040020D6 RID: 8406
		private readonly List<ItemView> listItemView = new List<ItemView>();

		// Token: 0x040020D7 RID: 8407
		private float startTime;

		// Token: 0x040020D8 RID: 8408
		private GameOver.ViewData viewData;

		// Token: 0x040020D9 RID: 8409
		private bool syncUserDataChange;

		// Token: 0x040020DA RID: 8410
		private BattleController controller;

		// Token: 0x020008C0 RID: 2240
		public class ViewData
		{
			// Token: 0x040020DB RID: 8411
			public BattleResult battleResult;

			// Token: 0x040020DC RID: 8412
			public BattleController controller;

			// Token: 0x040020DD RID: 8413
			public System.Action hideCallback;
		}
	}
}
