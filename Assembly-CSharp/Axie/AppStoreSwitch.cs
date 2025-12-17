using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001123 RID: 4387
	public class AppStoreSwitch : MonoBehaviour
	{
		// Token: 0x060084CC RID: 33996 RVA: 0x000072EE File Offset: 0x000054EE
		[Button]
		private void OnValidate()
		{
		}

		// Token: 0x060084CD RID: 33997 RVA: 0x00132420 File Offset: 0x00130620
		private void Start()
		{
			this.Refresh();
		}

		// Token: 0x060084CE RID: 33998 RVA: 0x00132420 File Offset: 0x00130620
		private void OnEnable()
		{
			this.Refresh();
		}

		// Token: 0x060084CF RID: 33999 RVA: 0x00132428 File Offset: 0x00130628
		[Button]
		private void Refresh()
		{
			bool active = (this.condition == AppStoreSwitch.AppStoreCondition.Show) ? AppStoreHelper.ShouldShowNFT(this.tokenStandard) : AppStoreHelper.ShouldReceiveNFT(this.tokenStandard);
			foreach (GameObject gameObject in this.targets)
			{
				gameObject.SafeActive(active);
			}
		}

		// Token: 0x04003E32 RID: 15922
		public List<GameObject> targets = new List<GameObject>();

		// Token: 0x04003E33 RID: 15923
		public string tokenStandard;

		// Token: 0x04003E34 RID: 15924
		public AppStoreSwitch.AppStoreCondition condition;

		// Token: 0x02001124 RID: 4388
		public enum AppStoreCondition
		{
			// Token: 0x04003E36 RID: 15926
			Show,
			// Token: 0x04003E37 RID: 15927
			Receive
		}
	}
}
