using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x020009EA RID: 2538
	public class MailService
	{
		// Token: 0x06006365 RID: 25445 RVA: 0x000C5B58 File Offset: 0x000C3D58
		public static bool InjectMails(UserMailsData userMails)
		{
			bool result = false;
			List<Env.InjectMail.MailData> source = new List<Env.InjectMail.MailData>(HttpConstants.Current.injectMail.mails);
			List<long> mailIds = (from x in source
			select x.id).ToList<long>();
			userMails.RemoveAll((UserMail x) => x.id < 0L && !mailIds.Contains(x.id));
			using (IEnumerator<Env.InjectMail.MailData> enumerator = (from x in source
			where x != null
			select x).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Env.InjectMail.MailData smMail = enumerator.Current;
					if (smMail.isValid())
					{
						DateTime d = smMail.expiresAt.FromUnixTimeS();
						TimeSpan timeSpan = d - DateTime.UtcNow;
						userMails.RemoveAll((UserMail x) => x.id == smMail.id);
						UserMail item = new UserMail
						{
							id = smMail.id,
							sender = smMail.sender,
							title = smMail.title,
							content = smMail.content,
							isRead = MailService.IsReadInjectedMail(smMail.id),
							isClaimed = true,
							expiresAt = smMail.expiresAt,
							extraDatasLocal = new Dictionary<string, object>
							{
								{
									"local_time",
									d.ToLocalTime().ToShortDateString() + " " + d.ToLocalTime().ToShortTimeString()
								},
								{
									"span",
									((int)timeSpan.TotalSeconds).GetDetailTimeFormat(true)
								}
							}
						};
						userMails.Add(item);
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06006366 RID: 25446 RVA: 0x000C5D64 File Offset: 0x000C3F64
		private static bool IsReadInjectedMail(long mailID)
		{
			return MailService.GetInjectedMails().SafeGet(mailID.ToString(), false);
		}

		// Token: 0x06006367 RID: 25447 RVA: 0x000C5D78 File Offset: 0x000C3F78
		public static void SetReadInjectedMail(long mailID)
		{
			if (mailID > 0L)
			{
				return;
			}
			MailService.GetInjectedMails()[mailID.ToString()] = true;
			MailService.SetInjectedMails(MailService.GetInjectedMails());
			UserMail userMail = GameServerAPI.UserMails.Find(mailID.ToString());
			if (!userMail.isRead)
			{
				userMail.isRead = true;
				GameServerAPI.Store.SetState(TheReducer<UserMailsData>.StateName, GameServerAPI.UserMails, true);
			}
		}

		// Token: 0x06006368 RID: 25448 RVA: 0x000C5DE0 File Offset: 0x000C3FE0
		private static Dictionary<string, bool> GetInjectedMails()
		{
			if (MailService.cache == null && File.Exists(MailService.filePath))
			{
				MailService.cache = JsonConvert.DeserializeObject<Dictionary<string, bool>>(File.ReadAllText(MailService.filePath));
			}
			if (MailService.cache == null)
			{
				MailService.cache = new Dictionary<string, bool>();
			}
			string[] array = MailService.cache.Keys.ToArray<string>();
			Env.InjectMail injectMail = HttpConstants.Current.injectMail;
			List<Env.InjectMail.MailData> list = (injectMail != null) ? injectMail.mails : null;
			if (list != null)
			{
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					string key = array2[i];
					if (list.All((Env.InjectMail.MailData x) => x.id.ToString() != key))
					{
						MailService.cache.Remove(key);
					}
				}
			}
			return MailService.cache;
		}

		// Token: 0x06006369 RID: 25449 RVA: 0x000C5E9C File Offset: 0x000C409C
		private static void SetInjectedMails(Dictionary<string, bool> data)
		{
			File.WriteAllText(MailService.filePath, JsonConvert.SerializeObject(data));
		}

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x0600636A RID: 25450 RVA: 0x000C5EAE File Offset: 0x000C40AE
		private static string filePath
		{
			get
			{
				return Path.Combine(Application.persistentDataPath, GameServerAPI.LoginState.userID, "injected_mails.json");
			}
		}

		// Token: 0x0400259F RID: 9631
		private static Dictionary<string, bool> cache;
	}
}
