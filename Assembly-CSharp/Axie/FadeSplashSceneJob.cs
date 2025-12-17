using System;
using System.Collections;
using Core;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000F70 RID: 3952
	public class FadeSplashSceneJob : CoroutineJob
	{
		// Token: 0x06007DFC RID: 32252 RVA: 0x00119CF0 File Offset: 0x00117EF0
		public FadeSplashSceneJob(Image imgBlack)
		{
			this.imgBlack = imgBlack;
		}

		// Token: 0x06007DFD RID: 32253 RVA: 0x00119CFF File Offset: 0x00117EFF
		protected override IEnumerator ExecuteCoroutine()
		{
			yield return null;
			this.imgBlack.color = Color.black;
			yield return this.imgBlack.DOFade(0f, 0.2f).WaitForCompletion();
			yield break;
		}

		// Token: 0x04003872 RID: 14450
		private Image imgBlack;
	}
}
