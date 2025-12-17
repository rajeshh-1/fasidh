using System;
using System.Collections;
using Core;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x02001257 RID: 4695
	[Serializable]
	public class WaitForFramesJob : CoroutineJob
	{
		// Token: 0x06008ACB RID: 35531 RVA: 0x00145FCE File Offset: 0x001441CE
		protected override IEnumerator ExecuteCoroutine()
		{
			int num;
			for (int i = 0; i < this.numFrame; i = num + 1)
			{
				yield return null;
				num = i;
			}
			yield break;
		}

		// Token: 0x040041DA RID: 16858
		[SerializeField]
		private int numFrame;
	}
}
