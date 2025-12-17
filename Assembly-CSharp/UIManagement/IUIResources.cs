using System;
using UnityEngine;

namespace UIManagement
{
	// Token: 0x020001C0 RID: 448
	public interface IUIResources
	{
		// Token: 0x06000B6A RID: 2922
		BaseUIView GetViewPrefab(string viewName);

		// Token: 0x06000B6B RID: 2923
		Sprite GetBackground(string bgName);

		// Token: 0x06000B6C RID: 2924
		GameObject GetPrefab(string prefabName);

		// Token: 0x06000B6D RID: 2925
		string GetMessagePopupName();

		// Token: 0x06000B6E RID: 2926
		string GetBigMessagePopupName();

		// Token: 0x06000B6F RID: 2927
		string GetConfirmPopupName();

		// Token: 0x06000B70 RID: 2928
		string GetLoadingViewName();

		// Token: 0x06000B71 RID: 2929
		string GetBroadcastViewName();

		// Token: 0x06000B72 RID: 2930
		Type GetTransitionComponentType();
	}
}
