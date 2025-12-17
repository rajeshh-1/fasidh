using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02001185 RID: 4485
	public class MorphAuraPresenter : MonoBehaviour
	{
		// Token: 0x06008667 RID: 34407 RVA: 0x001376B8 File Offset: 0x001358B8
		public void Show(bool value)
		{
			this.ImgStar.gameObject.SetActive(value);
			this.ImgAura.gameObject.SetActive(value);
		}

		// Token: 0x04003F45 RID: 16197
		public RawImage ImgStar;

		// Token: 0x04003F46 RID: 16198
		public RawImage ImgAura;
	}
}
