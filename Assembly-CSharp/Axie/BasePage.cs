using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000A4D RID: 2637
	public class BasePage : MonoBehaviour
	{
		// Token: 0x0600654A RID: 25930 RVA: 0x000CC027 File Offset: 0x000CA227
		public virtual void Show()
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600654B RID: 25931 RVA: 0x0000804A File Offset: 0x0000624A
		public virtual void Hide()
		{
			base.gameObject.SetActive(false);
		}
	}
}
