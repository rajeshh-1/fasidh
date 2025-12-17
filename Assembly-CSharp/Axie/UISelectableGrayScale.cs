using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000910 RID: 2320
	public class UISelectableGrayScale : UIGrayScale
	{
		// Token: 0x06006161 RID: 24929 RVA: 0x000BE37B File Offset: 0x000BC57B
		private void Awake()
		{
			this.UpdateGrayScale();
		}

		// Token: 0x06006162 RID: 24930 RVA: 0x000BE383 File Offset: 0x000BC583
		private void Update()
		{
			if (this._selectable.interactable == this._prevInteractable)
			{
				return;
			}
			this.UpdateGrayScale();
		}

		// Token: 0x06006163 RID: 24931 RVA: 0x000BE39F File Offset: 0x000BC59F
		private void UpdateGrayScale()
		{
			this._prevInteractable = this._selectable.interactable;
			base.SetGrayscaleForce(!this._selectable.interactable);
		}

		// Token: 0x04002232 RID: 8754
		[SerializeField]
		private Selectable _selectable;

		// Token: 0x04002233 RID: 8755
		private bool _prevInteractable;
	}
}
