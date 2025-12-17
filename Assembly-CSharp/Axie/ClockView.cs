using System;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000791 RID: 1937
	public class ClockView : MonoBehaviour
	{
		// Token: 0x06005A82 RID: 23170 RVA: 0x000A4644 File Offset: 0x000A2844
		private void FixedUpdate()
		{
			this.duration -= Time.unscaledDeltaTime;
			this.UpdateUI((int)this.duration);
			if ((int)this.duration != this.durationInt)
			{
				this.durationInt = (int)this.duration;
				UnityEvent<int> unityEvent = this.onChanged;
				if (unityEvent != null)
				{
					unityEvent.Invoke(this.durationInt);
				}
				if (this.ShouldAlert(this.durationInt))
				{
					UnityEvent<string, Color> unityEvent2 = this.onAlert;
					if (unityEvent2 == null)
					{
						return;
					}
					unityEvent2.Invoke(this.durationInt.ToString(), Color.red);
				}
			}
		}

		// Token: 0x06005A83 RID: 23171 RVA: 0x000A46D1 File Offset: 0x000A28D1
		[Button]
		public virtual void Restart(int seconds, int alertSeconds)
		{
			this.duration = (float)seconds;
			this.alertBelow = alertSeconds;
		}

		// Token: 0x06005A84 RID: 23172 RVA: 0x000A46E4 File Offset: 0x000A28E4
		private void UpdateUI(int seconds)
		{
			this.tmpText.SafeText(seconds);
			this.tmpText.SafeEnable(seconds > 0);
			this.tmpText.color = (this.ShouldAlert(seconds) ? Color.red : Color.white);
		}

		// Token: 0x06005A85 RID: 23173 RVA: 0x000A4731 File Offset: 0x000A2931
		private bool ShouldAlert(int seconds)
		{
			return this.alertBelow > 0 && seconds > 0 && seconds <= this.alertBelow;
		}

		// Token: 0x04001B15 RID: 6933
		public TextMeshProUGUI tmpText;

		// Token: 0x04001B16 RID: 6934
		public UnityEvent<int> onChanged;

		// Token: 0x04001B17 RID: 6935
		public UnityEvent<string, Color> onAlert;

		// Token: 0x04001B18 RID: 6936
		private int durationInt = -1;

		// Token: 0x04001B19 RID: 6937
		private float duration;

		// Token: 0x04001B1A RID: 6938
		private int alertBelow;
	}
}
