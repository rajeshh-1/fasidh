using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011AC RID: 4524
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{

	})]
	public class ResolutionManager : UnitySingleton<ResolutionManager>
	{
		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x060086EA RID: 34538 RVA: 0x00139936 File Offset: 0x00137B36
		public List<Resolution> AvailableResolutions
		{
			get
			{
				return this.availableResolutions;
			}
		}

		// Token: 0x17001750 RID: 5968
		// (get) Token: 0x060086EB RID: 34539 RVA: 0x00139940 File Offset: 0x00137B40
		// (set) Token: 0x060086EC RID: 34540 RVA: 0x00139975 File Offset: 0x00137B75
		public Resolution SavedResolution
		{
			get
			{
				string @string = PlayerPrefs.GetString("AppResolution", string.Empty);
				if (string.IsNullOrEmpty(@string))
				{
					return default(Resolution);
				}
				return JsonConvert.DeserializeObject<Resolution>(@string);
			}
			set
			{
				PlayerPrefs.SetString("AppResolution", JsonConvert.SerializeObject(value));
			}
		}

		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x060086ED RID: 34541 RVA: 0x0013998C File Offset: 0x00137B8C
		public bool IsFullScreen
		{
			get
			{
				return Screen.fullScreen || Screen.fullScreenMode != FullScreenMode.Windowed;
			}
		}

		// Token: 0x060086EE RID: 34542 RVA: 0x001399A2 File Offset: 0x00137BA2
		protected override void Awake()
		{
			base.Awake();
			this.GetAvailableResolutions();
			base.StartCoroutine(this.ListenFullScreenChanged());
		}

		// Token: 0x060086EF RID: 34543 RVA: 0x001399C0 File Offset: 0x00137BC0
		private void GetAvailableResolutions()
		{
			this.availableResolutions = (from resolution in Screen.resolutions
			where resolution.refreshRate > 0
			select new Resolution
			{
				width = resolution.width,
				height = resolution.height
			}).Distinct<Resolution>().ToList<Resolution>();
		}

		// Token: 0x060086F0 RID: 34544 RVA: 0x00139A2A File Offset: 0x00137C2A
		public FullScreenMode GetFullScreenMode(bool IsFullScreen)
		{
			if (!IsFullScreen)
			{
				return FullScreenMode.Windowed;
			}
			return FullScreenMode.MaximizedWindow;
		}

		// Token: 0x060086F1 RID: 34545 RVA: 0x00139A32 File Offset: 0x00137C32
		public IEnumerator ListenFullScreenChanged()
		{
			if (Application.isMobilePlatform)
			{
				yield break;
			}
			WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
			bool currentFullScreen = this.IsFullScreen;
			for (;;)
			{
				if (this.IsFullScreen != currentFullScreen)
				{
					currentFullScreen = this.IsFullScreen;
					yield return new WaitForSeconds(0.25f);
					this.UpdateAppResolution();
					Action onFullScreenChanged = this.OnFullScreenChanged;
					if (onFullScreenChanged != null)
					{
						onFullScreenChanged();
					}
				}
				yield return waitForEndOfFrame;
			}
			yield break;
		}

		// Token: 0x060086F2 RID: 34546 RVA: 0x00139A44 File Offset: 0x00137C44
		public void UpdateAppResolution()
		{
			if (Application.isMobilePlatform)
			{
				return;
			}
			Resolution resolution = this.SavedResolution;
			if (resolution.width == 0 || resolution.height == 0)
			{
				int num = this.availableResolutions.Count / 2;
				num = Mathf.Clamp(num, 0, this.availableResolutions.Count - 1);
				resolution = (this.SavedResolution = this.availableResolutions[num]);
			}
			Screen.SetResolution(resolution.width, resolution.height, this.GetFullScreenMode(Screen.fullScreen));
		}

		// Token: 0x060086F3 RID: 34547 RVA: 0x00139AC8 File Offset: 0x00137CC8
		public void UpdateAppResolution(bool isFullScreen)
		{
			if (Application.isMobilePlatform)
			{
				return;
			}
			Resolution savedResolution = this.SavedResolution;
			Screen.SetResolution(savedResolution.width, savedResolution.height, this.GetFullScreenMode(isFullScreen));
		}

		// Token: 0x04003FBE RID: 16318
		private const string kKeySavedResolution = "AppResolution";

		// Token: 0x04003FBF RID: 16319
		private List<Resolution> availableResolutions;

		// Token: 0x04003FC0 RID: 16320
		public Action OnFullScreenChanged;
	}
}
