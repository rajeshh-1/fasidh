using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011D7 RID: 4567
	public class FollowEnable : MonoBehaviour
	{
		// Token: 0x060087C1 RID: 34753 RVA: 0x0013C1BE File Offset: 0x0013A3BE
		[Button]
		private void OnValidate()
		{
			if (this.source == null)
			{
				return;
			}
			this.targets.ForEach(delegate(Behaviour x)
			{
				if (!x)
				{
					return;
				}
				if (this.reverse)
				{
					x.enabled = !this.source.enabled;
					return;
				}
				x.enabled = this.source.enabled;
			});
		}

		// Token: 0x060087C2 RID: 34754 RVA: 0x0013C1E6 File Offset: 0x0013A3E6
		private void Start()
		{
			this.OnValidate();
		}

		// Token: 0x060087C3 RID: 34755 RVA: 0x0013C1E6 File Offset: 0x0013A3E6
		private void Update()
		{
			this.OnValidate();
		}

		// Token: 0x0400404B RID: 16459
		public Behaviour source;

		// Token: 0x0400404C RID: 16460
		public List<Behaviour> targets = new List<Behaviour>();

		// Token: 0x0400404D RID: 16461
		public bool reverse;
	}
}
