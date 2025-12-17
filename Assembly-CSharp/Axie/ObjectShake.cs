using System;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011ED RID: 4589
	public class ObjectShake : MonoBehaviour
	{
		// Token: 0x0600885F RID: 34911 RVA: 0x0013D2F4 File Offset: 0x0013B4F4
		private void Update()
		{
			if (this.temp_shake_intensity > 0f)
			{
				base.transform.position = this.originPosition + UnityEngine.Random.insideUnitSphere * this.temp_shake_intensity;
				base.transform.rotation = new Quaternion(this.originRotation.x + UnityEngine.Random.Range(-this.temp_shake_intensity, this.temp_shake_intensity) * 0.2f, this.originRotation.y + UnityEngine.Random.Range(-this.temp_shake_intensity, this.temp_shake_intensity) * 0.2f, this.originRotation.z + UnityEngine.Random.Range(-this.temp_shake_intensity, this.temp_shake_intensity) * 0.2f, this.originRotation.w + UnityEngine.Random.Range(-this.temp_shake_intensity, this.temp_shake_intensity) * 0.2f);
				this.temp_shake_intensity -= this.shake_decay;
			}
		}

		// Token: 0x06008860 RID: 34912 RVA: 0x0013D3EA File Offset: 0x0013B5EA
		[Button]
		private void Shake()
		{
			this.originPosition = base.transform.position;
			this.originRotation = base.transform.rotation;
			this.temp_shake_intensity = this.shake_intensity;
		}

		// Token: 0x04004093 RID: 16531
		public float shake_decay = 0.002f;

		// Token: 0x04004094 RID: 16532
		public float shake_intensity = 0.3f;

		// Token: 0x04004095 RID: 16533
		private Vector3 originPosition;

		// Token: 0x04004096 RID: 16534
		private Quaternion originRotation;

		// Token: 0x04004097 RID: 16535
		private float temp_shake_intensity;
	}
}
