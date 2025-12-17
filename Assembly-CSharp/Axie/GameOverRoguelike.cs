using System;
using System.Collections;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using Spine;
using Spine.Unity;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008CC RID: 2252
	public class GameOverRoguelike : BaseUIView
	{
		// Token: 0x0600600A RID: 24586 RVA: 0x000B99F8 File Offset: 0x000B7BF8
		public static void ShowPopup(BattleResult battleResult, Action closeCallback)
		{
			UnitySingleton<UIManager>.instance.Show("GameOver_Roguelike", LayerType.Popup, ViewTransitionType.Active, null, new GameOverRoguelike.ViewData
			{
				battleResult = battleResult,
				closeCallback = closeCallback
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x0600600B RID: 24587 RVA: 0x000B9A38 File Offset: 0x000B7C38
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			GameOverRoguelike.ViewData viewData = (GameOverRoguelike.ViewData)initData;
			this._battleResult = viewData.battleResult;
			this._closeCallback = viewData.closeCallback;
			this.View.btnHide.SafeInteractable(false);
			this.View.countdown.SafeActive(false);
			this.View.bannerWin.SafeActive(false);
			this.View.bannerLose.SafeActive(false);
			this.View.bannerDraw.SafeActive(false);
			BattleResultType type = this._battleResult.type;
			if (type == BattleResultType.Win)
			{
				UnitySingleton<AudioManager>.instance.PlayMusic("victory", false);
				return;
			}
			if (type != BattleResultType.Lose)
			{
				UnitySingleton<AudioManager>.instance.PlayMusic("draw", false);
				return;
			}
			UnitySingleton<AudioManager>.instance.PlayMusic("defeat", false);
		}

		// Token: 0x0600600C RID: 24588 RVA: 0x000B9B08 File Offset: 0x000B7D08
		protected override void OnShown()
		{
			base.OnShown();
			base.StartCoroutine(this.ShowAnim(this._battleResult.type));
			base.StartCoroutine(this.Countdown(9));
		}

		// Token: 0x0600600D RID: 24589 RVA: 0x000B9B37 File Offset: 0x000B7D37
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
			Action closeCallback = this._closeCallback;
			if (closeCallback == null)
			{
				return;
			}
			closeCallback();
		}

		// Token: 0x0600600E RID: 24590 RVA: 0x000B9B4F File Offset: 0x000B7D4F
		private IEnumerator ShowAnim(BattleResultType resultType)
		{
			yield return new WaitForSeconds(0.1f);
			RectTransform rectTransform;
			if (resultType != BattleResultType.Win)
			{
				if (resultType != BattleResultType.Lose)
				{
					rectTransform = this.View.bannerDraw;
				}
				else
				{
					rectTransform = this.View.bannerLose;
				}
			}
			else
			{
				rectTransform = this.View.bannerWin;
			}
			RectTransform rectTransform2 = rectTransform;
			rectTransform2.SafeActive(true);
			SkeletonGraphic component = rectTransform2.GetComponent<SkeletonGraphic>();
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
			yield break;
		}

		// Token: 0x0600600F RID: 24591 RVA: 0x000B9B65 File Offset: 0x000B7D65
		private IEnumerator Countdown(int seconds)
		{
			WaitForSeconds wait = new WaitForSeconds(1f);
			yield return wait;
			this.View.txtCountdown.text = Utils.FormatTime(seconds, 2, true);
			this.View.btnHide.SafeInteractable(true);
			this.View.countdown.SafeActive(true);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(this.View.imgTimer.transform.DORotate(new Vector3(0f, 0f, -180f), 0.5f, DG.Tweening.RotateMode.LocalAxisAdd));
			sequence.AppendInterval(1f);
			sequence.Append(this.View.imgTimer.transform.DORotate(new Vector3(0f, 0f, -180f), 0.5f, DG.Tweening.RotateMode.LocalAxisAdd));
			sequence.SetLoops(-1);
			sequence.SetTarget(this.View.imgTimer);
			while (seconds > 0)
			{
				yield return wait;
				seconds--;
				this.View.txtCountdown.text = Utils.FormatTime(seconds, 2, true);
			}
			this.Hide();
			yield break;
		}

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x06006010 RID: 24592 RVA: 0x000B9B7B File Offset: 0x000B7D7B
		public GameOverRoguelike.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new GameOverRoguelike.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x04002106 RID: 8454
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002107 RID: 8455
		private BattleResult _battleResult;

		// Token: 0x04002108 RID: 8456
		private Action _closeCallback;

		// Token: 0x04002109 RID: 8457
		private GameOverRoguelike.LinkerView _view;

		// Token: 0x020008CD RID: 2253
		public class ViewData
		{
			// Token: 0x0400210A RID: 8458
			public BattleResult battleResult;

			// Token: 0x0400210B RID: 8459
			public Action closeCallback;
		}

		// Token: 0x020008CE RID: 2254
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06006013 RID: 24595 RVA: 0x000B9B9C File Offset: 0x000B7D9C
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170010EC RID: 4332
			// (get) Token: 0x06006014 RID: 24596 RVA: 0x000B9BAB File Offset: 0x000B7DAB
			public RectTransform bannerWin
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(0);
				}
			}

			// Token: 0x170010ED RID: 4333
			// (get) Token: 0x06006015 RID: 24597 RVA: 0x000B9BB9 File Offset: 0x000B7DB9
			public RectTransform bannerLose
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(1);
				}
			}

			// Token: 0x170010EE RID: 4334
			// (get) Token: 0x06006016 RID: 24598 RVA: 0x000B9BC7 File Offset: 0x000B7DC7
			public RectTransform bannerDraw
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(2);
				}
			}

			// Token: 0x170010EF RID: 4335
			// (get) Token: 0x06006017 RID: 24599 RVA: 0x000B9BD5 File Offset: 0x000B7DD5
			public TextMeshProUGUI txtCountdown
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(3);
				}
			}

			// Token: 0x170010F0 RID: 4336
			// (get) Token: 0x06006018 RID: 24600 RVA: 0x000B9BE3 File Offset: 0x000B7DE3
			public Image imgTimer
			{
				get
				{
					return this._linker.UnsafeGet<Image>(4);
				}
			}

			// Token: 0x170010F1 RID: 4337
			// (get) Token: 0x06006019 RID: 24601 RVA: 0x000B9BF1 File Offset: 0x000B7DF1
			public RectTransform countdown
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(5);
				}
			}

			// Token: 0x170010F2 RID: 4338
			// (get) Token: 0x0600601A RID: 24602 RVA: 0x000B9BFF File Offset: 0x000B7DFF
			public Button btnHide
			{
				get
				{
					return this._linker.UnsafeGet<Button>(6);
				}
			}

			// Token: 0x0400210C RID: 8460
			private ComponentLinker _linker;
		}
	}
}
