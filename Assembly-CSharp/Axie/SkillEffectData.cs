using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000810 RID: 2064
	public class SkillEffectData : MonoBehaviour
	{
		// Token: 0x04001D4B RID: 7499
		public Animator animator;

		// Token: 0x04001D4C RID: 7500
		public AnimationClip clip;

		// Token: 0x04001D4D RID: 7501
		public Transform projectile;

		// Token: 0x04001D4E RID: 7502
		public int loopCount = 1;

		// Token: 0x04001D4F RID: 7503
		public bool rotateProjectile = true;
	}
}
