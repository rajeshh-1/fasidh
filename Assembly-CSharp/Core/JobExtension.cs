using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Core
{
	// Token: 0x020013C6 RID: 5062
	public static class JobExtension
	{
		// Token: 0x0600919B RID: 37275 RVA: 0x0015CD08 File Offset: 0x0015AF08
		public static Task StartAsync(this Job job)
		{
			JobExtension.<StartAsync>d__0 <StartAsync>d__;
			<StartAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<StartAsync>d__.job = job;
			<StartAsync>d__.<>1__state = -1;
			<StartAsync>d__.<>t__builder.Start<JobExtension.<StartAsync>d__0>(ref <StartAsync>d__);
			return <StartAsync>d__.<>t__builder.Task;
		}
	}
}
