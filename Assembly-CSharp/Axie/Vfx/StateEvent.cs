using System;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x0200136F RID: 4975
	public class StateEvent
	{
		// Token: 0x06008FF3 RID: 36851 RVA: 0x00158C15 File Offset: 0x00156E15
		public StateEvent(Animator a, AnimatorStateInfo asi, int l)
		{
			this.animator = a;
			this.stateInfo = asi;
			this.layerIndex = l;
		}

		// Token: 0x040045FE RID: 17918
		public Animator animator;

		// Token: 0x040045FF RID: 17919
		public AnimatorStateInfo stateInfo;

		// Token: 0x04004600 RID: 17920
		public int layerIndex;
	}
}
