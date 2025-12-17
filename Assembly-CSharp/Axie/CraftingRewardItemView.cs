using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000A7B RID: 2683
	public class CraftingRewardItemView : MonoBehaviour
	{
		// Token: 0x0600663F RID: 26175 RVA: 0x000CED4F File Offset: 0x000CCF4F
		public void PauseParticle()
		{
			this.particleBG.Pause(false);
		}

		// Token: 0x0400276C RID: 10092
		public ItemView itemView;

		// Token: 0x0400276D RID: 10093
		[SerializeField]
		private ParticleSystem particleBG;
	}
}
