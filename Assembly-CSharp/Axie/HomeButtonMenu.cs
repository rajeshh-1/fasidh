using System;
using Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000BF7 RID: 3063
	public class HomeButtonMenu : MonoBehaviour
	{
		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x06006E06 RID: 28166 RVA: 0x000E9E2C File Offset: 0x000E802C
		public Button BtnMenu
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x06006E07 RID: 28167 RVA: 0x000E9E3A File Offset: 0x000E803A
		public CanvasGroup ExpandCanvasGroup
		{
			get
			{
				return this._linker.UnsafeGet<CanvasGroup>(1);
			}
		}

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x06006E08 RID: 28168 RVA: 0x000E9E48 File Offset: 0x000E8048
		public LayoutElement ExpandSpace
		{
			get
			{
				return this._linker.UnsafeGet<LayoutElement>(2);
			}
		}

		// Token: 0x06006E09 RID: 28169 RVA: 0x000E9E56 File Offset: 0x000E8056
		private void Awake()
		{
			this.BtnMenu.AddClickListener(new UnityAction(this.OnMenuClicked));
			this.CollapseButtons(false);
		}

		// Token: 0x06006E0A RID: 28170 RVA: 0x000E9E76 File Offset: 0x000E8076
		private void OnMenuClicked()
		{
			if (this._isExpanding)
			{
				this.CollapseButtons(true);
				return;
			}
			this.ExpandButtons(true);
		}

		// Token: 0x06006E0B RID: 28171 RVA: 0x000E9E90 File Offset: 0x000E8090
		private void ExpandButtons(bool animation)
		{
			this._isExpanding = true;
			this.ExpandCanvasGroup.interactable = true;
			this.ExpandCanvasGroup.blocksRaycasts = true;
			if (animation)
			{
				DOTween.Kill(this, false);
				this.ExpandCanvasGroup.DOFade(1f, this._expandDuration).SetTarget(this);
				this.ExpandSpace.DOPreferredSize(new Vector2(0f, (float)this._expandSpaceHeight), this._expandDuration, false).SetEase(Ease.OutSine).SetTarget(this);
				return;
			}
			this.ExpandCanvasGroup.alpha = 1f;
			this.ExpandSpace.preferredHeight = (float)this._expandSpaceHeight;
		}

		// Token: 0x06006E0C RID: 28172 RVA: 0x000E9F38 File Offset: 0x000E8138
		private void CollapseButtons(bool animation)
		{
			this._isExpanding = false;
			this.ExpandCanvasGroup.interactable = false;
			this.ExpandCanvasGroup.blocksRaycasts = false;
			if (animation)
			{
				DOTween.Kill(this, false);
				this.ExpandCanvasGroup.DOFade(0f, this._collapseDuration).SetTarget(this);
				this.ExpandSpace.DOPreferredSize(new Vector2(0f, (float)this._collapseSpaceHeight), this._collapseDuration, false).SetTarget(this);
				return;
			}
			this.ExpandCanvasGroup.alpha = 0f;
			this.ExpandSpace.preferredHeight = 0f;
		}

		// Token: 0x04002CE1 RID: 11489
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002CE2 RID: 11490
		[SerializeField]
		private int _expandSpaceHeight;

		// Token: 0x04002CE3 RID: 11491
		[SerializeField]
		private int _collapseSpaceHeight;

		// Token: 0x04002CE4 RID: 11492
		[SerializeField]
		private float _expandDuration;

		// Token: 0x04002CE5 RID: 11493
		[SerializeField]
		private float _collapseDuration;

		// Token: 0x04002CE6 RID: 11494
		private bool _isExpanding;
	}
}
