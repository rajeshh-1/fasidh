using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine.Networking;

// Token: 0x020000B1 RID: 177
public static class WebRequestExtension
{
	// Token: 0x060005A8 RID: 1448 RVA: 0x0000F400 File Offset: 0x0000D600
	public static Task SendAsync(this UnityWebRequest wr)
	{
		WebRequestExtension.<SendAsync>d__0 <SendAsync>d__;
		<SendAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<SendAsync>d__.wr = wr;
		<SendAsync>d__.<>1__state = -1;
		<SendAsync>d__.<>t__builder.Start<WebRequestExtension.<SendAsync>d__0>(ref <SendAsync>d__);
		return <SendAsync>d__.<>t__builder.Task;
	}
}
