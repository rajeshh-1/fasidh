using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000899 RID: 2201
	public class CardViewHighlightController : MonoBehaviour
	{
		// Token: 0x06005EE7 RID: 24295 RVA: 0x000B5DF8 File Offset: 0x000B3FF8
		private void Awake()
		{
			using (List<CardView>.Enumerator enumerator = this._cardViews.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CardView cardView = enumerator.Current;
					cardView.gameObject.AddComponent<GraphicRaycaster>();
					HoverEventReceiver hoverEventReceiver = cardView.gameObject.AddComponent<HoverEventReceiver>();
					hoverEventReceiver.OnEnter = delegate(object _)
					{
						this.OnPointerEnter(cardView);
					};
					hoverEventReceiver.OnExit = delegate(object _)
					{
						this.OnPointerExit(cardView);
					};
				}
			}
		}

		// Token: 0x06005EE8 RID: 24296 RVA: 0x000B5E9C File Offset: 0x000B409C
		private void OnPointerEnter(CardView cardView)
		{
			DOTween.Kill(cardView, false);
			cardView.TFRoot.DOAnchorPosY(this._offsetY, this._duration, false).SetEase(Ease.OutSine).SetTarget(cardView);
			cardView.transform.DOScale(this._scale, this._duration).SetEase(Ease.OutSine).SetTarget(cardView);
			Canvas component = cardView.GetComponent<Canvas>();
			component.overrideSorting = true;
			component.sortingLayerID = SortingLayer.NameToID("UI");
			component.sortingOrder = this._sortingOrder;
		}

		// Token: 0x06005EE9 RID: 24297 RVA: 0x000B5F24 File Offset: 0x000B4124
		private void OnPointerExit(CardView cardView)
		{
			DOTween.Kill(cardView, false);
			cardView.TFRoot.DOAnchorPosY(0f, this._duration, false).SetEase(Ease.OutSine).SetTarget(cardView);
			cardView.transform.DOScale(1f, this._duration).SetEase(Ease.OutSine).SetTarget(cardView);
			cardView.GetComponent<Canvas>().overrideSorting = false;
		}

		// Token: 0x04002020 RID: 8224
		[SerializeField]
		private List<CardView> _cardViews;

		// Token: 0x04002021 RID: 8225
		[SerializeField]
		private float _offsetY;

		// Token: 0x04002022 RID: 8226
		[SerializeField]
		private float _scale;

		// Token: 0x04002023 RID: 8227
		[SerializeField]
		private float _duration;

		// Token: 0x04002024 RID: 8228
		[SerializeField]
		private int _sortingOrder;
	}
}
