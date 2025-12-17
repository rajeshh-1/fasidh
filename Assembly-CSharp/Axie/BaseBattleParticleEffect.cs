using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200086D RID: 2157
	public abstract class BaseBattleParticleEffect : MonoBehaviour
	{
		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06005E0A RID: 24074 RVA: 0x000B28F1 File Offset: 0x000B0AF1
		// (set) Token: 0x06005E0B RID: 24075 RVA: 0x000B28F9 File Offset: 0x000B0AF9
		public Transform renderObject { get; private set; }

		// Token: 0x06005E0C RID: 24076 RVA: 0x000B2902 File Offset: 0x000B0B02
		public virtual BaseBattleParticleEffect SetRenderObject(Transform child, int sortingIndex)
		{
			this.renderObject = child;
			child.SetParent(base.transform, false);
			child.localPosition = Vector3.zero;
			child.localScale = Vector3.one;
			child.localRotation = Quaternion.identity;
			return this;
		}

		// Token: 0x06005E0D RID: 24077
		public abstract void SyncRenderObject(Material mat, string customParam);

		// Token: 0x06005E0E RID: 24078
		public abstract bool IsFinish();

		// Token: 0x06005E0F RID: 24079
		public abstract void SetVisible(bool b);
	}
}
