using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000A2F RID: 2607
	public class AdminService
	{
		// Token: 0x06006483 RID: 25731 RVA: 0x000CA3A1 File Offset: 0x000C85A1
		public static List<IProfileData> GetPlayers()
		{
			AdminService.InitIfNeed();
			return AdminService.players;
		}

		// Token: 0x06006484 RID: 25732 RVA: 0x000CA3AD File Offset: 0x000C85AD
		public static void SetPlayers(List<IProfileData> list)
		{
			AdminService.InitIfNeed();
			AdminService.players = list;
			AdminService.Save();
		}

		// Token: 0x06006485 RID: 25733 RVA: 0x000CA3C0 File Offset: 0x000C85C0
		public static void AddPlayer(params IProfileData[] list)
		{
			AdminService.InitIfNeed();
			foreach (IProfileData item in list)
			{
				AdminService.players.AddIfNotExist(item, (IProfileData x) => x.userID);
			}
			AdminService.Save();
		}

		// Token: 0x06006486 RID: 25734 RVA: 0x000CA418 File Offset: 0x000C8618
		public static void RemovePlayer(params IProfileData[] list)
		{
			AdminService.InitIfNeed();
			for (int i = 0; i < list.Length; i++)
			{
				IProfileData data = list[i];
				AdminService.players.RemoveAll((IProfileData x) => x.userID == data.userID);
			}
			AdminService.Save();
		}

		// Token: 0x06006487 RID: 25735 RVA: 0x000CA468 File Offset: 0x000C8668
		public static void Save()
		{
			AdminService.InitIfNeed();
			string path = Path.Combine(Application.persistentDataPath, "admin_liveview_players.json");
			string contents = JsonConvert.SerializeObject(AdminService.players);
			File.WriteAllText(path, contents);
		}

		// Token: 0x06006488 RID: 25736 RVA: 0x000CA49C File Offset: 0x000C869C
		private static void InitIfNeed()
		{
			if (AdminService.players == null)
			{
				string path = Path.Combine(Application.persistentDataPath, "admin_liveview_players.json");
				if (File.Exists(path))
				{
					AdminService.players = JsonConvert.DeserializeObject<List<IProfileData>>(File.ReadAllText(path));
				}
				if (AdminService.players == null)
				{
					AdminService.players = new List<IProfileData>();
				}
			}
			AdminService.players.RemoveAll((IProfileData x) => x == null);
		}

		// Token: 0x0400265C RID: 9820
		private const string key = "admin_liveview_players.json";

		// Token: 0x0400265D RID: 9821
		private static List<IProfileData> players;
	}
}
