using System;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001A9 RID: 425
	public interface IBaseUIView
	{
		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000AED RID: 2797
		ViewProperty viewProperty { get; }

		// Token: 0x06000AEE RID: 2798
		void Show(ViewTransitionType type);

		// Token: 0x06000AEF RID: 2799
		void Hide(ViewTransitionType type, float delay);

		// Token: 0x06000AF0 RID: 2800
		void HideAndDestroy(ViewTransitionType type, float delay);

		// Token: 0x06000AF1 RID: 2801
		void Init(ILayerView layer, string viewName, object data, float faderAlpha, UnityAction<IBaseUIView> onHidden);
	}
}
