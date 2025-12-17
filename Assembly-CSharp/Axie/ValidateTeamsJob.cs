using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;

namespace Axie
{
	// Token: 0x02000F9F RID: 3999
	public class ValidateTeamsJob : AsyncJob
	{
		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x06007E87 RID: 32391 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06007E88 RID: 32392 RVA: 0x0011BCE0 File Offset: 0x00119EE0
		protected override Task ExecuteAsync()
		{
			ValidateTeamsJob.<ExecuteAsync>d__2 <ExecuteAsync>d__;
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>1__state = -1;
			<ExecuteAsync>d__.<>t__builder.Start<ValidateTeamsJob.<ExecuteAsync>d__2>(ref <ExecuteAsync>d__);
			return <ExecuteAsync>d__.<>t__builder.Task;
		}
	}
}
