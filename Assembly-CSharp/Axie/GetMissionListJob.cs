using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;

namespace Axie
{
	// Token: 0x02000F7D RID: 3965
	public class GetMissionListJob : AsyncJob
	{
		// Token: 0x06007E29 RID: 32297 RVA: 0x0011A81C File Offset: 0x00118A1C
		protected override Task ExecuteAsync()
		{
			GetMissionListJob.<ExecuteAsync>d__0 <ExecuteAsync>d__;
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>1__state = -1;
			<ExecuteAsync>d__.<>t__builder.Start<GetMissionListJob.<ExecuteAsync>d__0>(ref <ExecuteAsync>d__);
			return <ExecuteAsync>d__.<>t__builder.Task;
		}
	}
}
