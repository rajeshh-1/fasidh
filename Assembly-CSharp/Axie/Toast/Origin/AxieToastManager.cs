using System;
using System.Collections.Generic;
using Axie.Toast.Core;
using UnityEngine;

namespace Axie.Toast.Origin
{
	// Token: 0x020012A2 RID: 4770
	public class AxieToastManager : ToastManager
	{
		// Token: 0x170017FB RID: 6139
		// (get) Token: 0x06008C13 RID: 35859 RVA: 0x0014BE7E File Offset: 0x0014A07E
		protected override List<GameObject> PrefabToastViews
		{
			get
			{
				return this.toastViews;
			}
		}

		// Token: 0x040042F8 RID: 17144
		[SerializeField]
		private List<GameObject> toastViews = new List<GameObject>();
	}
}
