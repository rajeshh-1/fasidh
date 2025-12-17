using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000FE9 RID: 4073
	public class SpriteRandomizer : MonoBehaviour
	{
		// Token: 0x06007F89 RID: 32649 RVA: 0x0011F2C1 File Offset: 0x0011D4C1
		private void Start()
		{
			this.Random();
		}

		// Token: 0x06007F8A RID: 32650 RVA: 0x0011F2CC File Offset: 0x0011D4CC
		[Button]
		private void Random()
		{
			if (this.listSprites.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, this.listSprites.Count);
				Sprite sprite = this.listSprites[index];
				this.targetImage.SafeSprite(sprite);
				this.ratioFitter.aspectRatio = sprite.rect.width / sprite.rect.height;
			}
		}

		// Token: 0x04003990 RID: 14736
		[SerializeField]
		private AspectRatioFitter ratioFitter;

		// Token: 0x04003991 RID: 14737
		[SerializeField]
		private Image targetImage;

		// Token: 0x04003992 RID: 14738
		[SerializeField]
		private List<Sprite> listSprites;
	}
}
