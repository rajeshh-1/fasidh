using System;
using System.Collections.Generic;

namespace Core
{
	// Token: 0x020013F0 RID: 5104
	public static class SignalHub
	{
		// Token: 0x06009279 RID: 37497 RVA: 0x0015EC57 File Offset: 0x0015CE57
		public static void Bind<T>(Action<T> action)
		{
			Signal<T>.Bind(action);
		}

		// Token: 0x0600927A RID: 37498 RVA: 0x0015EC5F File Offset: 0x0015CE5F
		public static void BindOnce<T>(Action<T> action)
		{
			SignalProxyOnce<T>.Bind(action);
		}

		// Token: 0x0600927B RID: 37499 RVA: 0x0015EC67 File Offset: 0x0015CE67
		public static void BindIndirect<T>(Action<List<T>> action)
		{
			SignalProxyIndirect<T>.Bind(action);
		}

		// Token: 0x0600927C RID: 37500 RVA: 0x0015EC6F File Offset: 0x0015CE6F
		public static void UnBind<T>(Action<T> action)
		{
			Signal<T>.Unbind(action);
			SignalProxyOnce<T>.Unbind(action);
		}

		// Token: 0x0600927D RID: 37501 RVA: 0x0015EC67 File Offset: 0x0015CE67
		public static void UnBind<T>(Action<List<T>> action)
		{
			SignalProxyIndirect<T>.Bind(action);
		}

		// Token: 0x0600927E RID: 37502 RVA: 0x0015EC7D File Offset: 0x0015CE7D
		public static void Emit<T>(T signal)
		{
			Signal<T>.Emit(signal);
		}
	}
}
