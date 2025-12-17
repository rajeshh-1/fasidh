using System;
using System.Collections;
using System.Linq;
using Axie.Tutorial;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Origin.State;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200083F RID: 2111
	public class InGameMenuPopup : BaseUIView
	{
		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06005D1E RID: 23838 RVA: 0x000AFB40 File Offset: 0x000ADD40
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

		// Token: 0x06005D1F RID: 23839 RVA: 0x000AFB5C File Offset: 0x000ADD5C
		private void Awake()
		{
			if (this.controller == null)
			{
				this.controller = UnityEngine.Object.FindObjectOfType<BattleController>();
			}
		}

		// Token: 0x06005D20 RID: 23840 RVA: 0x000AFB74 File Offset: 0x000ADD74
		public void OnSurenderButtonClicked()
		{
			Env.SurrenderWarning surrenderWarning = HttpConstants.Current.battle.surrenderWarning;
			bool flag = (ulong)this.battleState.Players[this.battleState.myIndex].TotalCardPlayed < (ulong)((long)surrenderWarning.playedCardNo);
			long num = (from x in this.battleState.Fighters
			where (ulong)x.PlayerIndex == (ulong)((long)this.battleState.myIndex) && !x.IsSummon()
			select x).Sum((FighterState x) => (long)((ulong)x.MaxHp));
			bool flag2 = (float)(from x in this.battleState.Fighters
			where (ulong)x.PlayerIndex == (ulong)((long)this.battleState.myIndex) && !x.IsSummon()
			select x).Sum((FighterState x) => (long)((ulong)x.Hp)) / (float)num > surrenderWarning.teamHp;
			bool flag3 = (ulong)this.battleState.TurnNumber < (ulong)((long)surrenderWarning.turnNo);
			flag |= (flag2 && flag3);
			if (this.battleState.Players[1 - this.battleState.myIndex].Info.isBot())
			{
				flag &= surrenderWarning.vsBot;
			}
			flag |= surrenderWarning.alwaysWarn;
			if (surrenderWarning.ignoreModes.Contains(this.battleState.BattleInfo.BattleType))
			{
				flag = false;
			}
			string message = flag ? I2L.confirm_surrender_no_reward : I2L.confirm_surrender;
			string surrender = I2L.surrender;
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, message, false, surrender, delegate(bool isConfirmed)
			{
				if (isConfirmed)
				{
					this.PostCardBattleEvent(CardBattleEventID.OnSurrenderBattle);
					this.Hide();
				}
			}, true);
			SignalHub.Emit<SurrenderSignal>(new SurrenderSignal
			{
				isPVE = this.battleState.PveNodeId.IsSome
			});
		}

		// Token: 0x06005D21 RID: 23841 RVA: 0x000AFD1C File Offset: 0x000ADF1C
		public void OnQuitLiveViewClick()
		{
			this.controller.OnQuitLiveViewConfirm();
		}

		// Token: 0x06005D22 RID: 23842 RVA: 0x000AFD2C File Offset: 0x000ADF2C
		public void OnQuitReplayClick()
		{
			BattleReplayLayer battleReplayLayer = UnityEngine.Object.FindObjectOfType<BattleReplayLayer>();
			if (battleReplayLayer)
			{
				battleReplayLayer.OnQuitButtonClicked();
			}
		}

		// Token: 0x06005D23 RID: 23843 RVA: 0x000AFD50 File Offset: 0x000ADF50
		public void OnShareButtonClick()
		{
			string userId = GameServerAPI.LoginState.userID;
			if (BattleData.instance.liveMode == LiveMode.LiveView)
			{
				userId = (from x in this.battleState.Players
				select x.Info.UserId).FirstOrDefault((string x) => x.isUuid());
			}
			string newValue = DeeplinkUtils.GenerateLinkLiveView(userId);
			Utils.Share(I2L.share_live_battle_link.Replace("{link}", newValue), null, null, Application.productName, "text/plain", true, I2L.live_view_link_copied);
			SignalHub.Emit<ShareLiveViewSignal>(new ShareLiveViewSignal
			{
				isPVE = this.battleState.PveNodeId.IsSome
			});
		}

		// Token: 0x06005D24 RID: 23844 RVA: 0x000AFE18 File Offset: 0x000AE018
		public void OnSettingsButtonClick()
		{
			UnitySingleton<UIManager>.instance.Show("Home/HomeSetting", LayerType.Panel, ViewTransitionType.Active, null, new HomeSettingView.ViewData
			{
				isInBattle = true
			}, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
		}

		// Token: 0x06005D25 RID: 23845 RVA: 0x000AFE50 File Offset: 0x000AE050
		protected override void OnShown()
		{
			base.OnShown();
			if (this.controller == null)
			{
				this.controller = UnityEngine.Object.FindObjectOfType<BattleController>();
			}
			this.menuPnlRect.anchoredPosition = new Vector2(338f, this.menuPnlRect.anchoredPosition.y);
			this.menuPnlRect.DOAnchorPosX(0f, 0.2f, false);
			bool isSome = this.controller.battleState.PveNodeId.IsSome;
			LiveMode liveMode = BattleData.instance.liveMode;
			this.shareLiveviewButton.SafeActive(!isSome && liveMode != LiveMode.Replay && HttpConstants.Current.battle.showShareLiveViewButton);
			this.surrenderButton.SafeActive(liveMode == LiveMode.Live);
			this.quitLiveViewButton.SafeActive(liveMode == LiveMode.LiveView);
			this.quitReplayButton.SafeActive(liveMode == LiveMode.Replay);
			Runner.StartCoroutine(this.CheckTutorial(), this);
		}

		// Token: 0x06005D26 RID: 23846 RVA: 0x000AFF31 File Offset: 0x000AE131
		private IEnumerator CheckTutorial()
		{
			yield return null;
			yield return null;
			bool isPlaying = BattleTutorialManager.isPlaying;
			this.surrenderButton.SafeInteractable(!isPlaying);
			yield break;
		}

		// Token: 0x06005D27 RID: 23847 RVA: 0x000AFF40 File Offset: 0x000AE140
		public override void Hide()
		{
			this.menuPnlRect.DOAnchorPosX(338f, 0.2f, false).OnComplete(delegate
			{
				base.Hide();
			});
		}

		// Token: 0x04001E35 RID: 7733
		[SerializeField]
		private Button surrenderButton;

		// Token: 0x04001E36 RID: 7734
		[SerializeField]
		private Button quitLiveViewButton;

		// Token: 0x04001E37 RID: 7735
		[SerializeField]
		private Button quitReplayButton;

		// Token: 0x04001E38 RID: 7736
		[SerializeField]
		private Button shareLiveviewButton;

		// Token: 0x04001E39 RID: 7737
		[SerializeField]
		private RectTransform menuPnlRect;

		// Token: 0x04001E3A RID: 7738
		private const float hidePosX = 338f;

		// Token: 0x04001E3B RID: 7739
		private const float showPosX = 0f;

		// Token: 0x04001E3C RID: 7740
		private BattleController controller;
	}
}
