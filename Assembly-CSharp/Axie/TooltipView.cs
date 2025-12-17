using System;
using System.Collections.Generic;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x020010AE RID: 4270
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(TooltipLayout))]
	public class TooltipView : MonoBehaviour
	{
		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x0600830E RID: 33550 RVA: 0x0012D94C File Offset: 0x0012BB4C
		// (set) Token: 0x0600830F RID: 33551 RVA: 0x0012D954 File Offset: 0x0012BB54
		public bool IsShowingCard { get; set; }

		// Token: 0x170016BF RID: 5823
		// (get) Token: 0x06008310 RID: 33552 RVA: 0x0012D95D File Offset: 0x0012BB5D
		// (set) Token: 0x06008311 RID: 33553 RVA: 0x0012D965 File Offset: 0x0012BB65
		public bool IsShowingTip { get; set; }

		// Token: 0x170016C0 RID: 5824
		// (get) Token: 0x06008312 RID: 33554 RVA: 0x0012D96E File Offset: 0x0012BB6E
		public bool IsShowing
		{
			get
			{
				return this.IsShowingTip || this.IsShowingCard;
			}
		}

		// Token: 0x170016C1 RID: 5825
		// (get) Token: 0x06008313 RID: 33555 RVA: 0x0012D980 File Offset: 0x0012BB80
		// (set) Token: 0x06008314 RID: 33556 RVA: 0x0012D988 File Offset: 0x0012BB88
		public TooltipSource CurrentSource { get; set; }

		// Token: 0x170016C2 RID: 5826
		// (get) Token: 0x06008315 RID: 33557 RVA: 0x0012D991 File Offset: 0x0012BB91
		public TooltipProvider Provider
		{
			get
			{
				return TooltipProvider.Default;
			}
		}

		// Token: 0x170016C3 RID: 5827
		// (get) Token: 0x06008316 RID: 33558 RVA: 0x0012D998 File Offset: 0x0012BB98
		public static TooltipView instance
		{
			get
			{
				if (TooltipView._instance == null || TooltipView._instance.gameObject == null)
				{
					TooltipView._instance = UnityEngine.Object.FindObjectOfType<TooltipView>();
				}
				return TooltipView._instance;
			}
		}

		// Token: 0x06008317 RID: 33559 RVA: 0x0012D9C8 File Offset: 0x0012BBC8
		protected void Awake()
		{
			this._tooltipLayout = base.GetComponent<TooltipLayout>();
			this._refTooltipText.gameObject.SetActive(false);
			this._refCard.gameObject.SafeActive(false);
			this._poolCards = new MonoPool<CardView>(() => UnityEngine.Object.Instantiate<CardView>(this._refCard, this._cardContent));
			this._poolText = new MonoPool<TMP_Text>(() => UnityEngine.Object.Instantiate<TMP_Text>(this._refTooltipText, this._tipContent));
			this.HideTooltip();
		}

		// Token: 0x06008318 RID: 33560 RVA: 0x0012D998 File Offset: 0x0012BB98
		public static TooltipView getInstance()
		{
			if (TooltipView._instance == null || TooltipView._instance.gameObject == null)
			{
				TooltipView._instance = UnityEngine.Object.FindObjectOfType<TooltipView>();
			}
			return TooltipView._instance;
		}

		// Token: 0x06008319 RID: 33561 RVA: 0x0012DA38 File Offset: 0x0012BC38
		public void ShowTooltip(TooltipSource source)
		{
			if (source == null)
			{
				return;
			}
			if (this.recentSources.IndexOf(source) < 0)
			{
				this.recentSources.Add(source);
			}
			if (Application.isMobilePlatform && this.IsShowing && this.CurrentSource != null)
			{
				return;
			}
			this.CurrentSource = source;
			List<CardInfo> list = (this.Provider != null) ? this.Provider.GetTooltipCard(source) : new List<CardInfo>();
			List<string> list2 = (this.Provider != null) ? this.Provider.GetTooltipText(source) : new List<string>();
			if (list2.Count == 0 && source.staticText.IsOk())
			{
				list2 = new List<string>
				{
					source.staticText
				};
			}
			list2.RemoveAll((string x) => !x.IsOk());
			this.IsShowingTip = (list2.Count > 0);
			this.IsShowingCard = (list.Count > 0);
			this.ShowUI(list2, list, source);
		}

		// Token: 0x0600831A RID: 33562 RVA: 0x0012DB48 File Offset: 0x0012BD48
		private void ShowUI(List<string> tips, List<CardInfo> cardInfos, TooltipSource source)
		{
			TooltipSide side = (source.side == TooltipSide.Auto) ? TooltipSide.Left : source.side;
			TooltipOrder order = source.order;
			bool prefferedSingleColumn = source.prefferedSingleColumn;
			float endValue = (float)((tips.Count > 0 || cardInfos.Count > 0) ? 1 : 0);
			this._tipRoot.SafeActive(tips.Count > 0);
			this._cardRoot.SafeActive(cardInfos.Count > 0);
			this._group.transform.localScale = Vector3.one * 0.85f;
			this._group.alpha = 0f;
			this.DOKill(false);
			DOTween.Sequence().Append(this._group.DOFade(endValue, 0.15f).SetEase(Ease.InOutSine)).Join(this._group.transform.DOScale(1f, 0.1f).SetEase(Ease.InOutSine)).SetTarget(this);
			if (source.side == TooltipSide.Auto)
			{
				side = ((RectTransformUtility.WorldToScreenPoint(Camera.main, source.transform.position).x < (float)Screen.width * 0.5f) ? TooltipSide.Right : TooltipSide.Left);
			}
			this._poolText.ReleaseActiveItems();
			this._poolCards.ReleaseActiveItems();
			for (int i = 0; i < tips.Count; i++)
			{
				TMP_Text tmp_Text = this._poolText.Get();
				tmp_Text.text = tips[i];
				tmp_Text.transform.SetSiblingIndex(i);
			}
			for (int j = 0; j < cardInfos.Count; j++)
			{
				CardView cardView = this._poolCards.Get();
				cardView.SetCardInfo(cardInfos[j], null);
				cardView.Resize(source.cardScale);
				cardView.transform.SetSiblingIndex(j);
			}
			this.RebuildLayout_ForChildren_Immediate(this._cardRoot);
			this.RebuildLayout_ForChildren_Immediate(this._tipRoot);
			this._tooltipLayout.Source = source;
			this._tooltipLayout.PrefferedSingleColumn = prefferedSingleColumn;
			this._tooltipLayout.SetWidth(source.width);
			this._tooltipLayout.SetSide(side);
			this._tooltipLayout.SetOrder(order);
			this._tooltipLayout.SetupLayout();
		}

		// Token: 0x0600831B RID: 33563 RVA: 0x0012DD6C File Offset: 0x0012BF6C
		public void HideTooltip()
		{
			this.Hide();
			if (this.recentSources.Count > 0)
			{
				TooltipSource tooltipSource = this.recentSources[this.recentSources.Count - 1];
				this.recentSources.RemoveAt(this.recentSources.Count - 1);
				if (tooltipSource.isActiveAndEnabled)
				{
					this.ShowTooltip(tooltipSource);
				}
			}
		}

		// Token: 0x0600831C RID: 33564 RVA: 0x0012DDD0 File Offset: 0x0012BFD0
		private void Hide()
		{
			this.recentSources.Remove(this.CurrentSource);
			this.IsShowingTip = false;
			this.IsShowingCard = false;
			this.CurrentSource = null;
			this._group.alpha = 0f;
			this._tipRoot.SafeActive(false);
			this._cardRoot.SafeActive(false);
			if (this._tooltipLayout != null)
			{
				this._tooltipLayout.Source = null;
			}
			MonoPool<TMP_Text> poolText = this._poolText;
			if (poolText != null)
			{
				poolText.ReleaseActiveItems();
			}
			MonoPool<CardView> poolCards = this._poolCards;
			if (poolCards == null)
			{
				return;
			}
			poolCards.ReleaseActiveItems();
		}

		// Token: 0x0600831D RID: 33565 RVA: 0x0012DE67 File Offset: 0x0012C067
		public void RemoveSourceAndHideIfNeed(TooltipSource source)
		{
			this.recentSources.Remove(source);
			if (this.recentSources.Count == 0)
			{
				this.Hide();
			}
		}

		// Token: 0x04003CA5 RID: 15525
		private static TooltipView _instance;

		// Token: 0x04003CA6 RID: 15526
		[SerializeField]
		private TMP_Text _refTooltipText;

		// Token: 0x04003CA7 RID: 15527
		[SerializeField]
		private CardView _refCard;

		// Token: 0x04003CA8 RID: 15528
		[SerializeField]
		private CanvasGroup _group;

		// Token: 0x04003CA9 RID: 15529
		[SerializeField]
		private RectTransform _tipRoot;

		// Token: 0x04003CAA RID: 15530
		[SerializeField]
		private RectTransform _tipContent;

		// Token: 0x04003CAB RID: 15531
		[SerializeField]
		private RectTransform _cardRoot;

		// Token: 0x04003CAC RID: 15532
		[SerializeField]
		private RectTransform _cardContent;

		// Token: 0x04003CAD RID: 15533
		private TooltipLayout _tooltipLayout;

		// Token: 0x04003CAE RID: 15534
		private MonoPool<TMP_Text> _poolText;

		// Token: 0x04003CAF RID: 15535
		private MonoPool<CardView> _poolCards;

		// Token: 0x04003CB0 RID: 15536
		private List<TooltipSource> recentSources = new List<TooltipSource>();
	}
}
