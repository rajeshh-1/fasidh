using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000886 RID: 2182
	[RequireComponent(typeof(Button))]
	public class ButtonScaleFX : ButtonEventTrigger
	{
		// Token: 0x06005E7D RID: 24189 RVA: 0x000B4680 File Offset: 0x000B2880
		protected override void Update()
		{
			base.Update();
			if (Math.Abs(this.currentScale - this.targetScale) > 1E-45f)
			{
				this.currentScale = Mathf.MoveTowards(this.currentScale, this.targetScale, Time.deltaTime * this.scaleSpeed);
				base.transform.localScale = Vector3.one * this.currentScale;
			}
		}

		// Token: 0x06005E7E RID: 24190 RVA: 0x000B46EA File Offset: 0x000B28EA
		protected override void SetState(ButtonEventTrigger.State state)
		{
			if (state == ButtonEventTrigger.State.Focusing)
			{
				this.targetScale = 0.95f;
				this.scaleSpeed = (1f - this.targetScale) / 0.2f;
				return;
			}
			this.targetScale = 1f;
			this.scaleSpeed = 1f;
		}

		// Token: 0x04001FCA RID: 8138
		private float currentScale = 1f;

		// Token: 0x04001FCB RID: 8139
		private float scaleSpeed = 1f;

		// Token: 0x04001FCC RID: 8140
		private float targetScale = 1f;
	}
}
