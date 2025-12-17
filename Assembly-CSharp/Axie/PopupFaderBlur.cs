using System;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000880 RID: 2176
	public class PopupFaderBlur : MonoBehaviour
	{
		// Token: 0x06005E60 RID: 24160 RVA: 0x000B3EFC File Offset: 0x000B20FC
		private void OnEnable()
		{
			if (!HttpConstants.Current.common.enablePopupBlur)
			{
				return;
			}
			UIFader componentInChildren = base.GetComponentInChildren<UIFader>(true);
			if (componentInChildren == null)
			{
				return;
			}
			componentInChildren.enableBlur = true;
			componentInChildren.imgFader.material = this.blurMaterial;
			componentInChildren.imgFader.color = HttpConstants.Current.common.popupBlurBaseColor;
			UIFader uifader = componentInChildren;
			uifader.OnFaderChange = (Action<bool>)Delegate.Remove(uifader.OnFaderChange, new Action<bool>(this.OnFaderChanged));
			UIFader uifader2 = componentInChildren;
			uifader2.OnFaderChange = (Action<bool>)Delegate.Combine(uifader2.OnFaderChange, new Action<bool>(this.OnFaderChanged));
			this.OnFaderChanged(componentInChildren.IsShowing);
		}

		// Token: 0x06005E61 RID: 24161 RVA: 0x000B3FAF File Offset: 0x000B21AF
		private void OnFaderChanged(bool isShowing)
		{
			if (this.wasShow == isShowing)
			{
				return;
			}
			this.wasShow = isShowing;
			if (isShowing)
			{
				BlurRendererFeature.EnableBlur("popup", "popup");
				return;
			}
			BlurRendererFeature.DisableBlur("popup", "popup");
		}

		// Token: 0x04001FB4 RID: 8116
		[SerializeField]
		private Material blurMaterial;

		// Token: 0x04001FB5 RID: 8117
		private bool wasShow;
	}
}
