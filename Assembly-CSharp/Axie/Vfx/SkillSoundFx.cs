using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x02001383 RID: 4995
	public class SkillSoundFx : SoundFx<SkillSoundFx>
	{
		// Token: 0x06009053 RID: 36947 RVA: 0x0015A297 File Offset: 0x00158497
		public override void Preload(params string[] keys)
		{
			this.asyncLoader(keys, delegate(Dictionary<string, AudioClip> cls)
			{
				this.clips = cls;
			});
		}

		// Token: 0x06009054 RID: 36948 RVA: 0x0015A2B1 File Offset: 0x001584B1
		public static string KeyFly(string name)
		{
			return name + "_fly";
		}

		// Token: 0x06009055 RID: 36949 RVA: 0x0015A2BE File Offset: 0x001584BE
		public static string KeyAttack(string name)
		{
			return name + "_attack";
		}

		// Token: 0x06009056 RID: 36950 RVA: 0x0015A2CB File Offset: 0x001584CB
		public static string KeyHit(string name)
		{
			return name + "_hit";
		}
	}
}
