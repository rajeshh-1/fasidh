using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001122 RID: 4386
	public class ActiveForAWhile : MonoBehaviour
	{
		// Token: 0x060084C9 RID: 33993 RVA: 0x001323DC File Offset: 0x001305DC
		public void Active()
		{
			if (this.target == null)
			{
				return;
			}
			this.target.SafeActive(true);
			Runner.RunAfterSeconds(this.duration, delegate
			{
				this.target.SafeActive(false);
			}, null);
		}

		// Token: 0x04003E30 RID: 15920
		public GameObject target;

		// Token: 0x04003E31 RID: 15921
		public float duration;
	}
}
