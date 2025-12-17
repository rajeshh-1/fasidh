using System;

namespace UIManagement
{
	// Token: 0x020001C2 RID: 450
	public class ViewDataBasic<T>
	{
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x000208FE File Offset: 0x0001EAFE
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x00020906 File Offset: 0x0001EB06
		public T Value { get; private set; }

		// Token: 0x06000B78 RID: 2936 RVA: 0x0002090F File Offset: 0x0001EB0F
		public ViewDataBasic(T value)
		{
			this.Value = value;
		}
	}
}
