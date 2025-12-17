using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Axie
{
	// Token: 0x020008F1 RID: 2289
	[RequireComponent(typeof(AudioSource))]
	public class FighterSoundController : MonoBehaviour
	{
		// Token: 0x060060C4 RID: 24772 RVA: 0x000BBC50 File Offset: 0x000B9E50
		private void Awake()
		{
			this.audioSource = base.GetComponent<AudioSource>();
			this.sfxDictionary = new Dictionary<string, ValueTuple<AudioClip, AudioClip>>();
			this.sfxDictionary.Add("attack/melee/mouth-bite", new ValueTuple<AudioClip, AudioClip>(this.biteSfx, this.biteImpactSfx));
			this.sfxDictionary.Add("atk-long-horn", new ValueTuple<AudioClip, AudioClip>(this.heavyHornSfx, this.heavyHornImpactSfx));
			this.sfxDictionary.Add("atk-short-horn", new ValueTuple<AudioClip, AudioClip>(this.lightHornSfx, this.lightHornImpactSfx));
			this.sfxDictionary.Add("atk-back-melee", new ValueTuple<AudioClip, AudioClip>(this.lightHornSfx, this.lightHornImpactSfx));
			this.sfxDictionary.Add("atk-multi-tail-slap", new ValueTuple<AudioClip, AudioClip>(this.shortTail, null));
			this.sfxDictionary.Add("atk-short-tail", new ValueTuple<AudioClip, AudioClip>(this.lightHornSfx, this.lightHornImpactSfx));
			this.sfxDictionary.Add("atk-long-tail", new ValueTuple<AudioClip, AudioClip>(this.longTail, this.longTailImpact));
		}

		// Token: 0x060060C5 RID: 24773 RVA: 0x000BBD56 File Offset: 0x000B9F56
		public void PlayMoveAhead()
		{
			this.audioSource.PlayOneShot(this.moveAheadSfx);
		}

		// Token: 0x060060C6 RID: 24774 RVA: 0x000BBD69 File Offset: 0x000B9F69
		public void PlayEvade()
		{
			this.audioSource.PlayOneShot(this.evade);
		}

		// Token: 0x060060C7 RID: 24775 RVA: 0x000BBD7C File Offset: 0x000B9F7C
		public void PlayCounter()
		{
			this.audioSource.PlayOneShot(this.counter);
		}

		// Token: 0x060060C8 RID: 24776 RVA: 0x000BBD8F File Offset: 0x000B9F8F
		public void PlayHeal()
		{
			this.audioSource.PlayOneShot(this.heal);
		}

		// Token: 0x060060C9 RID: 24777 RVA: 0x000BBDA2 File Offset: 0x000B9FA2
		public void PlayBonusDamage()
		{
			this.audioSource.PlayOneShot(this.bonusDamage);
		}

		// Token: 0x040021AF RID: 8623
		[HideInInspector]
		public AudioSource audioSource;

		// Token: 0x040021B0 RID: 8624
		[Header("Situation")]
		public AudioClip moveAheadSfx;

		// Token: 0x040021B1 RID: 8625
		public AudioClip evade;

		// Token: 0x040021B2 RID: 8626
		public AudioClip counter;

		// Token: 0x040021B3 RID: 8627
		public AudioClip heal;

		// Token: 0x040021B4 RID: 8628
		public AudioClip bonusDamage;

		// Token: 0x040021B5 RID: 8629
		[Header("Melee Attacks")]
		public AudioClip biteSfx;

		// Token: 0x040021B6 RID: 8630
		public AudioClip biteImpactSfx;

		// Token: 0x040021B7 RID: 8631
		public AudioClip heavyHornSfx;

		// Token: 0x040021B8 RID: 8632
		public AudioClip heavyHornImpactSfx;

		// Token: 0x040021B9 RID: 8633
		public AudioClip lightHornSfx;

		// Token: 0x040021BA RID: 8634
		public AudioClip lightHornImpactSfx;

		// Token: 0x040021BB RID: 8635
		public AudioClip longTail;

		// Token: 0x040021BC RID: 8636
		public AudioClip longTailImpact;

		// Token: 0x040021BD RID: 8637
		public AudioClip shortTail;

		// Token: 0x040021BE RID: 8638
		public AudioClip shortTailImpact;

		// Token: 0x040021BF RID: 8639
		[TupleElementNames(new string[]
		{
			"attack",
			"hit"
		})]
		private Dictionary<string, ValueTuple<AudioClip, AudioClip>> sfxDictionary;
	}
}
