using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011A9 RID: 4521
	public class RequestFluxAction : CustomYieldInstruction
	{
		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x060086E0 RID: 34528 RVA: 0x00139876 File Offset: 0x00137A76
		public override bool keepWaiting
		{
			get
			{
				return this.Result == null;
			}
		}

		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x060086E1 RID: 34529 RVA: 0x00139881 File Offset: 0x00137A81
		// (set) Token: 0x060086E2 RID: 34530 RVA: 0x00139889 File Offset: 0x00137A89
		public FluxAction Result { get; private set; }

		// Token: 0x060086E3 RID: 34531 RVA: 0x00139892 File Offset: 0x00137A92
		public RequestFluxAction(FluxAction action, bool retry = false)
		{
			this.requestAction = action;
			this.retry = retry;
			this.Request();
		}

		// Token: 0x060086E4 RID: 34532 RVA: 0x001398AE File Offset: 0x00137AAE
		private void Request()
		{
			GameServerAPI.Dispatch(this.requestAction, delegate(FluxAction result)
			{
				if (this.retry && result.error != null)
				{
					Runner.CallOnMainThread(new Action(this.Request));
					return;
				}
				this.Result = result;
			});
		}

		// Token: 0x04003FB7 RID: 16311
		private bool retry;

		// Token: 0x04003FB8 RID: 16312
		private FluxAction requestAction;
	}
}
