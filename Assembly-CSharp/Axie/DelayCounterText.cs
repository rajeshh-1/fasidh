using System;
using EasyButtons;
using TMPro;
using Unity.Collections;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000792 RID: 1938
	[ExecuteInEditMode]
	public class DelayCounterText : MonoBehaviour
	{
		// Token: 0x06005A87 RID: 23175 RVA: 0x000A475D File Offset: 0x000A295D
		private void Awake()
		{
			if (this.text == null)
			{
				this.text = base.GetComponent<TextMeshProUGUI>();
			}
		}

		// Token: 0x06005A88 RID: 23176 RVA: 0x000A4779 File Offset: 0x000A2979
		[Button]
		public void SetText(int val, bool delay = false)
		{
			this.current = val;
			if (!delay)
			{
				this.text.SetPunchableText(val);
			}
		}

		// Token: 0x06005A89 RID: 23177 RVA: 0x000A4791 File Offset: 0x000A2991
		[Button]
		public void Show(float delay = 0f)
		{
			this.RunAfterSeconds(delay, delegate
			{
				this.text.SetPunchableText(this.current);
			});
		}

		// Token: 0x04001B1B RID: 6939
		public TextMeshProUGUI text;

		// Token: 0x04001B1C RID: 6940
		[ReadOnly]
		public int current;
	}
}
