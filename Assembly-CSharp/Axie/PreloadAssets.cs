using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;

namespace Axie
{
	// Token: 0x02000FBA RID: 4026
	public class PreloadAssets : AsyncJob
	{
		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x06007ECF RID: 32463 RVA: 0x00119FDA File Offset: 0x001181DA
		public override float Weight
		{
			get
			{
				return 2f;
			}
		}

		// Token: 0x06007ED0 RID: 32464 RVA: 0x0011C94C File Offset: 0x0011AB4C
		protected override Task ExecuteAsync()
		{
			PreloadAssets.<ExecuteAsync>d__2 <ExecuteAsync>d__;
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>1__state = -1;
			<ExecuteAsync>d__.<>t__builder.Start<PreloadAssets.<ExecuteAsync>d__2>(ref <ExecuteAsync>d__);
			return <ExecuteAsync>d__.<>t__builder.Task;
		}
	}
}
