using System;
using Core;
using UnityEngine;
using UnityEngine.Events;

namespace Axie.UITransition
{
	// Token: 0x02001256 RID: 4694
	[Serializable]
	public class UnityCallbackJob : Job
	{
		// Token: 0x06008AC9 RID: 35529 RVA: 0x00145FBC File Offset: 0x001441BC
		protected override void Execute()
		{
			UnityEvent unityEvent = this.callback;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke();
		}

		// Token: 0x040041D9 RID: 16857
		[SerializeField]
		private UnityEvent callback;
	}
}
