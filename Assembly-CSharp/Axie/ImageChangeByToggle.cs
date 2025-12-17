using System;
using EasyButtons;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200092F RID: 2351
	[ExecuteInEditMode]
	public class ImageChangeByToggle : MonoBehaviour
	{
		// Token: 0x060061FE RID: 25086 RVA: 0x000C063A File Offset: 0x000BE83A
		private void OnValidate()
		{
			this.Refresh();
		}

		// Token: 0x060061FF RID: 25087 RVA: 0x000C063A File Offset: 0x000BE83A
		private void Awake()
		{
			this.Refresh();
		}

		// Token: 0x06006200 RID: 25088 RVA: 0x000C0644 File Offset: 0x000BE844
		private void Update()
		{
			if (this.toggle != null)
			{
				bool isOn = this.toggle.isOn;
				if (isOn != this.isToggleOn)
				{
					this.OnToggleChange(isOn);
				}
			}
		}

		// Token: 0x06006201 RID: 25089 RVA: 0x000C063A File Offset: 0x000BE83A
		private void OnToggleChange(bool _)
		{
			this.Refresh();
		}

		// Token: 0x06006202 RID: 25090 RVA: 0x000C067C File Offset: 0x000BE87C
		[Button]
		private void Refresh()
		{
			if (this.toggle != null)
			{
				this.isToggleOn = this.toggle.isOn;
				this.toggleImg.SafeSprite(this.isToggleOn ? this.onSprite : this.offSprite);
			}
		}

		// Token: 0x0400229B RID: 8859
		[SerializeField]
		private Toggle toggle;

		// Token: 0x0400229C RID: 8860
		[SerializeField]
		private Image toggleImg;

		// Token: 0x0400229D RID: 8861
		[SerializeField]
		private Sprite onSprite;

		// Token: 0x0400229E RID: 8862
		[SerializeField]
		private Sprite offSprite;

		// Token: 0x0400229F RID: 8863
		private bool isToggleOn;
	}
}
