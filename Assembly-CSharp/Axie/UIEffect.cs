using System;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x020008FF RID: 2303
	public interface UIEffect
	{
		// Token: 0x06006106 RID: 24838
		void TransitionIn(UnityAction cb);

		// Token: 0x06006107 RID: 24839
		void TransitionOut(UnityAction cb);
	}
}
