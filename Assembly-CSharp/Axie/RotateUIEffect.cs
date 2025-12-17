using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000906 RID: 2310
	public class RotateUIEffect : MonoBehaviour
	{
		// Token: 0x06006126 RID: 24870 RVA: 0x000BD404 File Offset: 0x000BB604
		private void Update()
		{
			if (base.transform.localEulerAngles.z != this.targetAngle)
			{
				base.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(base.transform.localEulerAngles.z, this.targetAngle, Time.deltaTime * this.speed));
			}
		}

		// Token: 0x06006127 RID: 24871 RVA: 0x000BD46C File Offset: 0x000BB66C
		public void RotateOnce(float startAngle, float endAngle, float duration = 0f)
		{
			this.targetAngle = endAngle;
			if (duration > 0f)
			{
				base.transform.localEulerAngles = new Vector3(0f, 0f, startAngle);
				this.speed = 360f / duration;
				return;
			}
			base.transform.localEulerAngles = new Vector3(0f, 0f, this.targetAngle);
			this.speed = 0.1f;
		}

		// Token: 0x040021FD RID: 8701
		private float speed = 1f;

		// Token: 0x040021FE RID: 8702
		private float targetAngle;
	}
}
