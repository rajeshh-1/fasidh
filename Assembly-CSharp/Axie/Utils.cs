using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Axie.Evolution;
using AxieCore.Singleton;
using Core;
using MobileConsole;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001216 RID: 4630
	public class Utils
	{
		// Token: 0x06008987 RID: 35207 RVA: 0x00141336 File Offset: 0x0013F536
		public static bool HasAnyInput()
		{
			return Input.anyKey || Input.touchCount > 0;
		}

		// Token: 0x06008988 RID: 35208 RVA: 0x0014134C File Offset: 0x0013F54C
		public static bool IsTapDown()
		{
			bool result = false;
			if (Application.isEditor || !Application.isMobilePlatform)
			{
				result = Input.GetMouseButtonDown(0);
			}
			else if (Input.touchCount > 0)
			{
				result = (Input.GetTouch(0).phase == TouchPhase.Began);
			}
			return result;
		}

		// Token: 0x06008989 RID: 35209 RVA: 0x00141390 File Offset: 0x0013F590
		public static bool IsTapUp()
		{
			bool result = false;
			if (Application.isEditor || !Application.isMobilePlatform)
			{
				result = Input.GetMouseButtonUp(0);
			}
			else if (Input.touchCount > 0)
			{
				result = (Input.GetTouch(0).phase == TouchPhase.Ended);
			}
			return result;
		}

		// Token: 0x0600898A RID: 35210 RVA: 0x001413D4 File Offset: 0x0013F5D4
		public static Vector2 GetTapPosition()
		{
			if (Application.isEditor || !Application.isMobilePlatform)
			{
				return Input.mousePosition;
			}
			if (Input.touchCount > 0)
			{
				return Input.GetTouch(0).position;
			}
			return Vector3.zero;
		}

		// Token: 0x0600898B RID: 35211 RVA: 0x0014141C File Offset: 0x0013F61C
		public static string GetLocalFilePath(string url)
		{
			if (url.IsNullOrEmpty())
			{
				Debug.LogError("Null url");
				return url;
			}
			string text;
			if (url.CustomStartsWith("http"))
			{
				int num = url.IndexOf('/', 8);
				if (num == -1)
				{
					text = url;
				}
				else
				{
					text = url.Substring(num + 1);
				}
			}
			else
			{
				text = url;
			}
			int num2 = text.IndexOf('?');
			if (num2 != -1)
			{
				text = text.Substring(0, num2);
			}
			return Application.persistentDataPath + "/" + text;
		}

		// Token: 0x0600898C RID: 35212 RVA: 0x00141496 File Offset: 0x0013F696
		public static void CopyToClipboard(string content)
		{
			TextEditor textEditor = new TextEditor();
			textEditor.text = content;
			textEditor.SelectAll();
			textEditor.Copy();
		}

		// Token: 0x0600898D RID: 35213 RVA: 0x001414B0 File Offset: 0x0013F6B0
		public static void Share(string body, string filePath = null, string url = null, string subject = "", string mimeType = "text/plain", bool chooser = true, string completeMessage = "Copied to Clipboard")
		{
			NativeShare.Share(body, filePath, url, subject, mimeType, chooser, I2L.native_share_title);
			if (!Application.isEditor && Application.isMobilePlatform)
			{
				return;
			}
			Utils.CopyToClipboard(string.Concat(new string[]
			{
				subject,
				"\n",
				body,
				"\n",
				url,
				"\n",
				filePath
			}));
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.success, completeMessage, true, null, true);
		}

		// Token: 0x0600898E RID: 35214 RVA: 0x0014152C File Offset: 0x0013F72C
		private static void AddNumberToName(UnityEngine.Object view, int i)
		{
			int num = view.name.IndexOf("__(", StringComparison.Ordinal);
			if (num < 0)
			{
				view.name = string.Format("{0}__({1})", view.name, i);
				return;
			}
			string arg = view.name.Substring(0, num);
			view.name = string.Format("{0}__({1})", arg, i);
		}

		// Token: 0x0600898F RID: 35215 RVA: 0x00141594 File Offset: 0x0013F794
		public static void ShowCachedViews<TData>(GameObject prefab, IList<TData> datas, IList<GameObject> cacheViews, Action<GameObject, TData> setupFunc)
		{
			prefab.SafeActive(false);
			if (datas == null)
			{
				datas = new List<TData>();
			}
			if (cacheViews == null)
			{
				cacheViews = new List<GameObject>();
			}
			for (int i = 0; i < datas.Count; i++)
			{
				GameObject gameObject;
				if (i < cacheViews.Count)
				{
					gameObject = cacheViews[i];
				}
				else
				{
					gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab, prefab.transform.parent);
					cacheViews.Add(gameObject);
				}
				Utils.AddNumberToName(gameObject, i);
				gameObject.SafeActive(true);
				if (setupFunc != null)
				{
					setupFunc(gameObject, datas[i]);
				}
			}
			for (int j = datas.Count; j < cacheViews.Count; j++)
			{
				cacheViews[j].SafeActive(false);
			}
		}

		// Token: 0x06008990 RID: 35216 RVA: 0x0014163C File Offset: 0x0013F83C
		public static void ShowCachedViews<TData, TView>(TView template, IList<TData> datas, IList<TView> cacheViews, Action<TView, TData> setupFunc) where TView : Component
		{
			template.SafeActive(false);
			if (datas == null)
			{
				datas = new List<TData>();
			}
			if (cacheViews == null)
			{
				cacheViews = new List<TView>();
			}
			for (int i = 0; i < datas.Count; i++)
			{
				TView tview;
				if (i < cacheViews.Count)
				{
					tview = cacheViews[i];
				}
				else
				{
					tview = UnityEngine.Object.Instantiate<TView>(template, template.transform.parent);
					cacheViews.Add(tview);
				}
				Utils.AddNumberToName(tview, i);
				tview.SafeActive(true);
				if (setupFunc != null)
				{
					setupFunc(tview, datas[i]);
				}
			}
			for (int j = datas.Count; j < cacheViews.Count; j++)
			{
				cacheViews[j].SafeActive(false);
			}
		}

		// Token: 0x06008991 RID: 35217 RVA: 0x001416FC File Offset: 0x0013F8FC
		public static void ShowCachedViewsAppend<TData, TView>(TView template, IList<TData> datas, IList<TView> cacheViews, Action<TView, TData> setupFunc) where TView : Component
		{
			template.SafeActive(false);
			if (datas == null)
			{
				datas = new List<TData>();
			}
			if (cacheViews == null)
			{
				cacheViews = new List<TView>();
			}
			int i = 0;
			while (i < cacheViews.Count && cacheViews[i].gameObject.activeSelf)
			{
				i++;
			}
			for (int j = 0; j < datas.Count; j++)
			{
				TView tview;
				if (i < cacheViews.Count)
				{
					tview = cacheViews[i];
				}
				else
				{
					tview = UnityEngine.Object.Instantiate<TView>(template, template.transform.parent);
					cacheViews.Add(tview);
				}
				Utils.AddNumberToName(tview, j);
				tview.SafeActive(true);
				if (setupFunc != null)
				{
					setupFunc(tview, datas[j]);
				}
				i++;
			}
			while (i < cacheViews.Count)
			{
				cacheViews[i].SafeActive(false);
				i++;
			}
		}

		// Token: 0x06008992 RID: 35218 RVA: 0x001417E4 File Offset: 0x0013F9E4
		public static Texture2D LoadFromBase64String(string base64Image)
		{
			string[] array = base64Image.Split(',', StringSplitOptions.None);
			byte[] data = Convert.FromBase64String(array[array.Length - 1]);
			Texture2D texture2D = new Texture2D(320, 240);
			texture2D.LoadImage(data);
			return texture2D;
		}

		// Token: 0x06008993 RID: 35219 RVA: 0x00141820 File Offset: 0x0013FA20
		public static string FormatWithUserInfo(string message)
		{
			ProfileData profileState = GameServerAPI.ProfileState;
			if (string.IsNullOrEmpty(message) || profileState == null)
			{
				return message;
			}
			return message.Replace("{{user_name}}", profileState.name).Replace("{{user_id}}", profileState.userID).Replace("{{user_rank_tier}}", profileState.rankTier2L()).Replace("{{user_rank}}", profileState.rank2L()).Replace("{{user_tier}}", profileState.tier.ToRoman()).Replace("{{user_level}}", profileState.level.ToRoman()).Replace("{{user_crafting_level}}", CraftingService.GetLevel().ToString()).Replace("{{ronin_address}}", GameServerAPI.LoginState.payload.roninAddress);
		}

		// Token: 0x06008994 RID: 35220 RVA: 0x001418DC File Offset: 0x0013FADC
		public static string GetArg(string name)
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			int num = Array.LastIndexOf<string>(commandLineArgs, "-" + name);
			if (num != -1 && num < commandLineArgs.Length - 1)
			{
				return commandLineArgs[num + 1];
			}
			return string.Empty;
		}

		// Token: 0x06008995 RID: 35221 RVA: 0x00141918 File Offset: 0x0013FB18
		public static bool GetArg(string name, out string output)
		{
			output = Utils.GetArg(name);
			return output.IsOk();
		}

		// Token: 0x06008996 RID: 35222 RVA: 0x0014192C File Offset: 0x0013FB2C
		public static string GetPlatform()
		{
			RuntimePlatform platform = Application.platform;
			switch (platform)
			{
			case RuntimePlatform.OSXEditor:
				return "StandaloneOSX";
			case RuntimePlatform.OSXPlayer:
				return "StandaloneOSX";
			case RuntimePlatform.WindowsPlayer:
				return "StandaloneWindows64";
			case RuntimePlatform.OSXWebPlayer:
			case RuntimePlatform.OSXDashboardPlayer:
			case RuntimePlatform.WindowsWebPlayer:
			case (RuntimePlatform)6:
				break;
			case RuntimePlatform.WindowsEditor:
				return "StandaloneWindows64";
			case RuntimePlatform.IPhonePlayer:
				return "iOS";
			default:
				if (platform == RuntimePlatform.Android)
				{
					return "Android";
				}
				break;
			}
			return "StandaloneOSX";
		}

		// Token: 0x06008997 RID: 35223 RVA: 0x001419A8 File Offset: 0x0013FBA8
		public static List<object> TryLoadCSV(Type type, string content)
		{
			if (!content.IsOk())
			{
				return null;
			}
			Array array = CSVSerializer.Deserialize(type, content, CSVSerializer.Convension.SnakeCase);
			if (array != null)
			{
				return array.Cast<object>().ToList<object>();
			}
			return null;
		}

		// Token: 0x06008998 RID: 35224 RVA: 0x001419D8 File Offset: 0x0013FBD8
		public static List<T> TryLoadCSV<T>(string content)
		{
			if (!content.IsOk())
			{
				return null;
			}
			T[] array = CSVSerializer.Deserialize<T>(content, CSVSerializer.Convension.SnakeCase);
			if (array != null)
			{
				return array.Cast<T>().ToList<T>();
			}
			return null;
		}

		// Token: 0x06008999 RID: 35225 RVA: 0x00141A08 File Offset: 0x0013FC08
		public static List<object> TryLoadJson(Type type, string content)
		{
			if (!content.IsOk())
			{
				return null;
			}
			JArray jarray = JArray.Parse(content);
			if (jarray != null)
			{
				return (from jToken in jarray
				select jToken.ToObject(type)).ToList<object>();
			}
			return null;
		}

		// Token: 0x0600899A RID: 35226 RVA: 0x00141A50 File Offset: 0x0013FC50
		public static int GetTutorialQuantity(string tutorialId)
		{
			TutorialInfo tutorialInfo = Locator<DataSystem>.Instance.Get<TutorialInfos>(null).Get(tutorialId);
			if (tutorialInfo != null)
			{
				return GameServerAPI.UserItems.SafeFind(tutorialInfo.itemId).quantity;
			}
			return 0;
		}

		// Token: 0x0600899B RID: 35227 RVA: 0x00141A8C File Offset: 0x0013FC8C
		public static string FormatNumber(int number, string delimiter = ".")
		{
			string text = "";
			while (number >= 1000)
			{
				int num = number / 1000;
				int num2 = number % 1000;
				text = string.Format("{0:000}", num2) + ((text == "") ? "" : (delimiter + text));
				number = num;
			}
			return number.ToString() + ((text == "") ? "" : (delimiter + text));
		}

		// Token: 0x0600899C RID: 35228 RVA: 0x00141B14 File Offset: 0x0013FD14
		public static string FormatQuantity(int available, int required, int partCount = 2, bool coloring = true)
		{
			string str = string.Format("{0}", available);
			string str2 = (partCount == 2) ? string.Format("/{0}", required) : "";
			if (coloring)
			{
				if (available >= required)
				{
					str = string.Format("{0}{1}{2}", "<color=#A0E900>", available, "</color>");
				}
				else
				{
					str = string.Format("{0}{1}{2}", "<color=#FA4F45>", available, "</color>");
				}
			}
			return str + str2;
		}

		// Token: 0x0600899D RID: 35229 RVA: 0x00141B94 File Offset: 0x0013FD94
		public static string FormatQuantity(int quantity, bool positive)
		{
			if (positive)
			{
				return string.Format("{0}{1}{2}", "<color=#A0E900>", quantity, "</color>");
			}
			return string.Format("{0}{1}{2}", "<color=#FA4F45>", quantity, "</color>");
		}

		// Token: 0x0600899E RID: 35230 RVA: 0x00141BD0 File Offset: 0x0013FDD0
		public static Part GetPart(AxieData axieData, string abilityId)
		{
			foreach (Part part in axieData.parts)
			{
				if (part.abilityId == abilityId)
				{
					return part;
				}
			}
			return null;
		}

		// Token: 0x0600899F RID: 35231 RVA: 0x00141C34 File Offset: 0x0013FE34
		public static void FillCard(AxieData axieData, AxieConfig axieConfig, CardInfo cardInfo, CommonCard card, int cardHeight = 0)
		{
			cardInfo = JsonConvert.DeserializeObject<CardInfo>(JsonConvert.SerializeObject(cardInfo));
			CharmInfos source = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
			Part part = Utils.GetPart(axieData, cardInfo.abilityId);
			int num = cardInfo.energy;
			int num2 = cardInfo.attack;
			int num3 = cardInfo.defense;
			int num4 = cardInfo.healing;
			string @string = AxieTypeUtils.GetString(axieData.axieType);
			using (Dictionary<PartType, CharmPoint>.Enumerator enumerator = axieConfig.charmPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<PartType, CharmPoint> pair = enumerator.Current;
					if (pair.Key == part.type)
					{
						CharmInfo charmInfo = source.FirstOrDefault((CharmInfo x) => x.itemId == pair.Value.charm);
						if (charmInfo != null && !UnitySingleton<UserItemService>.instance.IsItemExpired(charmInfo.itemId))
						{
							num += charmInfo.energy;
							num2 += charmInfo.damage;
							num2 += (int)((float)(cardInfo.attack * charmInfo.dmgPct) / 100f);
							num3 += charmInfo.shield;
							num3 += (int)((float)(cardInfo.defense * charmInfo.shieldPct) / 100f);
							num4 += charmInfo.heal;
							num4 += (int)((float)(cardInfo.healing * charmInfo.healPct) / 100f);
						}
					}
				}
			}
			cardInfo.energy = num;
			cardInfo.attack = num2;
			cardInfo.defense = num3;
			cardInfo.healing = num4;
			if (cardHeight > 0)
			{
				card.ResizeByHeight((float)cardHeight);
			}
			card.ResetPosition();
			card.SetCardInfo(cardInfo, @string, part.skin);
			card.SetCharmInfo(axieConfig.GetCharmOfPart(part.type));
			card.ShowAvatar(false).ShowPart(true);
			card.ShowCharmInfo(true);
		}

		// Token: 0x060089A0 RID: 35232 RVA: 0x00141E14 File Offset: 0x00140014
		public static void FillCard(CardInfo cardInfo, string axieType, Part part, SimpleCard card)
		{
			int energy = cardInfo.energy;
			int attack = cardInfo.attack;
			int defense = cardInfo.defense;
			int healing = cardInfo.healing;
			cardInfo.energy = energy;
			cardInfo.attack = attack;
			cardInfo.defense = defense;
			cardInfo.healing = healing;
			card.SetCardInfo(cardInfo, axieType, part);
		}

		// Token: 0x060089A1 RID: 35233 RVA: 0x00141E62 File Offset: 0x00140062
		public static string GetStarterAxieRole(int axieId, int bodyStage)
		{
			return string.Format("role_{0}_{1:00}", axieId, bodyStage);
		}

		// Token: 0x060089A2 RID: 35234 RVA: 0x00141E7C File Offset: 0x0014007C
		public static bool Validate_EmailAndPassword_ForLogin(string email, string password, ref bool isValidEmail, ref bool isValidPassword, ref string errorMessage)
		{
			List<string> list = new List<string>();
			List<string> collection = new List<string>();
			List<string> collection2 = new List<string>();
			isValidEmail = Utils.Validate_Email(email, ref collection);
			isValidPassword = Utils.Validate_Password_ForLogin(password, ref collection2);
			bool flag = isValidEmail & isValidPassword;
			if (!flag)
			{
				list.AddRange(collection);
				list.AddRange(collection2);
			}
			errorMessage = string.Join("\n", list);
			return flag;
		}

		// Token: 0x060089A3 RID: 35235 RVA: 0x00141ED4 File Offset: 0x001400D4
		public static bool Validate_EmailAndPassword(string email, string password, ref bool isValidEmail, ref bool isValidPassword, ref string errorMessage)
		{
			List<string> list = new List<string>();
			List<string> collection = new List<string>();
			List<string> collection2 = new List<string>();
			isValidEmail = Utils.Validate_Email(email, ref collection);
			isValidPassword = Utils.Validate_Password(password, ref collection2);
			bool flag = isValidEmail & isValidPassword;
			if (!flag)
			{
				list.Add(I2L.notice_reject_password);
				list.AddRange(collection);
				list.AddRange(collection2);
			}
			errorMessage = string.Join("\n", list);
			return flag;
		}

		// Token: 0x060089A4 RID: 35236 RVA: 0x00141F38 File Offset: 0x00140138
		public static bool Validate_Email(string email, ref List<string> errorMessages)
		{
			bool flag = false;
			if (!string.IsNullOrWhiteSpace(email))
			{
				try
				{
					new MailAddress(email);
					flag = true;
				}
				catch (FormatException)
				{
					flag = false;
				}
			}
			if (!flag)
			{
				errorMessages.Add(I2L.notice_reject_invalid_email);
			}
			return flag;
		}

		// Token: 0x060089A5 RID: 35237 RVA: 0x00141F80 File Offset: 0x00140180
		public static bool Validate_Password_ForLogin(string password, ref List<string> errorMessages)
		{
			if (string.IsNullOrWhiteSpace(password))
			{
				errorMessages.Add(I2L.notice_reject_password_length);
			}
			return errorMessages.Count == 0;
		}

		// Token: 0x060089A6 RID: 35238 RVA: 0x00141FA0 File Offset: 0x001401A0
		public static bool Validate_Password(string password, ref List<string> errorMessages)
		{
			if (string.IsNullOrWhiteSpace(password) || password.Length < 8 || password.Length > 64)
			{
				errorMessages.Add(I2L.notice_reject_password_length);
			}
			if (!new Regex("^(?=.*\\d)").IsMatch(password))
			{
				errorMessages.Add(I2L.notice_reject_password_number);
			}
			Regex regex = new Regex("(?=.*[a-z])");
			Regex regex2 = new Regex("(?=.*[A-Z])");
			if (!regex.IsMatch(password) || !regex2.IsMatch(password))
			{
				errorMessages.Add(I2L.notice_reject_password_letter);
			}
			if (!new Regex("(?=.*[!\\\"#$%&\\'()*+,\\-\\.\\/:;<=>\\?@\\[\\\\\\]^_`{|}~])").IsMatch(password))
			{
				errorMessages.Add(I2L.notice_reject_password_special_character);
			}
			return errorMessages.Count == 0;
		}

		// Token: 0x060089A7 RID: 35239 RVA: 0x0014204C File Offset: 0x0014024C
		public static string GetDaySuffix(int day)
		{
			switch (day)
			{
			case 1:
				break;
			case 2:
				goto IL_34;
			case 3:
				goto IL_3A;
			default:
				switch (day)
				{
				case 21:
					break;
				case 22:
					goto IL_34;
				case 23:
					goto IL_3A;
				default:
					if (day != 31)
					{
						return "th";
					}
					break;
				}
				break;
			}
			return "st";
			IL_34:
			return "nd";
			IL_3A:
			return "rd";
		}

		// Token: 0x060089A8 RID: 35240 RVA: 0x001420A0 File Offset: 0x001402A0
		public static Dictionary<AxieClass, int> GetPotentialPoint(AxieClass bodyClass, List<AxieClass> partClasses)
		{
			Dictionary<AxieClass, int> dictionary = new Dictionary<AxieClass, int>();
			foreach (AxieClass axieClass in partClasses)
			{
				if (!dictionary.ContainsKey(axieClass))
				{
					dictionary[axieClass] = 0;
				}
				Dictionary<AxieClass, int> dictionary2 = dictionary;
				AxieClass key = axieClass;
				int num = dictionary2[key];
				dictionary2[key] = num + 1;
			}
			DataSystem instance = Locator<DataSystem>.Instance;
			PotentialPointInfos db = instance.Get<PotentialPointInfos>(null);
			dictionary = dictionary.ToDictionary((KeyValuePair<AxieClass, int> x) => x.Key, (KeyValuePair<AxieClass, int> x) => db.First((PotentialPointInfo r) => r.pureness == x.Value).total);
			if (!dictionary.ContainsKey(bodyClass))
			{
				dictionary.Add(bodyClass, 0);
			}
			Dictionary<AxieClass, int> dictionary3 = dictionary;
			dictionary3[bodyClass] += HttpConstants.Current.common.bodyPotentialPoint;
			return dictionary;
		}

		// Token: 0x060089A9 RID: 35241 RVA: 0x001421A0 File Offset: 0x001403A0
		public static string FormatTime(int seconds, int numOfPart, bool isShort = false)
		{
			int num = seconds / 86400;
			seconds -= num * 86400;
			int num2 = seconds / 3600;
			seconds -= num2 * 3600;
			int num3 = seconds / 60;
			seconds -= num3 * 60;
			return Utils.FormatTime(num, num2, num3, seconds, numOfPart, isShort);
		}

		// Token: 0x060089AA RID: 35242 RVA: 0x001421EC File Offset: 0x001403EC
		public static string FormatTime(TimeSpan timeSpan, int numOfPart, bool isShort = false)
		{
			int day = (timeSpan.Days > 0) ? timeSpan.Days : 0;
			int hour = (timeSpan.Hours > 0) ? timeSpan.Hours : 0;
			int minute = (timeSpan.Minutes > 0) ? timeSpan.Minutes : 0;
			int second = (timeSpan.Seconds > 0) ? timeSpan.Seconds : 0;
			return Utils.FormatTime(day, hour, minute, second, numOfPart, isShort);
		}

		// Token: 0x060089AB RID: 35243 RVA: 0x00142258 File Offset: 0x00140458
		public static string FormatTime(int day, int hour, int minute, int second, int numOfPart, bool isShort = false)
		{
			List<Tuple<int, string>> list = new List<Tuple<int, string>>();
			list.Add(new Tuple<int, string>(day, string.Format("{0}d", day)));
			list.Add(new Tuple<int, string>(hour, string.Format("{0}h", hour)));
			list.Add(new Tuple<int, string>(minute, string.Format("{0}m", minute)));
			list.Add(new Tuple<int, string>(second, string.Format("{0}s", second)));
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				if (list[0].Item1 == 0)
				{
					if (!isShort && list.Count <= numOfPart)
					{
						break;
					}
					list.RemoveAt(0);
				}
				i++;
			}
			string text = "";
			int num = 0;
			while (num < numOfPart && num < list.Count)
			{
				text += ((num == 0) ? list[num].Item2 : (" " + list[num].Item2));
				num++;
			}
			return text;
		}

		// Token: 0x060089AC RID: 35244 RVA: 0x00142364 File Offset: 0x00140564
		public static void ShowAxieEvolution(AxieData axieData, Action callback = null)
		{
			if (!AxieTypeUtils.IsRonin(axieData.axieType))
			{
				UnitySingleton<UIManager>.instance.Show("NewUI/AxieEvolution", LayerType.Panel, ViewTransitionType.Active, null, new AxieEvolution.ViewData
				{
					packedId = axieData.PackedId,
					isStarter = true,
					callback = callback
				}, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
				return;
			}
			if (HttpConstants.Current.common.enableEvolutionNFT)
			{
				UnitySingleton<UIManager>.instance.Show("NewUI/AxieEvolution", LayerType.Panel, ViewTransitionType.Active, null, new AxieEvolution.ViewData
				{
					packedId = axieData.PackedId,
					isStarter = false,
					callback = callback
				}, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
				return;
			}
			Application.OpenURL(HttpConstants.Current.axp.urlEvolveAxie.Replace("{id}", axieData.id.ToString()));
		}

		// Token: 0x060089AD RID: 35245 RVA: 0x00142436 File Offset: 0x00140636
		public static string GetTagSpriteName(string tag, bool iconOnly = false)
		{
			if (!iconOnly)
			{
				return "collectible-tag/" + tag;
			}
			return "collectible-tag/" + tag + "_icon_only";
		}

		// Token: 0x060089AE RID: 35246 RVA: 0x00142458 File Offset: 0x00140658
		public static string MD5File(string filePath)
		{
			if (!File.Exists(filePath))
			{
				return null;
			}
			string result;
			using (MD5 md = MD5.Create())
			{
				using (FileStream fileStream = File.OpenRead(filePath))
				{
					result = BitConverter.ToString(md.ComputeHash(fileStream)).Replace("-", "").ToLowerInvariant();
				}
			}
			return result;
		}

		// Token: 0x060089AF RID: 35247 RVA: 0x001424D0 File Offset: 0x001406D0
		public static Color ColorFromHex(string hex)
		{
			Color result;
			ColorUtility.TryParseHtmlString(hex, out result);
			return result;
		}

		// Token: 0x060089B0 RID: 35248 RVA: 0x001424E8 File Offset: 0x001406E8
		public static string GetChimeraTeamName(int teamId)
		{
			ChimeraTeamInfo chimeraTeamInfo;
			if (Locators.DataSystem.Get<ChimeraTeamInfos>(null).TryGet(teamId, out chimeraTeamInfo))
			{
				return I2L.SafeGet("Chimera/chimera_team.name." + chimeraTeamInfo.name, "", null);
			}
			return "";
		}

		// Token: 0x060089B1 RID: 35249 RVA: 0x0014252B File Offset: 0x0014072B
		public static string GetShortenName(string id, int len)
		{
			if (id.Length > len)
			{
				return id.Substring(0, len) + "***" + id.Substring(id.Length - len, len);
			}
			return id;
		}
	}
}
