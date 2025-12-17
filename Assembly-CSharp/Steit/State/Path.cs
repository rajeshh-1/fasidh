using System;
using System.Text;

namespace Steit.State
{
	// Token: 0x020001FC RID: 508
	public sealed class Path
	{
		// Token: 0x06000D3E RID: 3390 RVA: 0x00024925 File Offset: 0x00022B25
		private Path(Path parent, uint? tag)
		{
			this.Parent = parent;
			this.Tag = tag;
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x0002493B File Offset: 0x00022B3B
		public Path Parent { get; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x00024943 File Offset: 0x00022B43
		public uint? Tag { get; }

		// Token: 0x06000D41 RID: 3393 RVA: 0x0002494B File Offset: 0x00022B4B
		public Path GetNested(uint tag)
		{
			return new Path(this, new uint?(tag));
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0002495C File Offset: 0x00022B5C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.ToString(stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0002497C File Offset: 0x00022B7C
		private void ToString(StringBuilder builder)
		{
			if (this.Parent != null)
			{
				this.Parent.ToString(builder);
				builder.AppendFormat("/{0}", this.Tag);
			}
		}

		// Token: 0x04000799 RID: 1945
		public static Path Root = new Path(null, null);
	}
}
