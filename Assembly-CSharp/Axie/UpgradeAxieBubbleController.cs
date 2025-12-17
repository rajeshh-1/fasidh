using System;
using System.Collections;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000DBD RID: 3517
	public class UpgradeAxieBubbleController : MonoBehaviour
	{
		// Token: 0x06007820 RID: 30752 RVA: 0x0010C375 File Offset: 0x0010A575
		private void OnEnable()
		{
			base.StartCoroutine(this.CheckAndShowBubble());
		}

		// Token: 0x06007821 RID: 30753 RVA: 0x0010C384 File Offset: 0x0010A584
		private void OnDisable()
		{
			base.StopAllCoroutines();
		}

		// Token: 0x06007822 RID: 30754 RVA: 0x0010C38C File Offset: 0x0010A58C
		private IEnumerator CheckAndShowBubble()
		{
			yield return new WaitForSeconds(1f);
			yield break;
		}
	}
}
