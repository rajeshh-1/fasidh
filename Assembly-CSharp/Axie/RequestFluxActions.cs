using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011AA RID: 4522
	public class RequestFluxActions : CustomYieldInstruction
	{
		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x060086E6 RID: 34534 RVA: 0x001398F2 File Offset: 0x00137AF2
		public override bool keepWaiting
		{
			get
			{
				return this.state == RequestFluxActions.State.Waiting;
			}
		}

		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x060086E7 RID: 34535 RVA: 0x001398FD File Offset: 0x00137AFD
		public bool IsSuccess
		{
			get
			{
				return this.state == RequestFluxActions.State.Success;
			}
		}

		// Token: 0x060086E8 RID: 34536 RVA: 0x00139908 File Offset: 0x00137B08
		public RequestFluxActions(List<FluxAction> actions)
		{
			GameServerAPI.DispatchList(delegate(bool success)
			{
				this.state = (success ? RequestFluxActions.State.Success : RequestFluxActions.State.Failed);
			}, actions.ToArray());
		}

		// Token: 0x04003FB9 RID: 16313
		private RequestFluxActions.State state;

		// Token: 0x020011AB RID: 4523
		private enum State
		{
			// Token: 0x04003FBB RID: 16315
			Waiting,
			// Token: 0x04003FBC RID: 16316
			Success,
			// Token: 0x04003FBD RID: 16317
			Failed
		}
	}
}
