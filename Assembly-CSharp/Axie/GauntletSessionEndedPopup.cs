using System;
using System.Collections;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D79 RID: 3449
	public class GauntletSessionEndedPopup : BaseUIView
	{
		// Token: 0x060076D3 RID: 30419 RVA: 0x00108724 File Offset: 0x00106924
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._btnClose.interactable = false;
			Runner.StartCoroutine(this.EnableCloseButton(), null);
		}

		// Token: 0x060076D4 RID: 30420 RVA: 0x00108746 File Offset: 0x00106946
		private IEnumerator EnableCloseButton()
		{
			yield return new WaitForSeconds(1f);
			this._btnClose.interactable = true;
			yield break;
		}

		// Token: 0x040031F3 RID: 12787
		[SerializeField]
		private Button _btnClose;
	}
}
