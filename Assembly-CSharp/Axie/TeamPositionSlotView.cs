using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000DB4 RID: 3508
	public class TeamPositionSlotView : MonoBehaviour
	{
		// Token: 0x060077F6 RID: 30710 RVA: 0x0010BDC1 File Offset: 0x00109FC1
		public void Highlight()
		{
			this.circleImage.gameObject.SetActive(false);
			this.addImage.enabled = false;
			this.highLight.gameObject.SetActive(true);
		}

		// Token: 0x060077F7 RID: 30711 RVA: 0x0010BDF1 File Offset: 0x00109FF1
		public void Hide()
		{
			this.circleImage.gameObject.SetActive(false);
			this.addImage.enabled = false;
			this.highLight.gameObject.SetActive(false);
		}

		// Token: 0x060077F8 RID: 30712 RVA: 0x0010BE21 File Offset: 0x0010A021
		public void ShowAddMode()
		{
			this.circleImage.gameObject.SetActive(true);
			this.addImage.enabled = true;
			this.highLight.gameObject.SetActive(false);
		}

		// Token: 0x060077F9 RID: 30713 RVA: 0x0010BE51 File Offset: 0x0010A051
		public void ShowRepositionMode()
		{
			this.circleImage.gameObject.SetActive(true);
			this.addImage.enabled = false;
			this.highLight.gameObject.SetActive(false);
		}

		// Token: 0x040032C6 RID: 12998
		[SerializeField]
		private Image circleImage;

		// Token: 0x040032C7 RID: 12999
		[SerializeField]
		private Image addImage;

		// Token: 0x040032C8 RID: 13000
		[SerializeField]
		private Image tapExtraImage;

		// Token: 0x040032C9 RID: 13001
		[SerializeField]
		private GameObject highLight;
	}
}
