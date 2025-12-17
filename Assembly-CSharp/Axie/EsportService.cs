using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;

namespace Axie
{
	// Token: 0x020009E5 RID: 2533
	public class EsportService
	{
		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06006358 RID: 25432 RVA: 0x000C55A2 File Offset: 0x000C37A2
		private static UserEsportData UserEsportData
		{
			get
			{
				return Locator<DataSystem>.Instance.Get<UserEsportData>(null);
			}
		}

		// Token: 0x06006359 RID: 25433 RVA: 0x000C55B0 File Offset: 0x000C37B0
		public static void TurnOn()
		{
			UserEsportData userEsportData = EsportService.UserEsportData;
			userEsportData.normalConfigs = new List<AxieConfig>(GameServerAPI.AxieConfigs.Items);
			foreach (AxieConfig axieConfig in userEsportData.axieConfigs)
			{
				GameServerAPI.Dispatch(FluxActions.UpsertAxieConfig(axieConfig.packedId, axieConfig));
			}
			using (List<AxieConfig>.Enumerator enumerator = userEsportData.normalConfigs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AxieConfig normalConfig = enumerator.Current;
					if (userEsportData.axieConfigs.FirstOrDefault((AxieConfig x) => x.packedId == normalConfig.packedId) == null)
					{
						AxieConfig config = new AxieConfig(normalConfig.axieID, normalConfig.axieType, normalConfig.userID);
						GameServerAPI.Dispatch(FluxActions.UpsertAxieConfig(normalConfig.packedId, config));
					}
				}
			}
			userEsportData.axieConfigs.Clear();
			userEsportData.MarkDirty();
			ClientData.CommonData.esportMode = true;
			ClientData.Save(null);
		}

		// Token: 0x0600635A RID: 25434 RVA: 0x000C56E8 File Offset: 0x000C38E8
		public static void TurnOff()
		{
			UserEsportData userEsportData = EsportService.UserEsportData;
			userEsportData.axieConfigs = new List<AxieConfig>(GameServerAPI.AxieConfigs.Items);
			userEsportData.MarkDirty();
			UserItemsData userItems = GameServerAPI.UserItems;
			RuneInfos runeInfos = Locator<DataSystem>.Instance.Get<RuneInfos>(null);
			CharmInfos source = Locator<DataSystem>.Instance.Get<CharmInfos>(null);
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			SeasonInfo recentSeason = UnitySingleton<SeasonService>.instance.GetRecentSeason();
			using (List<AxieConfig>.Enumerator enumerator = userEsportData.normalConfigs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AxieConfig config = enumerator.Current;
					List<string> list = new List<string>();
					foreach (string text in config.runes)
					{
						RuneInfo runeInfo = runeInfos.Get(text);
						if (runeInfo == null)
						{
							list.Add(text);
						}
						else if (recentSeason != null && runeInfo.seasonId != recentSeason.id)
						{
							if (runeInfo.seasonId >= 0)
							{
								list.Add(text);
							}
						}
						else
						{
							UserItem userItem = userItems.SafeFind(text);
							int num = dictionary.SafeGet(text, 0);
							if (userItem == null || num >= userItem.quantity)
							{
								list.Add(text);
							}
							else
							{
								dictionary.SafeSet(text, num + 1);
							}
						}
					}
					list.ForEach(delegate(string x)
					{
						config.runes.Remove(x);
					});
					List<PartType> list2 = new List<PartType>();
					using (Dictionary<PartType, CharmPoint>.Enumerator enumerator3 = config.charmPoints.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							KeyValuePair<PartType, CharmPoint> cp = enumerator3.Current;
							CharmInfo charmInfo = source.FirstOrDefault((CharmInfo x) => x.itemId == cp.Value.charm);
							if (charmInfo == null)
							{
								list2.Add(cp.Key);
							}
							else if (recentSeason != null && charmInfo.seasonId != recentSeason.id)
							{
								if (charmInfo.seasonId >= 0)
								{
									list2.Add(cp.Key);
								}
							}
							else
							{
								UserItem userItem2 = userItems.SafeFind(cp.Value.charm);
								int num2 = dictionary2.SafeGet(cp.Value.charm, 0);
								if (userItem2 == null || num2 >= userItem2.quantity)
								{
									list2.Add(cp.Key);
								}
								else
								{
									dictionary2.SafeSet(cp.Value.charm, num2 + 1);
								}
							}
						}
					}
					list2.ForEach(delegate(PartType x)
					{
						config.charmPoints.Remove(x);
					});
					GameServerAPI.Dispatch(FluxActions.UpsertAxieConfig(config.packedId, config));
				}
			}
			using (List<AxieConfig>.Enumerator enumerator = userEsportData.axieConfigs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AxieConfig axieConfig = enumerator.Current;
					if (userEsportData.normalConfigs.FirstOrDefault((AxieConfig x) => x.packedId == axieConfig.packedId) == null)
					{
						AxieConfig config2 = new AxieConfig(axieConfig.axieID, axieConfig.axieType, axieConfig.userID);
						GameServerAPI.Dispatch(FluxActions.UpsertAxieConfig(axieConfig.packedId, config2));
					}
				}
			}
			userEsportData.normalConfigs.Clear();
			ClientData.CommonData.esportMode = false;
			ClientData.Save(null);
		}
	}
}
