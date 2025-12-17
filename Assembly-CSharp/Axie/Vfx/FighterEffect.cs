using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using EasyButtons;
using Spine.Unity;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x02001373 RID: 4979
	public class FighterEffect : MonoBehaviour
	{
		// Token: 0x06009000 RID: 36864 RVA: 0x00158DA0 File Offset: 0x00156FA0
		[Button]
		public void Reset()
		{
			this.originPosition = base.transform.position;
			this.OnValidate();
		}

		// Token: 0x06009001 RID: 36865 RVA: 0x00158DB9 File Offset: 0x00156FB9
		private void OnValidate()
		{
			if (this.skeletonAnimation == null)
			{
				this.skeletonAnimation = base.GetComponentInChildren<SkeletonGraphic>();
			}
		}

		// Token: 0x06009002 RID: 36866 RVA: 0x00158DD5 File Offset: 0x00156FD5
		private void Awake()
		{
			this.OnValidate();
		}

		// Token: 0x06009003 RID: 36867 RVA: 0x00158DDD File Offset: 0x00156FDD
		public void HideBuff(string id)
		{
			BuffEffect.HideBuff(base.gameObject, id);
		}

		// Token: 0x06009004 RID: 36868 RVA: 0x00158DEB File Offset: 0x00156FEB
		public void PlayBuff(string id, Action<BuffEffect> callback = null)
		{
			BuffEffect.PlayBuff(base.gameObject, id, callback);
		}

		// Token: 0x06009005 RID: 36869 RVA: 0x00158DFB File Offset: 0x00156FFB
		[Button]
		public void PlayBuffTest(string id)
		{
			BuffEffect.PlayBuff(base.gameObject, id, null);
		}

		// Token: 0x1700187F RID: 6271
		// (get) Token: 0x06009006 RID: 36870 RVA: 0x00158E0B File Offset: 0x0015700B
		// (set) Token: 0x06009007 RID: 36871 RVA: 0x00158E13 File Offset: 0x00157013
		public Vector3 originPosition { get; set; }

		// Token: 0x06009008 RID: 36872 RVA: 0x00158E1C File Offset: 0x0015701C
		public void Start()
		{
			this.originPosition = base.transform.position;
		}

		// Token: 0x06009009 RID: 36873 RVA: 0x00158E2F File Offset: 0x0015702F
		private void OnDisable()
		{
			FighterEffectEvent fighterEffectEvent = this.onDisable;
			if (fighterEffectEvent == null)
			{
				return;
			}
			fighterEffectEvent.Invoke(this);
		}

		// Token: 0x0600900A RID: 36874 RVA: 0x00158E42 File Offset: 0x00157042
		private void OnSkillAttack(SkillEffect skillEffect, string animAttack)
		{
			AttackEvent attackEvent = this.onSkillAttack;
			if (attackEvent != null)
			{
				attackEvent.Invoke(skillEffect, animAttack);
			}
			UnitySingleton<SkillSoundFx>.instance.PlayOneShot(SkillSoundFx.KeyAttack(skillEffect.name));
		}

		// Token: 0x0600900B RID: 36875 RVA: 0x00158E6C File Offset: 0x0015706C
		private void OnSkillThrow(SkillEffect skillEffect, float duration)
		{
			ThrowEvent throwEvent = this.onSkillThrow;
			if (throwEvent != null)
			{
				throwEvent.Invoke(skillEffect, duration);
			}
			UnitySingleton<SkillSoundFx>.instance.PlayOneShot(SkillSoundFx.KeyFly(skillEffect.name));
		}

		// Token: 0x0600900C RID: 36876 RVA: 0x00158E96 File Offset: 0x00157096
		private void OnSkillHit(SkillEffect skillEffect, string animDefense)
		{
			HitEvent hitEvent = this.onSkillHit;
			if (hitEvent != null)
			{
				hitEvent.Invoke(skillEffect, animDefense);
			}
			UnitySingleton<SkillSoundFx>.instance.Stop(SkillSoundFx.KeyFly(skillEffect.name));
			UnitySingleton<SkillSoundFx>.instance.PlayOneShot(SkillSoundFx.KeyHit(skillEffect.name));
		}

		// Token: 0x0600900D RID: 36877 RVA: 0x00158ED5 File Offset: 0x001570D5
		private void OnSkillStartLoop(SkillEffect skillEffect)
		{
			SkillEffectEvent skillEffectEvent = this.onSkillStartLoop;
			if (skillEffectEvent == null)
			{
				return;
			}
			skillEffectEvent.Invoke(skillEffect);
		}

		// Token: 0x0600900E RID: 36878 RVA: 0x00158EE8 File Offset: 0x001570E8
		private void OnSkillEndLoop(SkillEffect skillEffect)
		{
			SkillEffectEvent skillEffectEvent = this.onSkillEndLoop;
			if (skillEffectEvent == null)
			{
				return;
			}
			skillEffectEvent.Invoke(skillEffect);
		}

		// Token: 0x0600900F RID: 36879 RVA: 0x00158EFB File Offset: 0x001570FB
		private void OnSkillBack(SkillEffect skillEffect)
		{
			SkillEffectEvent skillEffectEvent = this.onSkillBack;
			if (skillEffectEvent == null)
			{
				return;
			}
			skillEffectEvent.Invoke(skillEffect);
		}

		// Token: 0x06009010 RID: 36880 RVA: 0x00158F0E File Offset: 0x0015710E
		private void OnSkillStart(SkillEffect skillEffect)
		{
			SkillEffectEvent skillEffectEvent = this.onSkillStart;
			if (skillEffectEvent == null)
			{
				return;
			}
			skillEffectEvent.Invoke(skillEffect);
		}

		// Token: 0x06009011 RID: 36881 RVA: 0x00158F21 File Offset: 0x00157121
		private void OnSkillEnd(SkillEffect skillEffect)
		{
			SkillEffectEvent skillEffectEvent = this.onSkillEnd;
			if (skillEffectEvent == null)
			{
				return;
			}
			skillEffectEvent.Invoke(skillEffect);
		}

		// Token: 0x06009012 RID: 36882 RVA: 0x00158F34 File Offset: 0x00157134
		[Button]
		public void PlaySkill(List<FighterEffect> targets, string id, string attackAnimation, int loop, int hitCount, Action<List<SkillEffect>> callback)
		{
			this.SpawnSkill(targets, id, loop, hitCount, delegate(List<SkillEffect> skillEffects)
			{
				Action<List<SkillEffect>> callback2 = callback;
				if (callback2 != null)
				{
					callback2(skillEffects);
				}
				for (int i = 0; i < skillEffects.Count; i++)
				{
					SkillEffect effect = skillEffects[i];
					Runner.RunAfterSeconds((float)i * 0.25f, delegate
					{
						effect.Play(attackAnimation, null);
					}, null);
				}
			});
		}

		// Token: 0x06009013 RID: 36883 RVA: 0x00158F70 File Offset: 0x00157170
		private void SpawnSkill(List<FighterEffect> targets, string id, int loop, int hitCount, Action<List<SkillEffect>> callback)
		{
			FighterEffect.<>c__DisplayClass32_0 CS$<>8__locals1 = new FighterEffect.<>c__DisplayClass32_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.id = id;
			CS$<>8__locals1.hitCount = hitCount;
			CS$<>8__locals1.callback = callback;
			CS$<>8__locals1.loop = loop;
			this.defenders = targets;
			CS$<>8__locals1.loaded = false;
			CS$<>8__locals1.<SpawnSkill>g__loadSelectedEffects|0();
			if (CS$<>8__locals1.selectedEffects.Count < CS$<>8__locals1.hitCount)
			{
				for (int i = CS$<>8__locals1.selectedEffects.Count; i <= CS$<>8__locals1.hitCount; i++)
				{
					Action<string, Action<SkillEffect>> asyncLoader = SkillEffect.asyncLoader;
					string arg = CS$<>8__locals1.id ?? "";
					Action<SkillEffect> arg2;
					if ((arg2 = CS$<>8__locals1.<>9__4) == null)
					{
						arg2 = (CS$<>8__locals1.<>9__4 = delegate(SkillEffect template)
						{
							SkillEffect skillEffect = UnityEngine.Object.Instantiate<SkillEffect>(template, Vector3.zero, Quaternion.identity, CS$<>8__locals1.<>4__this.transform);
							Transform transform = skillEffect.transform;
							transform.localPosition = Vector3.zero;
							transform.localScale = 54f * Vector3.one;
							skillEffect.name = CS$<>8__locals1.id;
							skillEffect.SafeActive(!SkillEffect.multipleEffect);
							base.<SpawnSkill>g__loadSelectedEffects|0();
							if (CS$<>8__locals1.selectedEffects.Count == CS$<>8__locals1.hitCount)
							{
								base.<SpawnSkill>g__onLoaded|1();
							}
						});
					}
					asyncLoader(arg, arg2);
				}
				return;
			}
			CS$<>8__locals1.<SpawnSkill>g__onLoaded|1();
		}

		// Token: 0x04004606 RID: 17926
		public SkeletonGraphic skeletonAnimation;

		// Token: 0x04004608 RID: 17928
		public List<FighterEffect> defenders = new List<FighterEffect>();

		// Token: 0x04004609 RID: 17929
		[HideInInspector]
		public SkillEffectEvent onSkillStart = new SkillEffectEvent();

		// Token: 0x0400460A RID: 17930
		[HideInInspector]
		public SkillEffectEvent onSkillStartLoop = new SkillEffectEvent();

		// Token: 0x0400460B RID: 17931
		[HideInInspector]
		public AttackEvent onSkillAttack = new AttackEvent();

		// Token: 0x0400460C RID: 17932
		[HideInInspector]
		public ThrowEvent onSkillThrow = new ThrowEvent();

		// Token: 0x0400460D RID: 17933
		[HideInInspector]
		public HitEvent onSkillHit = new HitEvent();

		// Token: 0x0400460E RID: 17934
		[HideInInspector]
		public SkillEffectEvent onSkillEndLoop = new SkillEffectEvent();

		// Token: 0x0400460F RID: 17935
		[HideInInspector]
		public SkillEffectEvent onSkillBack = new SkillEffectEvent();

		// Token: 0x04004610 RID: 17936
		[HideInInspector]
		public SkillEffectEvent onSkillEnd = new SkillEffectEvent();

		// Token: 0x04004611 RID: 17937
		[HideInInspector]
		public FighterEffectEvent onDisable = new FighterEffectEvent();
	}
}
