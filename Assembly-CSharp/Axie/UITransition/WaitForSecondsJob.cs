using System;
using System.Collections;
using Core;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x02001259 RID: 4697
	[Serializable]
	public class WaitForSecondsJob : CoroutineJob
	{
		// Token: 0x06008AD3 RID: 35539 RVA: 0x0014605E File Offset: 0x0014425E
		protected override IEnumerator ExecuteCoroutine()
		{
			yield return new WaitForSeconds(this.seconds);
			yield break;
		}

		// Token: 0x040041DF RID: 16863
		[SerializeField]
		private float seconds;
	}
}
