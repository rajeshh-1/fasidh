using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200091C RID: 2332
	public class Countdown : MonoBehaviour
	{
		// Token: 0x06006199 RID: 24985 RVA: 0x000BEF9C File Offset: 0x000BD19C
		public void StartCountDown(float countdownTo)
		{
			this.currCountdownValue = 0f;
			base.StartCoroutine(this.StartCountdown(countdownTo));
		}

		// Token: 0x0600619A RID: 24986 RVA: 0x000BEFB7 File Offset: 0x000BD1B7
		public IEnumerator StartCountdown(float countdownValue = 10f)
		{
			this.currCountdownValue = countdownValue;
			while (this.currCountdownValue > 0f)
			{
				this.value.text = Mathf.RoundToInt(this.currCountdownValue / 1000f).ToString() + "s";
				yield return new WaitForSeconds(1f);
				this.currCountdownValue -= 1000f;
			}
			yield break;
		}

		// Token: 0x0400225C RID: 8796
		public TMP_Text label;

		// Token: 0x0400225D RID: 8797
		public TMP_Text value;

		// Token: 0x0400225E RID: 8798
		private float currCountdownValue;
	}
}
