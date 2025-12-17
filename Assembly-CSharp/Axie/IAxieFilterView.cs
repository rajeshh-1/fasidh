using System;

namespace Axie
{
	// Token: 0x02000B14 RID: 2836
	public interface IAxieFilterView
	{
		// Token: 0x06006975 RID: 26997
		void Init();

		// Token: 0x06006976 RID: 26998
		void UpdateView();

		// Token: 0x06006977 RID: 26999
		void Clear();

		// Token: 0x06006978 RID: 27000
		bool IsDirty();
	}
}
