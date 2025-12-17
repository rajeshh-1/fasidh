using System;
using System.Collections;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D8A RID: 3466
	public class PvPLoadingView : BaseLoadingView
	{
		// Token: 0x06007754 RID: 30548 RVA: 0x0010A310 File Offset: 0x00108510
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (BaseLoadingView.ViewData)initData;
			BaseLoadingView.ViewData viewData = this.viewData;
			if (((viewData != null) ? viewData.leftTeam : null) != null)
			{
				this.SetLeftTeam(this.viewData.leftTeam);
			}
			BaseLoadingView.ViewData viewData2 = this.viewData;
			if (((viewData2 != null) ? viewData2.rightTeam : null) != null)
			{
				this.SetRightTeam(this.viewData.rightTeam);
				this.isSingleTeam = false;
			}
			else
			{
				this.isSingleTeam = true;
			}
			PvPLoadingView.isJustCancel = false;
		}

		// Token: 0x06007755 RID: 30549 RVA: 0x0010A389 File Offset: 0x00108589
		protected override void OnShown()
		{
			base.OnShown();
			if (this.isSingleTeam)
			{
				this.StartAnim1Team();
				return;
			}
			base.StartCoroutine(this.StartAnim2Team());
		}

		// Token: 0x06007756 RID: 30550 RVA: 0x0010A3AD File Offset: 0x001085AD
		public override void SetLeftTeam(TeamData teamData)
		{
			this.leftTeam.Init(teamData, 1.25f, true, false);
		}

		// Token: 0x06007757 RID: 30551 RVA: 0x0010A3C2 File Offset: 0x001085C2
		public override void SetRightTeam(TeamData teamData)
		{
			this.rightTeam.Init(teamData, 1.25f, false, false);
		}

		// Token: 0x06007758 RID: 30552 RVA: 0x0010A3D7 File Offset: 0x001085D7
		private void OnDisable()
		{
			this.statusFlagRect.DOKill(false);
		}

		// Token: 0x06007759 RID: 30553 RVA: 0x0010A3E8 File Offset: 0x001085E8
		private void StartAnim1Team()
		{
			this.loadingStatusCanvasGroup.transform.localScale = new Vector3(this.loadingStatusStartScale, this.loadingStatusStartScale, this.loadingStatusStartScale);
			this.loadingStatusCanvasGroup.alpha = 0f;
			this.statusFlagRect.offsetMin = new Vector2(0f, this.statusFlagRect.offsetMin.y);
			this.statusFlagRect.offsetMax = new Vector2(0f, this.statusFlagRect.offsetMax.y);
			this.vsTxt.SafeAlpha(0f);
			this.statusFlagRect.SafeActive(false);
			this.leftTeamRect.anchoredPosition = new Vector2(this.startLeftPosX, this.leftTeamRect.anchoredPosition.y);
			this.rightTeamRect.anchoredPosition = new Vector2(this.startRightPosX, this.rightTeamRect.anchoredPosition.y);
		}

		// Token: 0x0600775A RID: 30554 RVA: 0x0010A4DE File Offset: 0x001086DE
		private IEnumerator StartAnim2Team()
		{
			CanvasGroup statusFlagCanvasGroup = this.statusFlagRect.GetComponent<CanvasGroup>();
			statusFlagCanvasGroup.alpha = 1f;
			this.loadingStatusCanvasGroup.transform.localScale = new Vector3(this.loadingStatusStartScale, this.loadingStatusStartScale, this.loadingStatusStartScale);
			this.loadingStatusCanvasGroup.alpha = 1f;
			this.statusFlagRect.offsetMin = new Vector2(0f, this.statusFlagRect.offsetMin.y);
			this.statusFlagRect.offsetMax = new Vector2(0f, this.statusFlagRect.offsetMax.y);
			this.vsTxt.SafeAlpha(0f);
			this.vsTxt.transform.localScale = new Vector3(this.vsStartScale, this.vsStartScale, this.vsStartScale);
			this.statusFlagRect.SafeActive(true);
			yield return new WaitForEndOfFrame();
			float num = this.statusFlagRect.rect.width / 2f;
			this.loadingStatusCanvasGroup.transform.DOScale(new Vector3(1f, 1f, 1f), this.loadingStatusScaleDuration).SetEase(Ease.OutBack);
			this.statusFlagRect.DOAnchorPosX(-num, this.statusFlagMoveDuration, false).SetEase(Ease.Linear).OnComplete(delegate
			{
				statusFlagCanvasGroup.DOFade(0f, this.fadeDuration);
				this.loadingStatusCanvasGroup.DOFade(0f, this.fadeDuration);
			});
			float num2 = num / this.statusFlagMoveDuration;
			this.leftTeamRect.anchoredPosition = new Vector2(this.startLeftPosX, this.leftTeamRect.anchoredPosition.y);
			float num3 = (this.startLeftPosX - this.endLeftPosX) / num2;
			this.leftTeamRect.DOAnchorPosX(this.endLeftPosX, this.statusFlagMoveDuration, false).OnComplete(delegate
			{
			}).SetEase(Ease.Linear);
			this.rightTeamRect.anchoredPosition = new Vector2(this.startRightPosX, this.rightTeamRect.anchoredPosition.y);
			this.rightTeamRect.DOAnchorPosX(this.endRightPosX, this.statusFlagMoveDuration, false).OnComplete(delegate
			{
			}).SetEase(Ease.Linear);
			yield break;
		}

		// Token: 0x0600775B RID: 30555 RVA: 0x0010A4ED File Offset: 0x001086ED
		public override void Cancel()
		{
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("queue_cancel", "queue"));
			base.Cancel();
			PvPLoadingView.isJustCancel = true;
		}

		// Token: 0x04003234 RID: 12852
		[SerializeField]
		private TeamAvatarView leftTeam;

		// Token: 0x04003235 RID: 12853
		[SerializeField]
		private TeamAvatarView rightTeam;

		// Token: 0x04003236 RID: 12854
		[SerializeField]
		private float startLeftPosX;

		// Token: 0x04003237 RID: 12855
		[SerializeField]
		private float endLeftPosX;

		// Token: 0x04003238 RID: 12856
		[SerializeField]
		private float startRightPosX;

		// Token: 0x04003239 RID: 12857
		[SerializeField]
		private float endRightPosX;

		// Token: 0x0400323A RID: 12858
		[SerializeField]
		private RectTransform leftTeamRect;

		// Token: 0x0400323B RID: 12859
		[SerializeField]
		private RectTransform rightTeamRect;

		// Token: 0x0400323C RID: 12860
		[SerializeField]
		private RectTransform statusFlagRect;

		// Token: 0x0400323D RID: 12861
		[SerializeField]
		private float fadeDuration;

		// Token: 0x0400323E RID: 12862
		[SerializeField]
		private float statusFlagMoveDuration;

		// Token: 0x0400323F RID: 12863
		[SerializeField]
		private float loadingStatusStartScale;

		// Token: 0x04003240 RID: 12864
		[SerializeField]
		private float loadingStatusScaleDuration;

		// Token: 0x04003241 RID: 12865
		[SerializeField]
		private CanvasGroup loadingStatusCanvasGroup;

		// Token: 0x04003242 RID: 12866
		[SerializeField]
		private TextMeshProUGUI vsTxt;

		// Token: 0x04003243 RID: 12867
		[SerializeField]
		private float vsStartScale;

		// Token: 0x04003244 RID: 12868
		private bool isSingleTeam;

		// Token: 0x04003245 RID: 12869
		public static bool isJustCancel;
	}
}
