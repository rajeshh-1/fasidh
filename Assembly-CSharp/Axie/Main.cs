using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Axie.Toast.Core;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using ICSharpCode.SharpZipLib.Zip;
using MobileConsole;
using Newtonsoft.Json;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000EDF RID: 3807
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{

	})]
	public class Main : UnitySingleton<Main>
	{
		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x06007B29 RID: 31529 RVA: 0x001128C6 File Offset: 0x00110AC6
		public static bool IsInHome
		{
			get
			{
				return !Main.quitting && Main.isInHome;
			}
		}

		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x06007B2A RID: 31530 RVA: 0x001128D6 File Offset: 0x00110AD6
		public static bool IsInCardBattle
		{
			get
			{
				return !Main.quitting && Main.isInCardBattle;
			}
		}

		// Token: 0x06007B2B RID: 31531 RVA: 0x001128E6 File Offset: 0x00110AE6
		protected override void Awake()
		{
			base.Awake();
			Application.runInBackground = true;
			ZipConstants.DefaultCodePage = Encoding.UTF8.CodePage;
			AppAndDeviceInfo.InjectCustomInfos = new Func<string>(Main.InjectCustomInfos);
		}

		// Token: 0x06007B2C RID: 31532 RVA: 0x00112914 File Offset: 0x00110B14
		private void Start()
		{
			if (!string.IsNullOrEmpty(Application.absoluteURL))
			{
				this.Instance_LinkActivated(Application.absoluteURL);
			}
			Application.deepLinkActivated += this.Instance_LinkActivated;
			if (Locator<WindowsDeeplinkRegister>.Instance == null)
			{
				Locator<WindowsDeeplinkRegister>.Set(new WindowsDeeplinkRegister(new Action<string>(this.Instance_LinkActivated)));
			}
			Application.targetFrameRate = 60;
			Screen.sleepTimeout = -1;
			Application.quitting += delegate()
			{
				Main.quitting = true;
			};
			base.StartCoroutine(Main.EditLogConsole());
			this.InitLocalNotification();
		}

		// Token: 0x06007B2D RID: 31533 RVA: 0x001129A9 File Offset: 0x00110BA9
		[RuntimeInitializeOnLoadMethod]
		private static void RunOnStart()
		{
			UnitySingleton<Main>.TouchInstance();
		}

		// Token: 0x06007B2E RID: 31534 RVA: 0x001129B0 File Offset: 0x00110BB0
		protected override void InitManager()
		{
			Main.CheckScene(SceneManager.GetActiveScene().name);
		}

		// Token: 0x06007B2F RID: 31535 RVA: 0x001129CF File Offset: 0x00110BCF
		public static void Quit()
		{
			PlayerPrefs.Save();
			Main.quitting = true;
			BattleConnector.instance.SetOfflineMode(true);
			BattleConnector.instance.Disconnect(false);
			Application.Quit();
		}

		// Token: 0x06007B30 RID: 31536 RVA: 0x001129F8 File Offset: 0x00110BF8
		private static string InjectCustomInfos()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format("Version {0}-{1}", Application.version, GlobalFlags.BuildNumber));
			stringBuilder.AppendLine("--- User Info ---");
			if (!string.IsNullOrEmpty(GameServerAPI.LoginState.userID))
			{
				LoginData loginState = GameServerAPI.LoginState;
				stringBuilder.AppendLine("userId: " + loginState.userID);
				stringBuilder.AppendLine("accessToken: " + loginState.accessToken);
				stringBuilder.AppendLine("refreshToken: " + loginState.refreshToken);
				stringBuilder.AppendLine("accessTokenExpiresAt: " + loginState.accessTokenExpiresAt.ToString());
				stringBuilder.AppendLine("accessTokenExpiresIn: " + loginState.accessTokenExpiresIn.ToString());
				TokenPayload payload = loginState.payload;
				if (payload != null)
				{
					stringBuilder.AppendLine("roles: " + string.Join(",", payload.roles));
					stringBuilder.AppendLine("roninAddress: " + payload.roninAddress);
					stringBuilder.AppendLine("exp: " + payload.exp.ToString());
				}
			}
			if (!string.IsNullOrEmpty(GameServerAPI.ProfileState.userID))
			{
				ProfileData profileState = GameServerAPI.ProfileState;
				stringBuilder.AppendLine("name: " + profileState.name);
				stringBuilder.AppendLine("level: " + profileState.level.ToString());
				stringBuilder.AppendLine("avatar: " + profileState.avatar);
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("--- User Detail ---");
			stringBuilder.AppendLine(JsonConvert.SerializeObject(GameServerAPI.LoginState));
			stringBuilder.AppendLine(JsonConvert.SerializeObject(GameServerAPI.ProfileState));
			stringBuilder.AppendLine(JsonConvert.SerializeObject(GameServerAPI.Store));
			if (SceneManager.GetActiveScene().name == "CardBattle")
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("--- Battle State ---");
				BattleController battleController = UnityEngine.Object.FindObjectOfType<BattleController>();
				if (battleController != null)
				{
					stringBuilder.AppendLine(JsonConvert.SerializeObject(battleController.battleState));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06007B31 RID: 31537 RVA: 0x00112C2A File Offset: 0x00110E2A
		private static void CheckScene(string sceneName)
		{
			Main.isInHome = (string.CompareOrdinal(sceneName, "Home") == 0);
			Main.isInCardBattle = sceneName.Contains("CardBattle");
		}

		// Token: 0x06007B32 RID: 31538 RVA: 0x00112C50 File Offset: 0x00110E50
		public static void LoadScene(string sceneName, UnityAction onComplete = null)
		{
			if (SceneManager.GetActiveScene().name == sceneName)
			{
				Debug.LogError("already at scene: " + sceneName);
				if (onComplete != null)
				{
					onComplete();
				}
				return;
			}
			Main.CheckScene(sceneName);
			UnitySingleton<Main>.instance.StartCoroutine(Main.LoadAsyncScene(sceneName, onComplete, null));
		}

		// Token: 0x06007B33 RID: 31539 RVA: 0x00112CA5 File Offset: 0x00110EA5
		public static AsyncOperation PreloadScene(string sceneName)
		{
			Main.CheckScene(sceneName);
			ToastManager.Unlock();
			AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName);
			asyncOperation.allowSceneActivation = false;
			return asyncOperation;
		}

		// Token: 0x06007B34 RID: 31540 RVA: 0x00112CBF File Offset: 0x00110EBF
		private static IEnumerator LoadAsyncScene(string sceneName, UnityAction onComplete = null, UnityAction<float> onUpdate = null)
		{
			ToastManager.Unlock();
			AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
			while (!asyncLoad.isDone)
			{
				if (onUpdate != null)
				{
					onUpdate(asyncLoad.progress);
				}
				yield return null;
			}
			if (onComplete != null)
			{
				onComplete();
			}
			yield break;
		}

		// Token: 0x06007B35 RID: 31541 RVA: 0x000072EE File Offset: 0x000054EE
		[Conditional("UNITY_IOS")]
		private static void iPhoneXSetup()
		{
		}

		// Token: 0x06007B36 RID: 31542 RVA: 0x00112CDC File Offset: 0x00110EDC
		private void OnApplicationPause(bool pause)
		{
			this.OnApplicationPause_LocalNotification(pause);
		}

		// Token: 0x06007B37 RID: 31543 RVA: 0x00112CE5 File Offset: 0x00110EE5
		private void Instance_LinkActivated(string url)
		{
			Debug.Log("[DeepLink] " + url);
			Main.deepLinks.Enqueue(url);
		}

		// Token: 0x06007B38 RID: 31544 RVA: 0x00112D02 File Offset: 0x00110F02
		private void InitLocalNotification()
		{
			LocalPushNotification.Init();
			LocalPushNotification.ClearAllNotifications();
		}

		// Token: 0x06007B39 RID: 31545 RVA: 0x00112D10 File Offset: 0x00110F10
		private void OnApplicationPause_LocalNotification(bool pause)
		{
			if (!Application.isMobilePlatform)
			{
				return;
			}
			if (!pause)
			{
				LocalPushNotification.ClearAllNotifications();
				return;
			}
			foreach (LocalNotificationInfo localNotificationInfo in Locator<DataSystem>.Instance.Get<LocalNotificationInfos>(null))
			{
				if (localNotificationInfo.enable)
				{
					try
					{
						using (List<LocalNotificationTrigger>.Enumerator enumerator2 = Main.notiTriggers.GetEnumerator())
						{
							while (enumerator2.MoveNext() && !enumerator2.Current.TryTrigger(localNotificationInfo))
							{
							}
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
			}
		}

		// Token: 0x06007B3A RID: 31546 RVA: 0x00112DCC File Offset: 0x00110FCC
		private static IEnumerator EditLogConsole()
		{
			LogConsole logConsole = null;
			WaitForSeconds wait = new WaitForSeconds(1f);
			int counter = 0;
			while (logConsole == null)
			{
				yield return wait;
				logConsole = UnityEngine.Object.FindObjectOfType<LogConsole>();
				int num = counter;
				counter = num + 1;
				if (counter > 5)
				{
					yield break;
				}
			}
			Button component = logConsole.logButon.GetComponent<Button>();
			Color consoleLogColor = HttpConstants.Current.common.consoleLogColor;
			consoleLogColor.a = component.targetGraphic.color.a;
			component.targetGraphic.color = consoleLogColor;
			yield break;
		}

		// Token: 0x06007B3B RID: 31547 RVA: 0x00112DD4 File Offset: 0x00110FD4
		[EasyButtons.Button]
		public static void GotoPath(string path)
		{
			if (path.StartsWith("http"))
			{
				Application.OpenURL(path);
				return;
			}
			foreach (string text in (from x in path.Split(';', StringSplitOptions.None)
			select x.Trim()).ToList<string>())
			{
				List<object> initData = new List<object>();
				int num = text.IndexOf('(');
				string viewName = text.Substring(0, num).Trim();
				string text2 = text.Substring(num, text.Length - num).Trim(new char[]
				{
					'(',
					')'
				}).Trim();
				if (text2.Length > 0)
				{
					initData = (from x in text2.Split(',', StringSplitOptions.None)
					select x.Trim() into x
					where x.IsOk()
					select x).ToList<object>();
				}
				UnitySingleton<UIManager>.instance.Show(viewName, null, LayerType.Popup, ViewTransitionType.Active, null, initData, LayerQueueType.Normal, 0.5f, false);
			}
		}

		// Token: 0x06007B3C RID: 31548 RVA: 0x00112F5C File Offset: 0x0011115C
		[EasyButtons.Button]
		public static void GoToFeature(string featureId)
		{
			if (!HttpConstants.Current.featurePaths.ContainsKey(featureId))
			{
				Debug.LogError("Could not find feature path for feature id " + featureId);
				return;
			}
			FeatureInfo featureInfo = Locator<DataSystem>.Instance.Get<FeatureInfos>(null).Get(featureId);
			bool flag = featureInfo != null && GameServerAPI.UserItems.Find(featureId) != null;
			if (featureInfo == null)
			{
				Debug.LogError("Could not find feature with id " + featureId);
				return;
			}
			if (!flag)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, featureInfo.unlockGuide2L, true, null, true);
				return;
			}
			Runner.StartCoroutine(Main.GotoFeaturePath(HttpConstants.Current.featurePaths[featureId]), null);
		}

		// Token: 0x06007B3D RID: 31549 RVA: 0x00113000 File Offset: 0x00111200
		[EasyButtons.Button]
		public static void GoToFeaturePath(string featurePath)
		{
			Runner.StartCoroutine(Main.GotoFeaturePath(featurePath), null);
		}

		// Token: 0x06007B3E RID: 31550 RVA: 0x0011300F File Offset: 0x0011120F
		private static IEnumerator GotoFeaturePath(string featurePath)
		{
			string[] array = featurePath.Split(';', StringSplitOptions.None);
			foreach (string text in array)
			{
				string[] array3 = text.Split(':', StringSplitOptions.None);
				if (array3.Length >= 2)
				{
					string text2 = array3[0];
					string viewName = array3[1];
					string text3 = (array3.Length >= 3) ? text.Substring(text2.Length + viewName.Length + 2) : "";
					Debug.Log("Go to path: " + text);
					if (text2 == "View")
					{
						if (string.IsNullOrWhiteSpace(text3))
						{
							UnitySingleton<UIManager>.instance.Show(viewName, LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
						}
						else
						{
							UnitySingleton<UIManager>.instance.Show(viewName, LayerType.Popup, ViewTransitionType.Active, null, text3, LayerQueueType.Normal, "", 0.8f, false, null);
						}
					}
					else if (text2 == "Panel")
					{
						if (string.IsNullOrWhiteSpace(text3))
						{
							UnitySingleton<UIManager>.instance.Show(viewName, LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
						}
						else
						{
							UnitySingleton<UIManager>.instance.Show(viewName, LayerType.Panel, ViewTransitionType.Active, null, text3, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
						}
					}
					else if (text2 == "Button")
					{
						int i = 0;
						while (i < 3)
						{
							GameObject gameObject = GameObject.Find(viewName);
							Button button = (gameObject != null) ? gameObject.GetComponent<Button>() : null;
							if (button != null)
							{
								Button.ButtonClickedEvent onClick = button.onClick;
								if (onClick == null)
								{
									break;
								}
								onClick.Invoke();
								break;
							}
							else
							{
								Debug.Log(string.Format("Trigger button: isnull: {0} - path: {1}", button == null, viewName));
								yield return null;
								int num = i;
								i = num + 1;
							}
						}
					}
					yield return null;
					viewName = null;
				}
			}
			string[] array2 = null;
			yield break;
		}

		// Token: 0x04003628 RID: 13864
		public static bool quitting;

		// Token: 0x04003629 RID: 13865
		private static bool isInHome;

		// Token: 0x0400362A RID: 13866
		private static bool isInCardBattle;

		// Token: 0x0400362B RID: 13867
		public static readonly Queue<string> deepLinks = new Queue<string>();

		// Token: 0x0400362C RID: 13868
		private static List<LocalNotificationTrigger> notiTriggers = new List<LocalNotificationTrigger>
		{
			new ExactTime_NotiTrigger(),
			new FromTime_NotiTrigger(),
			new ForagingBoxFull_NotiTrigger(),
			new RecurringTime_NotiTrigger(),
			new UnlockCraftingRecipe_NotiTrigger()
		};
	}
}
