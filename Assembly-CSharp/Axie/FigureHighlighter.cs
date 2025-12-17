using System;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200092C RID: 2348
	public class FigureHighlighter : MonoBehaviour
	{
		// Token: 0x060061F3 RID: 25075 RVA: 0x000C0364 File Offset: 0x000BE564
		private void Awake()
		{
			ComponentLinker component = UnityEngine.Object.Instantiate<GameObject>(Locators.AssetDB.Get<GameObject>("battle-ui/figure_highlighter"), base.transform).GetComponent<ComponentLinker>();
			this._rtHover = component.Get<RectTransform>("hover");
			this._rtHighlight = component.Get<RectTransform>("highlight");
			this._rtTarget = component.Get<RectTransform>("target");
			this.UpdateState();
		}

		// Token: 0x060061F4 RID: 25076 RVA: 0x000C03CA File Offset: 0x000BE5CA
		private void UpdateState()
		{
			this._rtHover.SafeActive(this._isHover);
			this._rtHighlight.SafeActive(this._focusMode == FocusMode.Highlighting);
			this._rtTarget.SafeActive(this._focusMode == FocusMode.Targeting);
		}

		// Token: 0x060061F5 RID: 25077 RVA: 0x000C0405 File Offset: 0x000BE605
		public void SetHover(bool isHover)
		{
			this._isHover = isHover;
			this.UpdateState();
		}

		// Token: 0x060061F6 RID: 25078 RVA: 0x000C0414 File Offset: 0x000BE614
		public void SetMode(FocusMode mode)
		{
			this._focusMode = mode;
			this.UpdateState();
		}

		// Token: 0x04002292 RID: 8850
		private RectTransform _rtHover;

		// Token: 0x04002293 RID: 8851
		private RectTransform _rtHighlight;

		// Token: 0x04002294 RID: 8852
		private RectTransform _rtTarget;

		// Token: 0x04002295 RID: 8853
		private bool _isHover;

		// Token: 0x04002296 RID: 8854
		private FocusMode _focusMode;
	}
}
