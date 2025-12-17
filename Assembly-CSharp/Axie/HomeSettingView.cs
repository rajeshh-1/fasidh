using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C7C RID: 3196
	public class HomeSettingView : BaseUIView
	{
		// Token: 0x060070DF RID: 28895 RVA: 0x000F48A4 File Offset: 0x000F2AA4
		private void Awake()
		{
			this.musicSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnMusicSliderValueChange));
			this.sfxSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnSFXSliderValueChange));
			this.mobileModeToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnChangeMobileInputToggle));
			this.quickSelectKeysToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnChangeQuickSelectKeysInputToggle));
			this.unlimitedAxiesToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnChangeUnlimitedAxiesToggle));
			this.showOpponentStickerToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnChangeShowStickerToggle));
			this.esportToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnChangeEsportToggle));
			this.SetupResolutionDropDown();
			ResolutionManager instance = UnitySingleton<ResolutionManager>.instance;
			instance.OnFullScreenChanged = (Action)Delegate.Combine(instance.OnFullScreenChanged, new Action(this.OnFullScreenChangeByUnity));
		}

		// Token: 0x060070E0 RID: 28896 RVA: 0x000F49A1 File Offset: 0x000F2BA1
		private void Start()
		{
			GameServerAPI.RegisterStateChangeEvent<LoginData>(new Action<LoginData, LoginData>(this.OnLoginDataChanged));
			GameServerAPI.RegisterStateChangeEvent<ClientData>(new Action<ClientData, ClientData>(this.OnClientDataChanged));
		}

		// Token: 0x060070E1 RID: 28897 RVA: 0x000F49C8 File Offset: 0x000F2BC8
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<LoginData>(new Action<LoginData, LoginData>(this.OnLoginDataChanged));
			GameServerAPI.UnregisterStateChangeEvent<ClientData>(new Action<ClientData, ClientData>(this.OnClientDataChanged));
			ResolutionManager instance = UnitySingleton<ResolutionManager>.instance;
			instance.OnFullScreenChanged = (Action)Delegate.Remove(instance.OnFullScreenChanged, new Action(this.OnFullScreenChangeByUnity));
		}

		// Token: 0x060070E2 RID: 28898 RVA: 0x000F4A25 File Offset: 0x000F2C25
		protected override void OnBeforeShow(object initData)
		{
			this.initialized = false;
			HomeSettingView.ViewData viewData;
			if ((viewData = (initData as HomeSettingView.ViewData)) == null)
			{
				(viewData = new HomeSettingView.ViewData()).isInBattle = false;
			}
			this.viewData = viewData;
		}

		// Token: 0x060070E3 RID: 28899 RVA: 0x000F4A4C File Offset: 0x000F2C4C
		protected override void OnShown()
		{
			base.OnShown();
			if (Application.isMobilePlatform)
			{
				GameObject[] array = this.standaloneLayers;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetActive(false);
				}
			}
			else
			{
				this.quickSelectKeysToggle.gameObject.SetActive(true);
				this.quickSelectKeysToggle.isOn = UserSettings.QuickSelectKeys;
				this.mobileModeToggle.gameObject.SetActive(true);
				this.mobileModeToggle.isOn = UserSettings.MobileInput;
			}
			this.unlimitedAxiesToggle.transform.parent.gameObject.SetActive(false);
			this.unlimitedAxiesToggle.isOn = UserSettings.UnlimitedAxies;
			this.musicSlider.value = (float)this.GetCurrentMusicSliderValue();
			this.sfxSlider.value = (float)this.GetCurrentSfxSliderValue();
			this.showOpponentStickerToggle.isOn = UserSettings.ShowOpponentSticker;
			this.showOpponentStickerToggle.transform.parent.gameObject.SetActive(HttpConstants.Current.common.enableOpponentStickerToggle);
			this.btnLinkAccount.SafeActive(GameServerAPI.LoginState.payload.isGuest && !this.viewData.isInBattle);
			this.btnLogout.SafeActive(!this.viewData.isInBattle);
			this.tmpVersion.SafeText(Application.version + "-" + GlobalFlags.BuildNumber.ToString());
			this.btnCommands.SafeActive(HttpConstants.Current.common.enableCheatCommands);
			this.btnDelete.SafeActive(HttpConstants.Current.common.accountDeletable);
			this.esportToggle.transform.parent.SafeActive(HttpConstants.Current.common.showEsportMode);
			if (HttpConstants.Current.common.showEsportMode)
			{
				this.esportToggle.isOn = ClientData.CommonData.IsEsportMode;
			}
			this.initialized = true;
		}

		// Token: 0x060070E4 RID: 28900 RVA: 0x000F4C42 File Offset: 0x000F2E42
		private void OnLoginDataChanged(LoginData old, LoginData newData)
		{
			if (newData == null)
			{
				return;
			}
			this.btnLinkAccount.SafeActive(newData.payload.isGuest);
		}

		// Token: 0x060070E5 RID: 28901 RVA: 0x000F4C5E File Offset: 0x000F2E5E
		private void OnClientDataChanged(ClientData old, ClientData newData)
		{
			if (newData == null)
			{
				return;
			}
			if (HttpConstants.Current.common.showEsportMode)
			{
				this.esportToggle.isOn = newData.data.common.IsEsportMode;
			}
		}

		// Token: 0x060070E6 RID: 28902 RVA: 0x000F4C90 File Offset: 0x000F2E90
		private void SetupResolutionDropDown()
		{
			if (Application.isMobilePlatform)
			{
				return;
			}
			List<Resolution> availableResolutions = UnitySingleton<ResolutionManager>.instance.AvailableResolutions;
			Resolution savedResolution = UnitySingleton<ResolutionManager>.instance.SavedResolution;
			List<TMP_Dropdown.OptionData> list = new List<TMP_Dropdown.OptionData>();
			int valueWithoutNotify = 0;
			for (int i = 0; i < availableResolutions.Count; i++)
			{
				string text = string.Format("{0} x {1}", availableResolutions[i].width, availableResolutions[i].height);
				list.Add(new TMP_Dropdown.OptionData(text, null));
				if (availableResolutions[i].width == savedResolution.width && availableResolutions[i].height == savedResolution.height)
				{
					valueWithoutNotify = i;
				}
			}
			this.dropdownResolution.SetOptions(list);
			this.dropdownResolution.dropdown.SetValueWithoutNotify(valueWithoutNotify);
			this.fullscreenToggle.isOn = UnitySingleton<ResolutionManager>.instance.IsFullScreen;
		}

		// Token: 0x060070E7 RID: 28903 RVA: 0x000F4D90 File Offset: 0x000F2F90
		public void OnResolutionChanged(int index)
		{
			Resolution savedResolution = UnitySingleton<ResolutionManager>.instance.AvailableResolutions[index];
			UnitySingleton<ResolutionManager>.instance.SavedResolution = savedResolution;
			UnitySingleton<ResolutionManager>.instance.UpdateAppResolution();
		}

		// Token: 0x060070E8 RID: 28904 RVA: 0x000F4DC3 File Offset: 0x000F2FC3
		public void OnFullScreenChanged(bool value)
		{
			UnitySingleton<ResolutionManager>.instance.UpdateAppResolution(value);
		}

		// Token: 0x060070E9 RID: 28905 RVA: 0x000F4DD0 File Offset: 0x000F2FD0
		private void OnFullScreenChangeByUnity()
		{
			if (UnitySingleton<ResolutionManager>.instance.IsFullScreen != this.fullscreenToggle.isOn)
			{
				this.fullscreenToggle.isOn = UnitySingleton<ResolutionManager>.instance.IsFullScreen;
			}
		}

		// Token: 0x060070EA RID: 28906 RVA: 0x000F4DFE File Offset: 0x000F2FFE
		public void OnChangeUnlimitedAxiesToggle(bool b)
		{
			UserSettings.UnlimitedAxies = b;
			this.PostCardBattleEvent(CardBattleEventID.OnSettingChanged);
		}

		// Token: 0x060070EB RID: 28907 RVA: 0x000F4E0E File Offset: 0x000F300E
		public void OnChangeQuickSelectKeysInputToggle(bool b)
		{
			UserSettings.QuickSelectKeys = b;
			this.PostCardBattleEvent(CardBattleEventID.OnSettingChanged);
		}

		// Token: 0x060070EC RID: 28908 RVA: 0x000F4E1E File Offset: 0x000F301E
		public void OnChangeMobileInputToggle(bool b)
		{
			UserSettings.MobileInput = b;
			this.PostCardBattleEvent(CardBattleEventID.OnSettingChanged);
		}

		// Token: 0x060070ED RID: 28909 RVA: 0x000F4E2E File Offset: 0x000F302E
		public void OnChangeShowStickerToggle(bool b)
		{
			UserSettings.ShowOpponentSticker = b;
		}

		// Token: 0x060070EE RID: 28910 RVA: 0x000F4E38 File Offset: 0x000F3038
		private void OnChangeEsportToggle(bool isOn)
		{
			if (!this.initialized)
			{
				return;
			}
			if (isOn == ClientData.CommonData.IsEsportMode)
			{
				return;
			}
			if (isOn)
			{
				UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, I2L.confirm_esport_mode_on, false, I2L.ok, I2L.cancel, delegate(bool okay)
				{
					if (okay)
					{
						EsportService.TurnOn();
						return;
					}
					this.esportToggle.isOn = false;
				}, true);
				return;
			}
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, I2L.confirm_esport_mode_off, false, I2L.ok, I2L.cancel, delegate(bool okay)
			{
				if (okay)
				{
					EsportService.TurnOff();
					return;
				}
				this.esportToggle.isOn = true;
			}, true);
		}

		// Token: 0x060070EF RID: 28911 RVA: 0x000F4EBA File Offset: 0x000F30BA
		public void OnTermsButtonClicked()
		{
			Application.OpenURL(HttpConstants.Current.termOfServiceUrl);
			SignalHub.Emit<OpenTOSSignal>(new OpenTOSSignal());
		}

		// Token: 0x060070F0 RID: 28912 RVA: 0x000F4ED8 File Offset: 0x000F30D8
		public void OnLinkAccountClicked()
		{
			UnitySingleton<UIManager>.instance.Show("SignInPopup", LayerType.Popup, ViewTransitionType.Active, null, new SignInPopup.ViewData
			{
				type = SignInPopup.Type.SignIn
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060070F1 RID: 28913 RVA: 0x000F4F10 File Offset: 0x000F3110
		public void OnLogoutButtonClicked()
		{
			if (GameServerAPI.LoginState.payload.isGuest)
			{
				UnitySingleton<UIManager>.instance.Show("SignInPopup", LayerType.Popup, ViewTransitionType.Active, null, new SignInPopup.ViewData
				{
					type = SignInPopup.Type.Logout
				}, LayerQueueType.Normal, "", 0.8f, false, null);
				return;
			}
			string log_out = I2L.log_out;
			string confirm_log_out = I2L.confirm_log_out;
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, confirm_log_out, false, log_out, delegate(bool ok)
			{
				if (ok)
				{
					HomeController.Logout(null);
				}
			}, true);
		}

		// Token: 0x060070F2 RID: 28914 RVA: 0x000F4F9C File Offset: 0x000F319C
		public void OnCommandsButtonClicked()
		{
			UnitySingleton<UIManager>.instance.Show("CommandPopup", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060070F3 RID: 28915 RVA: 0x000F4FC9 File Offset: 0x000F31C9
		public void OnSFXSliderValueChange(float value)
		{
			UserSettings.SfxVolume = 1f / (this.sfxSlider.maxValue - this.sfxSlider.minValue) * value;
		}

		// Token: 0x060070F4 RID: 28916 RVA: 0x000F4FF0 File Offset: 0x000F31F0
		private int GetCurrentSfxSliderValue()
		{
			float num = 1f / (this.sfxSlider.maxValue - this.sfxSlider.minValue);
			return Mathf.RoundToInt(UserSettings.SfxVolume / num);
		}

		// Token: 0x060070F5 RID: 28917 RVA: 0x000F5027 File Offset: 0x000F3227
		public void OnMusicSliderValueChange(float value)
		{
			UserSettings.MusicVolume = 1f / (this.musicSlider.maxValue - this.musicSlider.minValue) * value;
		}

		// Token: 0x060070F6 RID: 28918 RVA: 0x000F5050 File Offset: 0x000F3250
		private int GetCurrentMusicSliderValue()
		{
			float num = 1f / (this.musicSlider.maxValue - this.musicSlider.minValue);
			return Mathf.RoundToInt(UserSettings.MusicVolume / num);
		}

		// Token: 0x060070F7 RID: 28919 RVA: 0x000F5087 File Offset: 0x000F3287
		public void OnClickHelpCenter()
		{
			if (!HttpConstants.Current.helpCenterUrl.IsOk())
			{
				return;
			}
			Application.OpenURL(HttpConstants.Current.helpCenterUrl);
		}

		// Token: 0x060070F8 RID: 28920 RVA: 0x000F50AA File Offset: 0x000F32AA
		[Button]
		public void OnClickDeleteAccount()
		{
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, I2L.delete_account_confirm, false, delegate(bool okay)
			{
				if (!okay)
				{
					return;
				}
				ClientData.CommonData.RequestDelete();
				ClientData.Save(delegate(FluxAction a)
				{
					if (a.error != null)
					{
						UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, a.error.errorMessage, true, null, true);
						return;
					}
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.success, I2L.success, false, delegate()
					{
						HomeController.Logout(null);
					}, true);
				});
			}, true);
		}

		// Token: 0x060070F9 RID: 28921 RVA: 0x000F50E4 File Offset: 0x000F32E4
		public void ShowLoadTotalAxieGuide()
		{
			UnitySingleton<UIManager>.instance.Show("Home/FullTextDialog", LayerType.Popup, ViewTransitionType.Active, null, new FullTextDialog.ViewData
			{
				title = I2L.guide_total_axie_title,
				content = I2L.guide_total_axie_content.Replace("{MaxLoad}", HttpConstants.Current.common.axieMaxLoad.ToString())
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x04002EAC RID: 11948
		[SerializeField]
		private Button btnLinkAccount;

		// Token: 0x04002EAD RID: 11949
		[SerializeField]
		private Button btnLogout;

		// Token: 0x04002EAE RID: 11950
		[SerializeField]
		private Button btnCommands;

		// Token: 0x04002EAF RID: 11951
		[SerializeField]
		private Button btnDelete;

		// Token: 0x04002EB0 RID: 11952
		[SerializeField]
		private TextMeshProUGUI tmpVersion;

		// Token: 0x04002EB1 RID: 11953
		[SerializeField]
		private Slider musicSlider;

		// Token: 0x04002EB2 RID: 11954
		[SerializeField]
		private Slider sfxSlider;

		// Token: 0x04002EB3 RID: 11955
		[SerializeField]
		private Toggle mobileModeToggle;

		// Token: 0x04002EB4 RID: 11956
		[SerializeField]
		private Toggle quickSelectKeysToggle;

		// Token: 0x04002EB5 RID: 11957
		[SerializeField]
		private Toggle unlimitedAxiesToggle;

		// Token: 0x04002EB6 RID: 11958
		[SerializeField]
		private Toggle esportToggle;

		// Token: 0x04002EB7 RID: 11959
		[SerializeField]
		private Toggle showOpponentStickerToggle;

		// Token: 0x04002EB8 RID: 11960
		[SerializeField]
		private Toggle fullscreenToggle;

		// Token: 0x04002EB9 RID: 11961
		[SerializeField]
		private StripeDropdown dropdownResolution;

		// Token: 0x04002EBA RID: 11962
		[SerializeField]
		private GameObject[] standaloneLayers;

		// Token: 0x04002EBB RID: 11963
		private HomeSettingView.ViewData viewData;

		// Token: 0x04002EBC RID: 11964
		private bool initialized;

		// Token: 0x02000C7D RID: 3197
		public class ViewData
		{
			// Token: 0x04002EBD RID: 11965
			public bool isInBattle;
		}
	}
}
