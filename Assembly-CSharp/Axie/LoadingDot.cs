using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000901 RID: 2305
	[RequireComponent(typeof(TMP_Text))]
	public class LoadingDot : MonoBehaviour
	{
		// Token: 0x06006113 RID: 24851 RVA: 0x000BD01B File Offset: 0x000BB21B
		private void Awake()
		{
			this.text = base.GetComponent<TMP_Text>();
		}

		// Token: 0x06006114 RID: 24852 RVA: 0x000BD029 File Offset: 0x000BB229
		private void OnEnable()
		{
			base.StartCoroutine(this.LoadingEffect());
		}

		// Token: 0x06006115 RID: 24853 RVA: 0x000BD038 File Offset: 0x000BB238
		private IEnumerator LoadingEffect()
		{
			WaitForSeconds shortWait = new WaitForSeconds(0.5f);
			for (;;)
			{
				this.text.text = ".";
				yield return shortWait;
				this.text.text = "..";
				yield return shortWait;
				this.text.text = "...";
				yield return shortWait;
				this.text.text = "";
				yield return shortWait;
			}
			yield break;
		}

		// Token: 0x040021F1 RID: 8689
		private TMP_Text text;
	}
}
