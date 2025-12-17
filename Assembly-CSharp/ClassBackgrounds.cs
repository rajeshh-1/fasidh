using System;
using System.Collections.Generic;
using System.Linq;
using Axie;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000065 RID: 101
public class ClassBackgrounds : MonoBehaviour
{
	// Token: 0x0600021F RID: 543 RVA: 0x00008D28 File Offset: 0x00006F28
	public void Set(AxieClass @class)
	{
		Sprite sprite = this.backgrounds.FirstOrDefault((Sprite x) => x.name == string.Format("bg-{0}", @class).ToLower());
		if (sprite == null)
		{
			return;
		}
		if (sprite == this.background.sprite)
		{
			return;
		}
		this.foreground.SafeSprite(this.background.sprite);
		this.background.SafeSprite(sprite);
		this.foreground.DOKill(true);
		this.background.DOKill(true);
		this.foreground.SafeAlpha(1f);
		this.background.SafeAlpha(0f);
		this.foreground.DOFade(0f, 0.6f);
		this.background.DOFade(1f, 0.6f);
	}

	// Token: 0x0400010D RID: 269
	[SerializeField]
	private Image background;

	// Token: 0x0400010E RID: 270
	[SerializeField]
	private Image foreground;

	// Token: 0x0400010F RID: 271
	[SerializeField]
	private List<Sprite> backgrounds = new List<Sprite>();
}
