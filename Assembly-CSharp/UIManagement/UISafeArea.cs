using System;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001DC RID: 476
	public class UISafeArea : MonoBehaviour
	{
		// Token: 0x06000BED RID: 3053 RVA: 0x00022368 File Offset: 0x00020568
		private void Awake()
		{
			if (!UISafeArea.screenChangeVarsInitialized)
			{
				UISafeArea.lastOrientation = Screen.orientation;
				UISafeArea.lastResolution.x = (float)Screen.width;
				UISafeArea.lastResolution.y = (float)Screen.height;
				UISafeArea.lastSafeArea = Screen.safeArea;
				UISafeArea.screenChangeVarsInitialized = true;
			}
			this.ApplySafeArea();
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x000223BC File Offset: 0x000205BC
		private void Update()
		{
			if (Application.isMobilePlatform && Screen.orientation != UISafeArea.lastOrientation)
			{
				UISafeArea.OrientationChanged();
			}
			if (Screen.safeArea != UISafeArea.lastSafeArea)
			{
				this.SafeAreaChanged();
			}
			if ((float)Screen.width != UISafeArea.lastResolution.x || (float)Screen.height != UISafeArea.lastResolution.y)
			{
				this.ResolutionChanged();
			}
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00022424 File Offset: 0x00020624
		private void ApplySafeArea()
		{
			Rect safeArea = Screen.safeArea;
			Vector2 position = safeArea.position;
			Vector2 anchorMax = safeArea.position + safeArea.size;
			Rect pixelRect = this.canvas.pixelRect;
			position.x /= pixelRect.width;
			anchorMax.x /= pixelRect.width;
			if (Screen.width > Screen.height)
			{
				position.y = 0f;
				anchorMax.y = 1f;
			}
			else
			{
				position.x = 0f;
				anchorMax.x = 1f;
			}
			this.safeAreaTransform.anchorMin = position;
			this.safeAreaTransform.anchorMax = anchorMax;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x000224D9 File Offset: 0x000206D9
		private static void OrientationChanged()
		{
			UISafeArea.lastOrientation = Screen.orientation;
			UISafeArea.lastResolution.x = (float)Screen.width;
			UISafeArea.lastResolution.y = (float)Screen.height;
			UISafeArea.OnResolutionOrOrientationChanged.Invoke();
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0002250F File Offset: 0x0002070F
		private void ResolutionChanged()
		{
			UISafeArea.lastResolution.x = (float)Screen.width;
			UISafeArea.lastResolution.y = (float)Screen.height;
			UISafeArea.OnResolutionOrOrientationChanged.Invoke();
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0002253B File Offset: 0x0002073B
		private void SafeAreaChanged()
		{
			UISafeArea.lastSafeArea = Screen.safeArea;
			this.ApplySafeArea();
		}

		// Token: 0x04000737 RID: 1847
		public static UnityEvent OnResolutionOrOrientationChanged = new UnityEvent();

		// Token: 0x04000738 RID: 1848
		private static bool screenChangeVarsInitialized = false;

		// Token: 0x04000739 RID: 1849
		private static ScreenOrientation lastOrientation = ScreenOrientation.Landscape;

		// Token: 0x0400073A RID: 1850
		private static Vector2 lastResolution = Vector2.zero;

		// Token: 0x0400073B RID: 1851
		private static Rect lastSafeArea = Rect.zero;

		// Token: 0x0400073C RID: 1852
		[SerializeField]
		private Canvas canvas;

		// Token: 0x0400073D RID: 1853
		[SerializeField]
		private RectTransform safeAreaTransform;
	}
}
