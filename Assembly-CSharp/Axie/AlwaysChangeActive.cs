using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011C9 RID: 4553
	public class AlwaysChangeActive : MonoBehaviour
	{
		// Token: 0x06008777 RID: 34679 RVA: 0x0013B369 File Offset: 0x00139569
		private void OnEnable()
		{
			if (!this.active)
			{
				base.gameObject.SetActive(false);
			}
		}

		// Token: 0x06008778 RID: 34680 RVA: 0x0013B37F File Offset: 0x0013957F
		private void OnDisable()
		{
			if (this.active)
			{
				Runner.RunAfterFrames(1, delegate
				{
					base.gameObject.SetActive(true);
				}, null);
			}
		}

		// Token: 0x0400401A RID: 16410
		public bool active;
	}
}
