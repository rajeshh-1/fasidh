using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Core
{
	// Token: 0x020013BE RID: 5054
	public abstract class AsyncJob : Job
	{
		// Token: 0x170018A1 RID: 6305
		// (get) Token: 0x06009172 RID: 37234 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		protected override bool CompleteAfterExecution
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06009173 RID: 37235 RVA: 0x0015C9AC File Offset: 0x0015ABAC
		protected override void Execute()
		{
			AsyncJob.<Execute>d__2 <Execute>d__;
			<Execute>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<Execute>d__.<>4__this = this;
			<Execute>d__.<>1__state = -1;
			<Execute>d__.<>t__builder.Start<AsyncJob.<Execute>d__2>(ref <Execute>d__);
		}

		// Token: 0x06009174 RID: 37236
		protected abstract Task ExecuteAsync();
	}
}
