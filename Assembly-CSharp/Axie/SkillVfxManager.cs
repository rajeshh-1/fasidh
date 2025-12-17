using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000A02 RID: 2562
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Home"
	})]
	public class SkillVfxManager : UnitySingleton<SkillVfxManager>
	{
		// Token: 0x060063BA RID: 25530 RVA: 0x000C6BEC File Offset: 0x000C4DEC
		protected override void InitManager()
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			this.skillVfxs = instance.Get<SkillVfxInfos>(null);
		}

		// Token: 0x060063BB RID: 25531 RVA: 0x000C6C0C File Offset: 0x000C4E0C
		public SkillVfxInfo GetSkill(string abilityId, AxieClass partClass, PartType partType, int partValue, AttackType attackType)
		{
			if (this.randoms.ContainsKey(abilityId))
			{
				return this.randoms[abilityId];
			}
			SkillVfxInfo skillVfxInfo = this.skillVfxs.FirstOrDefault((SkillVfxInfo x) => x.abilityId == abilityId);
			if (skillVfxInfo != null)
			{
				return skillVfxInfo;
			}
			skillVfxInfo = this.skillVfxs.FirstOrDefault((SkillVfxInfo x) => x.partClass == partClass && x.partType == partType && x.partValue == partValue);
			if (skillVfxInfo != null)
			{
				return skillVfxInfo;
			}
			List<SkillVfxInfo> list = (from x in this.skillVfxs
			where x.attackType == attackType
			select x).ToList<SkillVfxInfo>();
			int index = UnityEngine.Random.Range(0, list.Count);
			SkillVfxInfo skillVfxInfo2 = list[index];
			this.randoms.Add(abilityId, skillVfxInfo2);
			return skillVfxInfo2;
		}

		// Token: 0x060063BC RID: 25532 RVA: 0x000C6CEC File Offset: 0x000C4EEC
		public SkillVfxInfo GetSkill(string abilityId)
		{
			return this.skillVfxs.FirstOrDefault((SkillVfxInfo x) => x.abilityId == abilityId);
		}

		// Token: 0x040025D7 RID: 9687
		private SkillVfxInfos skillVfxs;

		// Token: 0x040025D8 RID: 9688
		private Dictionary<string, SkillVfxInfo> randoms = new Dictionary<string, SkillVfxInfo>();
	}
}
