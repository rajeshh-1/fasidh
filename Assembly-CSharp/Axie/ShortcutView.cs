using System;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A35 RID: 2613
	public class ShortcutView : MonoBehaviour
	{
		// Token: 0x0600649D RID: 25757 RVA: 0x000CA704 File Offset: 0x000C8904
		public void Setup(Env.AppDotAxie.Shortcut data)
		{
			this.shortcut = data;
			this.tmpTitle.SafeText(I2L.SafeGet(this.shortcut.title, this.shortcut.title, null));
			this.tmpDesc.SafeText(I2L.SafeGet(this.shortcut.desc, this.shortcut.desc, null));
			this.tmpButton.SafeText(I2L.SafeGet(this.shortcut.button, this.shortcut.button, null));
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.shortcut.icon, delegate(string s, Sprite sprite)
			{
				this.icon.SafeSprite(sprite);
				this.icon.SafeActive(sprite != null);
			}, null);
			RectTransform parent = this.tmpButton.transform.parent.GetComponent<RectTransform>();
			LayoutRebuilder.MarkLayoutForRebuild(parent);
			parent.SafeActive(false);
			Runner.RunAfterFrames(3, delegate
			{
				parent.SafeActive(true);
				LayoutRebuilder.ForceRebuildLayoutImmediate(parent);
			}, null);
		}

		// Token: 0x0600649E RID: 25758 RVA: 0x000CA802 File Offset: 0x000C8A02
		public void OnClick()
		{
			SignalHub.Emit<OpenUrlSignal>(new OpenUrlSignal
			{
				url = this.shortcut.url
			});
			Main.GotoPath(this.shortcut.url);
		}

		// Token: 0x04002670 RID: 9840
		public Image icon;

		// Token: 0x04002671 RID: 9841
		public TextMeshProUGUI tmpTitle;

		// Token: 0x04002672 RID: 9842
		public TextMeshProUGUI tmpDesc;

		// Token: 0x04002673 RID: 9843
		public TextMeshProUGUI tmpButton;

		// Token: 0x04002674 RID: 9844
		private Env.AppDotAxie.Shortcut shortcut;
	}
}
