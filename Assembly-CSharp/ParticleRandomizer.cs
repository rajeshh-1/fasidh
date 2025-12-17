using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000082 RID: 130
public class ParticleRandomizer : MonoBehaviour
{
	// Token: 0x0600029E RID: 670 RVA: 0x0000A724 File Offset: 0x00008924
	private IEnumerator Start()
	{
		this.runners.RemoveAll((ParticleRandomizer.ItemRunner x) => x.particleRenderer == null);
		foreach (ParticleRandomizer.ItemRunner runner in this.runners)
		{
			yield return new WaitForSeconds(this.paddingDelay);
			runner.Enable();
			runner = null;
		}
		List<ParticleRandomizer.ItemRunner>.Enumerator enumerator = default(List<ParticleRandomizer.ItemRunner>.Enumerator);
		yield break;
		yield break;
	}

	// Token: 0x0600029F RID: 671 RVA: 0x0000A734 File Offset: 0x00008934
	public void Update()
	{
		foreach (ParticleRandomizer.ItemRunner itemRunner in this.runners)
		{
			itemRunner.Update();
		}
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x0000A784 File Offset: 0x00008984
	private void OnValidate()
	{
		foreach (ParticleRandomizer.ItemRunner itemRunner in this.runners)
		{
			if (itemRunner.particleRenderer == null && itemRunner.particleSystem != null)
			{
				itemRunner.particleRenderer = itemRunner.particleSystem.GetComponent<ParticleSystemRenderer>();
			}
		}
	}

	// Token: 0x0400016B RID: 363
	public float paddingDelay = 3f;

	// Token: 0x0400016C RID: 364
	public List<ParticleRandomizer.ItemRunner> runners;

	// Token: 0x02000083 RID: 131
	[Serializable]
	public class ItemRunner
	{
		// Token: 0x060002A2 RID: 674 RVA: 0x0000A814 File Offset: 0x00008A14
		public void Update()
		{
			if (this.liveTime > 0f)
			{
				this.liveTime -= Time.deltaTime;
				if (this.liveTime <= 0f)
				{
					this.Disable();
					return;
				}
			}
			else if (this.liveTime < 0f)
			{
				this.liveTime += Time.deltaTime;
				if (this.liveTime >= 0f)
				{
					this.Enable();
				}
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000A888 File Offset: 0x00008A88
		public void Enable()
		{
			this.liveTime = this.MaxLiveTime;
			ParticleSystem.MainModule main = this.particleSystem.main;
			this.particleSystem.gameObject.SetActive(false);
			main.loop = true;
			this.particleSystem.gameObject.SetActive(true);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000A8D8 File Offset: 0x00008AD8
		public void Disable()
		{
			this.liveTime = -this.MaxDeadTime;
			this.particleSystem.main.loop = false;
		}

		// Token: 0x0400016D RID: 365
		public ParticleSystem particleSystem;

		// Token: 0x0400016E RID: 366
		public ParticleSystemRenderer particleRenderer;

		// Token: 0x0400016F RID: 367
		public float MaxLiveTime = 10f;

		// Token: 0x04000170 RID: 368
		public float MaxDeadTime = 18f;

		// Token: 0x04000171 RID: 369
		public float liveTime;
	}
}
