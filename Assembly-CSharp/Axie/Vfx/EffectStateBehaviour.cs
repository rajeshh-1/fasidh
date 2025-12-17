using System;
using System.Collections;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x02001370 RID: 4976
	public class EffectStateBehaviour : StateMachineBehaviour
	{
		// Token: 0x06008FF4 RID: 36852 RVA: 0x00158C32 File Offset: 0x00156E32
		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			animator.gameObject.SendMessage("OnStateEnter", new StateEvent(animator, stateInfo, layerIndex));
			Runner.StartCoroutine(EffectStateBehaviour.WaitToEnd(animator, stateInfo, layerIndex), null);
		}

		// Token: 0x06008FF5 RID: 36853 RVA: 0x00158C5B File Offset: 0x00156E5B
		private static IEnumerator WaitToEnd(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			yield return new WaitForSeconds(stateInfo.length);
			if (animator == null || animator.gameObject == null)
			{
				yield break;
			}
			animator.gameObject.SendMessage("OnStateExit", new StateEvent(animator, stateInfo, layerIndex), SendMessageOptions.DontRequireReceiver);
			yield break;
		}

		// Token: 0x06008FF6 RID: 36854 RVA: 0x000072EE File Offset: 0x000054EE
		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
