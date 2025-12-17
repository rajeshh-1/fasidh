using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000872 RID: 2162
	public class GameObjectBattleParticleEffect : BaseBattleParticleEffect
	{
		// Token: 0x06005E21 RID: 24097 RVA: 0x000B2F70 File Offset: 0x000B1170
		public override BaseBattleParticleEffect SetRenderObject(Transform child, int sortingIndex)
		{
			base.SetRenderObject(child, sortingIndex);
			foreach (Renderer renderer in child.GetComponentsInChildren<Renderer>())
			{
				renderer.sortingLayerName = this.sortingLayer;
				renderer.sortingOrder = sortingIndex;
			}
			foreach (ParticleSystemRenderer particleSystemRenderer in child.GetComponentsInChildren<ParticleSystemRenderer>())
			{
				particleSystemRenderer.sortingLayerName = this.sortingLayer;
				particleSystemRenderer.sortingOrder = sortingIndex;
			}
			return this;
		}

		// Token: 0x06005E22 RID: 24098 RVA: 0x000B2FDC File Offset: 0x000B11DC
		public override void SetVisible(bool b)
		{
			this.playing = b;
			foreach (object obj in base.transform)
			{
				((Transform)obj).gameObject.SetActive(b);
			}
		}

		// Token: 0x06005E23 RID: 24099 RVA: 0x000B3040 File Offset: 0x000B1240
		public override void SyncRenderObject(Material mat, string customParam)
		{
			this.SetVisible(true);
			TimeScheduler.Create(delegate
			{
				this.SetVisible(false);
			}, this.duration, null, TimeScheduler.CreateMode.Stack);
		}

		// Token: 0x06005E24 RID: 24100 RVA: 0x000B3063 File Offset: 0x000B1263
		public override bool IsFinish()
		{
			return !this.playing;
		}

		// Token: 0x06005E25 RID: 24101 RVA: 0x000B306E File Offset: 0x000B126E
		public void CopyFrom(GameObjectBattleParticleEffect other)
		{
			this.duration = other.duration;
			this.sortingLayer = other.sortingLayer;
		}

		// Token: 0x04001F7C RID: 8060
		public float duration = 1f;

		// Token: 0x04001F7D RID: 8061
		public string sortingLayer = "Effect";

		// Token: 0x04001F7E RID: 8062
		private bool playing;
	}
}
