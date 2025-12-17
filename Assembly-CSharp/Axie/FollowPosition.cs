using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011D8 RID: 4568
	public class FollowPosition : MonoBehaviour
	{
		// Token: 0x060087C6 RID: 34758 RVA: 0x0013C23A File Offset: 0x0013A43A
		[Button]
		private void OnValidate()
		{
			if (this.source == null)
			{
				return;
			}
			this.targets.ForEach(delegate(Transform x)
			{
				FollowPosition.Copy(this.source, x);
			});
		}

		// Token: 0x060087C7 RID: 34759 RVA: 0x0013C262 File Offset: 0x0013A462
		private static void Copy(Transform from, Transform to)
		{
			if (!to)
			{
				return;
			}
			to.position = from.position;
		}

		// Token: 0x060087C8 RID: 34760 RVA: 0x0013C279 File Offset: 0x0013A479
		private void Start()
		{
			this.OnValidate();
		}

		// Token: 0x060087C9 RID: 34761 RVA: 0x0013C279 File Offset: 0x0013A479
		private void LateUpdate()
		{
			this.OnValidate();
		}

		// Token: 0x0400404E RID: 16462
		public Transform source;

		// Token: 0x0400404F RID: 16463
		public List<Transform> targets = new List<Transform>();
	}
}
