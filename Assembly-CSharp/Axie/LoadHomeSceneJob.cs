using System;
using System.Collections;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F96 RID: 3990
	public class LoadHomeSceneJob : CoroutineJob
	{
		// Token: 0x17001657 RID: 5719
		// (get) Token: 0x06007E6E RID: 32366 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06007E6F RID: 32367 RVA: 0x0011B7E8 File Offset: 0x001199E8
		protected override IEnumerator ExecuteCoroutine()
		{
			AsyncOperation loadSceneOp = Main.PreloadScene("Home");
			while (!loadSceneOp.isDone)
			{
				yield return null;
				this.Progress = loadSceneOp.progress;
				if (loadSceneOp.progress >= 0.9f)
				{
					loadSceneOp.allowSceneActivation = true;
				}
			}
			yield return new WaitForSeconds(0.1f);
			yield break;
		}
	}
}
