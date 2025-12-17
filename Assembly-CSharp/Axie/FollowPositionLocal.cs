using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011D9 RID: 4569
	public class FollowPositionLocal : MonoBehaviour
	{
		// Token: 0x060087CC RID: 34764 RVA: 0x0013C2A2 File Offset: 0x0013A4A2
		[Button]
		private void OnValidate()
		{
			if (this.source == null)
			{
				return;
			}
			this.targets.ForEach(delegate(Transform x)
			{
				FollowPositionLocal.Copy(this.source, x);
			});
		}

		// Token: 0x060087CD RID: 34765 RVA: 0x0013C2CA File Offset: 0x0013A4CA
		private static void Copy(Transform from, Transform to)
		{
			if (!to)
			{
				return;
			}
			to.localPosition = from.localPosition;
		}

		// Token: 0x060087CE RID: 34766 RVA: 0x0013C2E1 File Offset: 0x0013A4E1
		private void Start()
		{
			this.OnValidate();
		}

		// Token: 0x060087CF RID: 34767 RVA: 0x0013C2E1 File Offset: 0x0013A4E1
		private void LateUpdate()
		{
			this.OnValidate();
		}

		// Token: 0x04004050 RID: 16464
		public Transform source;

		// Token: 0x04004051 RID: 16465
		public List<Transform> targets = new List<Transform>();
	}
}
