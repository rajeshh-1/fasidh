using System;

namespace Steit.State.Event
{
	// Token: 0x02000205 RID: 517
	public sealed class FieldUpdateEventArgs<TValue, TContainer> : EventArgs where TContainer : IState
	{
		// Token: 0x06000D6A RID: 3434 RVA: 0x00025237 File Offset: 0x00023437
		public FieldUpdateEventArgs(uint tag, TValue newValue, TValue oldValue, TContainer container)
		{
			this.Tag = tag;
			this.NewValue = newValue;
			this.OldValue = oldValue;
			this.Container = container;
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x0002525C File Offset: 0x0002345C
		public uint Tag { get; }

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x00025264 File Offset: 0x00023464
		public TValue NewValue { get; }

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x0002526C File Offset: 0x0002346C
		public TValue OldValue { get; }

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x00025274 File Offset: 0x00023474
		public TContainer Container { get; }
	}
}
