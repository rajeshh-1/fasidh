using System;
using System.Collections;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F5B RID: 3931
	public class AutoLoginJob : CoroutineJob
	{
		// Token: 0x06007DA6 RID: 32166 RVA: 0x00118F83 File Offset: 0x00117183
		public AutoLoginJob(Action function, Func<bool> isCompleted)
		{
			this.function = function;
			this.isCompleted = isCompleted;
		}

		// Token: 0x06007DA7 RID: 32167 RVA: 0x00118F99 File Offset: 0x00117199
		protected override IEnumerator ExecuteCoroutine()
		{
			Action action = this.function;
			if (action != null)
			{
				action();
			}
			yield return new WaitUntil(this.isCompleted);
			yield break;
		}

		// Token: 0x04003838 RID: 14392
		private Action function;

		// Token: 0x04003839 RID: 14393
		private Func<bool> isCompleted;
	}
}
