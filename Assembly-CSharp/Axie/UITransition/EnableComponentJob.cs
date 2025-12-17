using System;
using System.Collections.Generic;
using Core;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x0200124B RID: 4683
	[Serializable]
	public class EnableComponentJob : Job
	{
		// Token: 0x06008AAA RID: 35498 RVA: 0x00145C50 File Offset: 0x00143E50
		protected override void Execute()
		{
			List<MonoBehaviour> list = this.components;
			if (list == null)
			{
				return;
			}
			list.ForEach(delegate(MonoBehaviour component)
			{
				component.SafeEnable(this.enabled);
			});
		}

		// Token: 0x040041BC RID: 16828
		[SerializeField]
		private bool enabled;

		// Token: 0x040041BD RID: 16829
		[SerializeField]
		private List<MonoBehaviour> components;
	}
}
