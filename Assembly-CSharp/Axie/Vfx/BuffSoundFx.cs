using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x0200136E RID: 4974
	public class BuffSoundFx : SoundFx<BuffSoundFx>
	{
		// Token: 0x06008FF0 RID: 36848 RVA: 0x00158BEA File Offset: 0x00156DEA
		public override void Preload(params string[] keys)
		{
			this.asyncLoader(keys, delegate(Dictionary<string, AudioClip> cls)
			{
				this.clips = cls;
			});
		}
	}
}
