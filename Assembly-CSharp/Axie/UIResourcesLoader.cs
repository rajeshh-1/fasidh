using System;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001209 RID: 4617
	public class UIResourcesLoader : MonoBehaviour, IUIResources
	{
		// Token: 0x06008948 RID: 35144 RVA: 0x001407B1 File Offset: 0x0013E9B1
		public void Awake()
		{
			UnitySingleton<UIManager>.instance.Init(this);
		}

		// Token: 0x06008949 RID: 35145 RVA: 0x0001F930 File Offset: 0x0001DB30
		public Sprite GetBackground(string bgName)
		{
			return null;
		}

		// Token: 0x0600894A RID: 35146 RVA: 0x001407BE File Offset: 0x0013E9BE
		public string GetBroadcastViewName()
		{
			return "SystemBroadcast";
		}

		// Token: 0x0600894B RID: 35147 RVA: 0x001407C5 File Offset: 0x0013E9C5
		public string GetConfirmPopupName()
		{
			return "CommonConfirmPopup";
		}

		// Token: 0x0600894C RID: 35148 RVA: 0x001407CC File Offset: 0x0013E9CC
		public string GetLoadingViewName()
		{
			return "SystemLoadingCircle";
		}

		// Token: 0x0600894D RID: 35149 RVA: 0x001407D3 File Offset: 0x0013E9D3
		public string GetMessagePopupName()
		{
			return "CommonMessagePopup";
		}

		// Token: 0x0600894E RID: 35150 RVA: 0x001407DA File Offset: 0x0013E9DA
		public string GetBigMessagePopupName()
		{
			return "BigMessagePopup";
		}

		// Token: 0x0600894F RID: 35151 RVA: 0x001407E1 File Offset: 0x0013E9E1
		public GameObject GetPrefab(string prefabName)
		{
			return Resources.Load<GameObject>("Prefabs/" + prefabName);
		}

		// Token: 0x06008950 RID: 35152 RVA: 0x001407F3 File Offset: 0x0013E9F3
		public Type GetTransitionComponentType()
		{
			return typeof(BaseViewTransition);
		}

		// Token: 0x06008951 RID: 35153 RVA: 0x001407FF File Offset: 0x0013E9FF
		public BaseUIView GetViewPrefab(string viewName)
		{
			return Resources.Load<BaseUIView>("Prefabs/" + viewName);
		}
	}
}
