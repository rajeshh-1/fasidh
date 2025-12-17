using System;
using System.Runtime.CompilerServices;
using Analytic;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000FE4 RID: 4068
	public class SplashController : MonoBehaviour
	{
		// Token: 0x06007F64 RID: 32612 RVA: 0x0011E726 File Offset: 0x0011C926
		private void Awake()
		{
			this.imgDarkOverlay.color = Color.black;
			Debug.developerConsoleVisible = false;
			SplashController.started = true;
		}

		// Token: 0x06007F65 RID: 32613 RVA: 0x0011E744 File Offset: 0x0011C944
		private void Start()
		{
			SignalHub.Emit<AppOpenSignal>(new AppOpenSignal());
			SignalHub.Emit<AxieShieldSignal>(new AxieShieldSignal());
			this.versionText.text = string.Format("Ver. {0}-{1}", Application.version, GlobalFlags.BuildNumber);
			UnitySingleton<UIManager>.instance.Show("InstallerView", LayerType.Popup, ViewTransitionType.Active, delegate(BaseUIView view)
			{
				this.installerView = (view as InstallerView);
			}, null, LayerQueueType.Normal, "", 0f, false, null);
			this.installerView.description = "";
			this.installerView.title = "";
			this.installerView.size = "";
			SequenceJobs sequenceJobs = new SequenceJobs(new Job[]
			{
				new InitAddressableV2Job(),
				new ParallelJobs(new Job[]
				{
					this.initMixerJob,
					new PreloadAssets(),
					new InitMorphRenderRT(),
					new InitAudioJob(),
					new InitSpineRenderSystem(),
					new OverrideTMPSpriteAssetJob()
				})
			});
			SequenceJobs sequenceJobs2 = new SequenceJobs("UserDataJobs", new Job[]
			{
				new CheckHUBAccessTokenJob(),
				new WaitForInitGameServerAPIJob(),
				new AutoLoginJob(new Action(this.AutoLogin), () => this.isGotProfile),
				new InitAPIService(),
				new InitDataAfterLogin(),
				new ParallelJobs(new Job[]
				{
					new LoadUserDBJob(),
					new FetchStartUserData(),
					new LoadMyAxiesJob(),
					new LoadMyTeamsJob(),
					new LoadUserItemsJob(),
					new PreloadShopDataJob(),
					new GetMissionListJob(),
					new PreloadDailyEventDataJob(),
					new LoadBlessingData(),
					new LoadProfileBadgesJob(),
					new LoadUserLevelRewardsJob(),
					new InitAxieCheckinJob()
				}),
				new ValidateTeamsJob()
			});
			SequenceJobs sequenceJobs3 = new SequenceJobs("MainJobs", new Job[]
			{
				new InitFirebaseJob(),
				new ParallelJobs(new Job[]
				{
					this.baseSystemsJob,
					new FetchRemoteConfigJob(true),
					new InitDataSystemJob(),
					new FadeSplashSceneJob(this.imgDarkOverlay)
				}),
				new LambdaJob(new Action(SplashController.InitAnalyticOnOpenApp)),
				new CheckMaintenanceJob(),
				new CheckForceUpdateJob(),
				new CheckEmulatorJob(),
				new CheckMultipleInstancesJob(),
				new FetchRemoteDataJob(),
				new InitL10NSystem(),
				new ParallelJobs(new Job[]
				{
					sequenceJobs2,
					sequenceJobs
				}),
				new InitRoguelikeJob(),
				new ShowIDFAConsentDialog(),
				new LoadHomeSceneJob()
			});
			sequenceJobs3.OnProgressed = (Action<Job, float>)Delegate.Combine(sequenceJobs3.OnProgressed, new Action<Job, float>(delegate(Job _, float progress)
			{
				this.installerView.Percentage = progress;
			}));
			sequenceJobs3.OnComplete = (Action<Job>)Delegate.Combine(sequenceJobs3.OnComplete, new Action<Job>(delegate(Job _)
			{
				this.installerView.Hide();
				SignalHub.Emit<EndLoadingSignal>(new EndLoadingSignal());
			}));
			sequenceJobs3.Start();
		}

		// Token: 0x06007F66 RID: 32614 RVA: 0x0011EA10 File Offset: 0x0011CC10
		public void ListenerEscapeKey()
		{
			float time = Time.time;
			if (time - this.lastTimeTap < 1f)
			{
				this.numberTap++;
				if (this.numberTap >= 2)
				{
					Main.Quit();
				}
			}
			else
			{
				this.numberTap = 1;
				UnitySingleton<UIManager>.instance.Show("ToastMessage", LayerType.Toast, ViewTransitionType.Active, null, new ToastMessageViewData
				{
					msg = I2L.press_again_to_exit
				}, LayerQueueType.Normal, "", 0f, false, null);
			}
			this.lastTimeTap = time;
		}

		// Token: 0x06007F67 RID: 32615 RVA: 0x0011EA90 File Offset: 0x0011CC90
		private void OnGotMyProfile()
		{
			if (GameServerAPI.ProfileState.banUntil.FromUnixTimeS() > DateTime.UtcNow)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.your_account_has_been_banned, false, new UnityAction(this.ShowLoginPopup), true);
				return;
			}
			string language = "en";
			if (Locator<L10NSystem>.Instance != null)
			{
				language = Locator<L10NSystem>.Instance.CurrentLanguageCode.ToString();
			}
			SignalHub.Emit<UserLoginSignal>(new UserLoginSignal
			{
				userId = GameServerAPI.LoginState.userID,
				roninAddress = GameServerAPI.LoginState.payload.roninAddress,
				language = language,
				avatar = GameServerAPI.ProfileState.avatarIndex,
				border = GameServerAPI.ProfileState.borderIndex
			});
			this.isGotProfile = true;
		}

		// Token: 0x06007F68 RID: 32616 RVA: 0x0011EB60 File Offset: 0x0011CD60
		private void AutoLogin()
		{
			LoginData loginState = GameServerAPI.LoginState;
			if (!loginState.accessToken.IsOk())
			{
				this.ShowLoginPopup();
				return;
			}
			if (!loginState.needRefreshToken())
			{
				SplashController.GetMyProfile(true, new Action(this.ShowLoginPopup), new Action(this.OnGotMyProfile), new Action(this.OnGotMyProfile));
				return;
			}
			if (loginState.refreshToken.IsOk())
			{
				GameServerAPI.Dispatch(FluxActions.RefreshToken(), delegate(FluxAction action)
				{
					if (action.error == null)
					{
						SplashController.GetMyProfile(true, new Action(this.ShowLoginPopup), new Action(this.OnGotMyProfile), new Action(this.OnGotMyProfile));
						return;
					}
					this.ShowLoginPopup();
				});
				return;
			}
			this.ShowLoginPopup();
		}

		// Token: 0x06007F69 RID: 32617 RVA: 0x0011EBE4 File Offset: 0x0011CDE4
		private void ShowLoginPopup()
		{
			UnitySingleton<UIManager>.instance.Show("LoginPopup_v2", LayerType.Popup, ViewTransitionType.Active, null, new LoginPopup_v2.ViewData
			{
				onLoggedIn = new UnityAction<bool>(this.<ShowLoginPopup>g__LoginCallback|14_0)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007F6A RID: 32618 RVA: 0x0011EC28 File Offset: 0x0011CE28
		private static void InitAnalyticOnOpenApp()
		{
			Env.Analytic analytic = HttpConstants.Current.analytic;
			if (!analytic.postUrl.IsOk() || !analytic.apiKey.IsOk())
			{
				return;
			}
			UnitySingleton<AnalyticManager>.instance.StartSession();
		}

		// Token: 0x06007F6B RID: 32619 RVA: 0x0011EC68 File Offset: 0x0011CE68
		public static void GetMyProfile(bool isTransparent, Action doShowLoginCallback, Action onCreatedProfileCallback, Action onGotProfileCallback)
		{
			SplashController.<>c__DisplayClass16_0 CS$<>8__locals1 = new SplashController.<>c__DisplayClass16_0();
			CS$<>8__locals1.doShowLoginCallback = doShowLoginCallback;
			CS$<>8__locals1.onCreatedProfileCallback = onCreatedProfileCallback;
			CS$<>8__locals1.isTransparent = isTransparent;
			CS$<>8__locals1.onGotProfileCallback = onGotProfileCallback;
			SplashController.<>c__DisplayClass16_0 CS$<>8__locals2 = CS$<>8__locals1;
			string roninAddress = GameServerAPI.LoginState.payload.roninAddress;
			CS$<>8__locals2.oldAddress = ((roninAddress != null) ? roninAddress.ToLower() : null);
			if (GameServerAPI.LoginState.isTokenValid())
			{
				CS$<>8__locals1.<GetMyProfile>g__checkAccountDelete|2();
				return;
			}
			if (GameServerAPI.LoginState.refreshToken.IsOk())
			{
				GameServerAPI.Dispatch(FluxActions.RefreshToken(), delegate(FluxAction action)
				{
					if (action.error == null)
					{
						base.<GetMyProfile>g__checkAccountDelete|2();
						return;
					}
					if (!CS$<>8__locals1.isTransparent)
					{
						UIManager instance = UnitySingleton<UIManager>.instance;
						string error = I2L.error;
						string errorMessage2L = action.error.errorMessage2L;
						bool closable = false;
						UnityAction onCallback;
						if ((onCallback = CS$<>8__locals1.<>9__11) == null)
						{
							onCallback = (CS$<>8__locals1.<>9__11 = delegate()
							{
								Action doShowLoginCallback4 = CS$<>8__locals1.doShowLoginCallback;
								if (doShowLoginCallback4 == null)
								{
									return;
								}
								doShowLoginCallback4();
							});
						}
						instance.ShowMessagePopup(error, errorMessage2L, closable, onCallback, true);
						return;
					}
					Action doShowLoginCallback3 = CS$<>8__locals1.doShowLoginCallback;
					if (doShowLoginCallback3 == null)
					{
						return;
					}
					doShowLoginCallback3();
				});
				return;
			}
			Action doShowLoginCallback2 = CS$<>8__locals1.doShowLoginCallback;
			if (doShowLoginCallback2 == null)
			{
				return;
			}
			doShowLoginCallback2();
		}

		// Token: 0x06007F6C RID: 32620 RVA: 0x0011ED04 File Offset: 0x0011CF04
		private static void ShowCreateProfile(Action doShowLoginCallback, Action onCreatedProfileCallback)
		{
			SplashController.<>c__DisplayClass18_0 CS$<>8__locals1 = new SplashController.<>c__DisplayClass18_0();
			CS$<>8__locals1.doShowLoginCallback = doShowLoginCallback;
			CS$<>8__locals1.onCreatedProfileCallback = onCreatedProfileCallback;
			CS$<>8__locals1.defaultName = I2L.guest + " " + NameGenerator.Get().ToTitleCase();
			if (!GameServerAPI.LoginState.payload.isGuest)
			{
				GameServerAPI.Dispatch(FluxActions.GetSMProfile(), delegate(FluxAction action)
				{
					if (action.error == null)
					{
						SplashController.SMProfile smprofile = JsonConvert.DeserializeObject<SplashController.SMProfile>(action.response);
						if (smprofile != null)
						{
							CS$<>8__locals1.defaultName = smprofile.name;
						}
					}
					base.<ShowCreateProfile>g__createProfile|1(CS$<>8__locals1.defaultName);
				});
				return;
			}
			CS$<>8__locals1.<ShowCreateProfile>g__createProfile|1(CS$<>8__locals1.defaultName);
		}

		// Token: 0x06007F73 RID: 32627 RVA: 0x0011EDF0 File Offset: 0x0011CFF0
		[CompilerGenerated]
		private void <ShowLoginPopup>g__LoginCallback|14_0(bool isGuest)
		{
			UnitySingleton<GameServerAPI>.instance.ClearAfterLoginStates();
			if (isGuest)
			{
				SplashController.ShowCreateProfile(new Action(this.ShowLoginPopup), new Action(this.OnGotMyProfile));
				return;
			}
			SplashController.GetMyProfile(false, new Action(this.ShowLoginPopup), new Action(this.OnGotMyProfile), new Action(this.OnGotMyProfile));
		}

		// Token: 0x04003978 RID: 14712
		public static bool started;

		// Token: 0x04003979 RID: 14713
		[SerializeField]
		private InitBaseSystemsJob baseSystemsJob;

		// Token: 0x0400397A RID: 14714
		[SerializeField]
		private InitMixerJob initMixerJob;

		// Token: 0x0400397B RID: 14715
		[SerializeField]
		private TextMeshProUGUI versionText;

		// Token: 0x0400397C RID: 14716
		[SerializeField]
		private Image imgDarkOverlay;

		// Token: 0x0400397D RID: 14717
		private InstallerView installerView;

		// Token: 0x0400397E RID: 14718
		private float lastTimeTap;

		// Token: 0x0400397F RID: 14719
		private int numberTap;

		// Token: 0x04003980 RID: 14720
		private bool isGotProfile;

		// Token: 0x02000FE5 RID: 4069
		public class SMProfile
		{
			// Token: 0x04003981 RID: 14721
			public string name;
		}
	}
}
