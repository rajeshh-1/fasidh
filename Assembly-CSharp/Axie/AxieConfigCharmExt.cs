using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000EE5 RID: 3813
	public static class AxieConfigCharmExt
	{
		// Token: 0x06007B5D RID: 31581 RVA: 0x00113563 File Offset: 0x00111763
		public static AxieData GetAxieData(this AxieConfig config)
		{
			return GameServerAPI.AxiesData.Find(config.Id);
		}

		// Token: 0x06007B5E RID: 31582 RVA: 0x00113578 File Offset: 0x00111778
		public static Dictionary<AxieClass, int> GetTotalPPs(this BaseAxieData axie)
		{
			PotentialPointInfos potentialPointInfos = Locators.DataSystem.Get<PotentialPointInfos>(null);
			Dictionary<AxieClass, int> dictionary = new Dictionary<AxieClass, int>();
			Dictionary<AxieClass, int> dictionary2;
			AxieClass @class;
			foreach (Part part in axie.GetParts())
			{
				if (!dictionary.ContainsKey(part.@class))
				{
					dictionary[part.@class] = 0;
				}
				dictionary2 = dictionary;
				@class = part.@class;
				dictionary2[@class]++;
			}
			foreach (AxieClass axieClass in dictionary.Keys.ToList<AxieClass>())
			{
				Dictionary<AxieClass, int> dictionary3 = dictionary;
				AxieClass key = axieClass;
				PotentialPointInfo fromPureness = potentialPointInfos.GetFromPureness(dictionary[axieClass]);
				dictionary3[key] = ((fromPureness != null) ? fromPureness.total : 0);
			}
			if (!dictionary.ContainsKey(axie.@class))
			{
				dictionary[axie.@class] = 0;
			}
			dictionary2 = dictionary;
			@class = axie.@class;
			dictionary2[@class] += HttpConstants.Current.common.bodyPotentialPoint;
			return dictionary;
		}

		// Token: 0x06007B5F RID: 31583 RVA: 0x001136C0 File Offset: 0x001118C0
		public static Dictionary<AxieClass, int> GetTotalPPs(this AxieConfig axieConfig)
		{
			return axieConfig.GetAxieData().GetTotalPPs();
		}

		// Token: 0x06007B60 RID: 31584 RVA: 0x001136D0 File Offset: 0x001118D0
		public static Dictionary<AxieClass, int> GetUsingPPs(this AxieConfig axieConfig)
		{
			if (axieConfig == null)
			{
				return null;
			}
			Dictionary<AxieClass, int> dictionary = new Dictionary<AxieClass, int>();
			foreach (CharmPoint charmPoint in axieConfig.charmPoints.Values)
			{
				foreach (KeyValuePair<AxieClass, int> keyValuePair in charmPoint.points)
				{
					if (!dictionary.ContainsKey(keyValuePair.Key))
					{
						dictionary[keyValuePair.Key] = 0;
					}
					Dictionary<AxieClass, int> dictionary2 = dictionary;
					AxieClass key = keyValuePair.Key;
					dictionary2[key] += keyValuePair.Value;
				}
			}
			return dictionary;
		}

		// Token: 0x06007B61 RID: 31585 RVA: 0x001137AC File Offset: 0x001119AC
		public static Dictionary<AxieClass, int> GetFreePPs(this AxieConfig axieConfig)
		{
			Dictionary<AxieClass, int> totalPPs = axieConfig.GetTotalPPs();
			Dictionary<AxieClass, int> usingPPs = axieConfig.GetUsingPPs();
			foreach (AxieClass axieClass in totalPPs.Keys.ToList<AxieClass>())
			{
				if (usingPPs.ContainsKey(axieClass))
				{
					Dictionary<AxieClass, int> dictionary = totalPPs;
					AxieClass key = axieClass;
					dictionary[key] -= usingPPs[axieClass];
				}
			}
			return totalPPs;
		}

		// Token: 0x06007B62 RID: 31586 RVA: 0x00113838 File Offset: 0x00111A38
		public static bool CanEquipCharm(this AxieConfig axieConfig, CharmInfo charmInfo, PartType partType)
		{
			return axieConfig.GetEquipedCharmPP(charmInfo, partType) != null;
		}

		// Token: 0x06007B63 RID: 31587 RVA: 0x00113848 File Offset: 0x00111A48
		public static Dictionary<AxieClass, int> GetEquipedCharmPP(this AxieConfig axieConfig, CharmInfo charmInfo, PartType partType)
		{
			Part part = axieConfig.GetAxieData().GetParts().FirstOrDefault((Part p) => p.type == partType);
			AxieClass @class = charmInfo.@class;
			if (@class != AxieClass.None && @class != part.@class)
			{
				return null;
			}
			Dictionary<AxieClass, int> freePPs = axieConfig.GetFreePPs();
			new Dictionary<AxieClass, int>();
			if (@class == AxieClass.None)
			{
				return AxieConfigCharmExt.GetEquipNeutralCharmPP(freePPs, charmInfo, part.@class);
			}
			int a;
			if (freePPs.TryGetValue(@class, out a))
			{
				return new Dictionary<AxieClass, int>
				{
					{
						@class,
						Mathf.Min(a, charmInfo.potentialPoint)
					}
				};
			}
			return null;
		}

		// Token: 0x06007B64 RID: 31588 RVA: 0x001138DC File Offset: 0x00111ADC
		private static Dictionary<AxieClass, int> GetEquipNeutralCharmPP(Dictionary<AxieClass, int> freePPs, CharmInfo charmInfo, AxieClass partClass)
		{
			List<AxieClass> list = (from @class in freePPs.Keys
			where @class != partClass
			orderby freePPs[@class], Array.IndexOf<AxieClass>(HttpConstants.Current.home.classesByOrder, @class)
			select @class).ToList<AxieClass>();
			list.Insert(0, partClass);
			Dictionary<AxieClass, int> dictionary = new Dictionary<AxieClass, int>();
			int num = charmInfo.potentialPoint;
			foreach (AxieClass axieClass in list)
			{
				if (freePPs[axieClass] != 0)
				{
					int num2 = Mathf.Min(freePPs[axieClass], num);
					dictionary[axieClass] = num2;
					num -= num2;
					Dictionary<AxieClass, int> freePPs2 = freePPs;
					AxieClass key = axieClass;
					freePPs2[key] -= num2;
					if (num == 0)
					{
						return dictionary;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06007B65 RID: 31589 RVA: 0x00113A08 File Offset: 0x00111C08
		public static bool TryEquipCharm(this AxieConfig axieConfig, CharmInfo charmInfo, PartType partType)
		{
			Dictionary<AxieClass, int> equipedCharmPP = axieConfig.GetEquipedCharmPP(charmInfo, partType);
			if (equipedCharmPP == null)
			{
				return false;
			}
			CharmPoint charmPoint;
			if (!axieConfig.charmPoints.TryGetValue(partType, out charmPoint))
			{
				charmPoint = (axieConfig.charmPoints[partType] = new CharmPoint());
			}
			charmPoint.charm = charmInfo.Id;
			charmPoint.points = equipedCharmPP;
			return true;
		}
	}
}
