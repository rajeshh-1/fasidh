using System;
using System.Collections;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000EDC RID: 3804
	public class TransitioningController : MonoBehaviour
	{
		// Token: 0x06007B19 RID: 31513 RVA: 0x00112750 File Offset: 0x00110950
		private void Start()
		{
			base.StartCoroutine(this.LoadProcess());
		}

		// Token: 0x06007B1A RID: 31514 RVA: 0x0011275F File Offset: 0x0011095F
		private IEnumerator LoadProcess()
		{
			float beginTime = Time.time;
			WaitForSeconds shortWait = new WaitForSeconds(0.1f);
			yield return this.ClearResource();
			while (Time.time - beginTime <= 1f)
			{
				yield return shortWait;
			}
			Main.LoadScene("Home", null);
			yield break;
			yield break;
		}

		// Token: 0x06007B1B RID: 31515 RVA: 0x0011276E File Offset: 0x0011096E
		private IEnumerator ClearResource()
		{
			Locator<Axie2dSpineGenerator>.Instance.Clear();
			Resources.UnloadUnusedAssets();
			yield return null;
			GC.Collect();
			yield return null;
			yield break;
		}
	}
}
