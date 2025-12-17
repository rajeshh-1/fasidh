using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011DA RID: 4570
	public class FollowScale : MonoBehaviour
	{
		// Token: 0x060087D2 RID: 34770 RVA: 0x0013C30A File Offset: 0x0013A50A
		[Button]
		private void OnValidate()
		{
			if (this.source == null)
			{
				return;
			}
			this.targets.ForEach(delegate(Transform x)
			{
				FollowScale.Copy(this.source, x);
			});
		}

		// Token: 0x060087D3 RID: 34771 RVA: 0x0013C332 File Offset: 0x0013A532
		private static void Copy(Transform from, Transform to)
		{
			if (!to)
			{
				return;
			}
			to.localScale = from.localScale;
		}

		// Token: 0x060087D4 RID: 34772 RVA: 0x0013C349 File Offset: 0x0013A549
		private void Start()
		{
			this.OnValidate();
		}

		// Token: 0x060087D5 RID: 34773 RVA: 0x0013C349 File Offset: 0x0013A549
		private void LateUpdate()
		{
			this.OnValidate();
		}

		// Token: 0x04004052 RID: 16466
		public Transform source;

		// Token: 0x04004053 RID: 16467
		public List<Transform> targets = new List<Transform>();
	}
}
