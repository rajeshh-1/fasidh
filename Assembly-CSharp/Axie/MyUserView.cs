using System;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CBD RID: 3261
	public class MyUserView : MonoBehaviour
	{
		// Token: 0x0600724C RID: 29260 RVA: 0x000FAC8D File Offset: 0x000F8E8D
		private void Start()
		{
			GameServerAPI.RegisterStateChangeEvent<ProfileData>(new Action<ProfileData, ProfileData>(this.OnProfileChanged));
			SignalHub.Bind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.UpdateUserInfoText));
			this.Reload();
		}

		// Token: 0x0600724D RID: 29261 RVA: 0x000FACB7 File Offset: 0x000F8EB7
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			SignalHub.UnBind<LocalizationUpdateSignal>(new Action<LocalizationUpdateSignal>(this.UpdateUserInfoText));
			GameServerAPI.UnregisterStateChangeEvent<ProfileData>(new Action<ProfileData, ProfileData>(this.OnProfileChanged));
		}

		// Token: 0x0600724E RID: 29262 RVA: 0x000FACE3 File Offset: 0x000F8EE3
		private void OnProfileChanged(ProfileData newProfileData, ProfileData profileData)
		{
			this.Reload();
		}

		// Token: 0x0600724F RID: 29263 RVA: 0x000FACEC File Offset: 0x000F8EEC
		private void Reload()
		{
			UserItemsData userItems = GameServerAPI.UserItems;
			ProfileData profileState = GameServerAPI.ProfileState;
			if (profileState == null)
			{
				return;
			}
			profileState.ReloadLevel();
			this.UpdateUserInfoText(null);
			int quantity = userItems.SafeFind("exp").quantity;
			ExpLevelInfos.LevelProgress levelProgress = Locator<DataSystem>.Instance.Get<ExpLevelInfos>(null).GetLevelProgress(quantity);
			this.textExp.SafeText(string.Format("{0}/{1}", levelProgress.CurrentExp, levelProgress.LevelExp));
			this.expSlider.value = levelProgress.Progress;
			this.banObj.SafeActive(profileState.banUntil.FromUnixTimeS() > DateTime.UtcNow);
		}

		// Token: 0x06007250 RID: 29264 RVA: 0x000FAD98 File Offset: 0x000F8F98
		private void UpdateUserInfoText(LocalizationUpdateSignal _ = null)
		{
			ProfileData profileState = GameServerAPI.ProfileState;
			if (profileState == null)
			{
				return;
			}
			this.textName.SafeText(profileState.name);
			this.textLevel.SafeText(I2L.level_number.Replace("{number}", profileState.level.ToString()));
		}

		// Token: 0x06007251 RID: 29265 RVA: 0x000FADE8 File Offset: 0x000F8FE8
		public void OnClickEditPlayerName()
		{
			ProfileData profileState = GameServerAPI.ProfileState;
			if (profileState == null)
			{
				return;
			}
			if (profileState.timesOfNameChanged > 1)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.used_up_change_name, true, null, true);
				return;
			}
			UIManager instance = UnitySingleton<UIManager>.instance;
			string viewName = "CommonPromt";
			LayerType layerType = LayerType.Popup;
			ViewTransitionType transitionType = ViewTransitionType.Active;
			UnityAction<BaseUIView> onShownCompleted = null;
			CommonPromt.ViewData viewData = new CommonPromt.ViewData();
			viewData.defaultValue = profileState.name;
			viewData.title = I2L.edit_player_name_title;
			viewData.minLength = new int?(1);
			viewData.maxLength = new int?(48);
			viewData.onOk = delegate(string newName)
			{
				string message = I2L.confirm_edit_player_name.Replace("{name}", newName);
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, message, true, delegate()
				{
					GameServerAPI.Dispatch(FluxActions.UpdateName(newName), delegate(FluxAction action)
					{
						if (action.error != null)
						{
							UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
						}
					});
				}, true);
			};
			instance.Show(viewName, layerType, transitionType, onShownCompleted, viewData, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x04002FD3 RID: 12243
		[SerializeField]
		private TextMeshProUGUI textName;

		// Token: 0x04002FD4 RID: 12244
		[SerializeField]
		private TextMeshProUGUI textLevel;

		// Token: 0x04002FD5 RID: 12245
		[SerializeField]
		private TextMeshProUGUI textExp;

		// Token: 0x04002FD6 RID: 12246
		[SerializeField]
		private Slider expSlider;

		// Token: 0x04002FD7 RID: 12247
		[SerializeField]
		private GameObject banObj;

		// Token: 0x04002FD8 RID: 12248
		private const int maxChangeNameTimes = 1;
	}
}
