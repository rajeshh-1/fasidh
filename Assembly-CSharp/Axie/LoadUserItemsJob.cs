using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;

namespace Axie
{
	// Token: 0x02000FB2 RID: 4018
	public class LoadUserItemsJob : AsyncJob
	{
		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x06007EB9 RID: 32441 RVA: 0x00119FDA File Offset: 0x001181DA
		public override float Weight
		{
			get
			{
				return 2f;
			}
		}

		// Token: 0x06007EBA RID: 32442 RVA: 0x0011C64C File Offset: 0x0011A84C
		protected override Task ExecuteAsync()
		{
			LoadUserItemsJob.<ExecuteAsync>d__2 <ExecuteAsync>d__;
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>1__state = -1;
			<ExecuteAsync>d__.<>t__builder.Start<LoadUserItemsJob.<ExecuteAsync>d__2>(ref <ExecuteAsync>d__);
			return <ExecuteAsync>d__.<>t__builder.Task;
		}
	}
}
