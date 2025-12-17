using System;

namespace Steit.State.Event
{
	// Token: 0x0200020A RID: 522
	public sealed class VariantUpdateEventArgs<TContainer> : EventArgs where TContainer : IEnumState
	{
		// Token: 0x06000D7F RID: 3455 RVA: 0x00025350 File Offset: 0x00023550
		public VariantUpdateEventArgs(uint newTag, IState newVariant, uint oldTag, IState oldVariant, TContainer container)
		{
			this.NewTag = newTag;
			this.NewVariant = newVariant;
			this.OldTag = oldTag;
			this.OldVariant = oldVariant;
			this.Container = container;
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0002537D File Offset: 0x0002357D
		public uint NewTag { get; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x00025385 File Offset: 0x00023585
		public IState NewVariant { get; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0002538D File Offset: 0x0002358D
		public uint OldTag { get; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x00025395 File Offset: 0x00023595
		public IState OldVariant { get; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x0002539D File Offset: 0x0002359D
		public TContainer Container { get; }
	}
}
