using System;
using EasyButtons;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000887 RID: 2183
	[ExecuteInEditMode]
	public class SpriteDefaultAdditive : MonoBehaviour
	{
		// Token: 0x06005E80 RID: 24192 RVA: 0x000B4753 File Offset: 0x000B2953
		private void OnValidate()
		{
			if (this.image == null)
			{
				this.image = base.GetComponentInChildren<Image>();
			}
		}

		// Token: 0x06005E81 RID: 24193 RVA: 0x000B4770 File Offset: 0x000B2970
		[Button]
		private void Start()
		{
			if (this.image == null)
			{
				this.image = base.GetComponentInChildren<Image>();
			}
			if (this.image != null && this.material == null)
			{
				this.image.material = UnityEngine.Object.Instantiate<Material>(this.image.material);
				this.material = this.image.material;
			}
		}

		// Token: 0x06005E82 RID: 24194 RVA: 0x000B47DF File Offset: 0x000B29DF
		[Button]
		public void Update()
		{
			if (this.material != null)
			{
				this.material.SetFloat(SpriteDefaultAdditive.additiveKey, this.additive);
			}
		}

		// Token: 0x04001FCD RID: 8141
		public Image image;

		// Token: 0x04001FCE RID: 8142
		[Range(0f, 2f)]
		public float additive = 1f;

		// Token: 0x04001FCF RID: 8143
		private Material material;

		// Token: 0x04001FD0 RID: 8144
		private static readonly int additiveKey = Shader.PropertyToID("_Additive");
	}
}
