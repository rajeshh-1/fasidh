using System;

namespace UIManagement
{
	// Token: 0x020001A6 RID: 422
	public interface ILayerView
	{
		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000AC2 RID: 2754
		LayerType Type { get; }

		// Token: 0x06000AC3 RID: 2755
		void OnDestroyView(BaseUIView view);

		// Token: 0x06000AC4 RID: 2756
		void OnHided(BaseUIView view);

		// Token: 0x06000AC5 RID: 2757
		void OnShown(BaseUIView view);

		// Token: 0x06000AC6 RID: 2758
		void BlockUI(bool isBlock);
	}
}
