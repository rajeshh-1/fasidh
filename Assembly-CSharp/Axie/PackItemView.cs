using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000CC1 RID: 3265
	public class PackItemView : ItemView
	{
		// Token: 0x0600725C RID: 29276 RVA: 0x000FAF62 File Offset: 0x000F9162
		public void SetSelected(bool isSelected)
		{
			this.selectedObj.SafeActive(isSelected);
		}

		// Token: 0x04002FDF RID: 12255
		[SerializeField]
		private GameObject selectedObj;
	}
}
