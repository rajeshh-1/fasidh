using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000B4A RID: 2890
	public class PageIndicator : MonoBehaviour
	{
		// Token: 0x06006ADD RID: 27357 RVA: 0x000E0517 File Offset: 0x000DE717
		public void SetActive(bool value)
		{
			this.goActive.SetActive(value);
			this.goDeactive.SetActive(!value);
		}

		// Token: 0x04002AF0 RID: 10992
		[SerializeField]
		private GameObject goActive;

		// Token: 0x04002AF1 RID: 10993
		[SerializeField]
		private GameObject goDeactive;
	}
}
