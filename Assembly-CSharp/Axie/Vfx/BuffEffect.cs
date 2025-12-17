using System;
using System.Linq;
using AxieCore.Singleton;
using EasyButtons;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x02001366 RID: 4966
	public class BuffEffect : MonoBehaviour
	{
		// Token: 0x06008FD7 RID: 36823 RVA: 0x001585C8 File Offset: 0x001567C8
		public void CopyData()
		{
			BuffEffectData component = base.GetComponent<BuffEffectData>();
			this.animator = component.animator;
			this.clip = component.clip;
			this.looping = component.looping;
		}

		// Token: 0x06008FD8 RID: 36824 RVA: 0x00158600 File Offset: 0x00156800
		private void OnValidate()
		{
			if (this.animator == null)
			{
				this.animator = base.GetComponent<Animator>();
			}
		}

		// Token: 0x06008FD9 RID: 36825 RVA: 0x0015861C File Offset: 0x0015681C
		public void GenerateRuntimeAnimator()
		{
			if (this.animator.runtimeAnimatorController == null || this.animator.runtimeAnimatorController.name != base.name)
			{
				if (BuffEffect.controller == null)
				{
					BuffEffect.controller = Resources.Load<RuntimeAnimatorController>("Effects/AnimatorController");
				}
				AnimatorOverrideController animatorOverrideController = new AnimatorOverrideController(BuffEffect.controller);
				animatorOverrideController.name = base.name;
				animatorOverrideController["skill"] = this.clip;
				AnimatorOverrideController runtimeAnimatorController = animatorOverrideController;
				this.animator.runtimeAnimatorController = runtimeAnimatorController;
			}
		}

		// Token: 0x06008FDA RID: 36826 RVA: 0x001586A9 File Offset: 0x001568A9
		[Button]
		public void Play()
		{
			base.gameObject.SetActive(true);
			this.GenerateRuntimeAnimator();
			this.animator.SetTrigger(BuffEffect.Trigger);
			UnitySingleton<BuffSoundFx>.instance.PlayOneShot(base.name);
		}

		// Token: 0x06008FDB RID: 36827 RVA: 0x001586E0 File Offset: 0x001568E0
		private void LateUpdate()
		{
			bool leftSide = base.transform.lossyScale.x < 0f;
			base.transform.ForeachChildrenRecursive(delegate(Transform child)
			{
				if (child.name.Contains("@scaleX"))
				{
					Vector3 localScale = child.transform.localScale;
					localScale.x = (leftSide ? Mathf.Abs(localScale.x) : (-Mathf.Abs(localScale.x)));
					child.transform.localScale = localScale;
				}
				if (child.name.Contains("@scaleY"))
				{
					Vector3 localScale2 = child.transform.localScale;
					localScale2.y = (leftSide ? Mathf.Abs(localScale2.y) : (-Mathf.Abs(localScale2.y)));
					child.transform.localScale = localScale2;
				}
				if (child.name.Contains("@scaleZ"))
				{
					Vector3 localScale3 = child.transform.localScale;
					localScale3.z = (leftSide ? Mathf.Abs(localScale3.z) : (-Mathf.Abs(localScale3.z)));
					child.transform.localScale = localScale3;
				}
				if (child.name.Contains("@flipX"))
				{
					ParticleSystemRenderer component = child.GetComponent<ParticleSystemRenderer>();
					Vector3 flip = component.flip;
					flip = new Vector3((float)(leftSide ? 1 : 0), flip.y, flip.z);
					component.flip = flip;
				}
				if (child.name.Contains("@flipY"))
				{
					ParticleSystemRenderer component2 = child.GetComponent<ParticleSystemRenderer>();
					Vector3 flip2 = component2.flip;
					flip2 = new Vector3(flip2.x, (float)(leftSide ? 1 : 0), flip2.z);
					component2.flip = flip2;
				}
				if (child.name.Contains("@flipZ"))
				{
					ParticleSystemRenderer component3 = child.GetComponent<ParticleSystemRenderer>();
					Vector3 flip3 = component3.flip;
					flip3 = new Vector3(flip3.x, flip3.y, (float)(leftSide ? 1 : 0));
					component3.flip = flip3;
				}
			});
		}

		// Token: 0x06008FDC RID: 36828 RVA: 0x00158727 File Offset: 0x00156927
		public void OnStateEnter(StateEvent stateEvent)
		{
			BuffEffectEvent buffEffectEvent = this.onStart;
			if (buffEffectEvent == null)
			{
				return;
			}
			buffEffectEvent.Invoke(this);
		}

		// Token: 0x06008FDD RID: 36829 RVA: 0x0015873A File Offset: 0x0015693A
		public void OnStateExit(StateEvent stateEvent)
		{
			BuffEffectEvent buffEffectEvent = this.onEnd;
			if (buffEffectEvent != null)
			{
				buffEffectEvent.Invoke(this);
			}
			if (BuffEffect.multipleEffect)
			{
				if (this.looping)
				{
					this.animator.SetTrigger(BuffEffect.Trigger);
					return;
				}
				base.gameObject.SetActive(false);
			}
		}

		// Token: 0x06008FDE RID: 36830 RVA: 0x0015877C File Offset: 0x0015697C
		public static void HideBuff(GameObject target, string id)
		{
			BuffEffect[] array = (from x in target.GetComponentsInChildren<BuffEffect>(true)
			where x.name == id
			select x).ToArray<BuffEffect>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SafeActive(false);
			}
		}

		// Token: 0x06008FDF RID: 36831 RVA: 0x001587CC File Offset: 0x001569CC
		public static BuffEffect PlayBuff(GameObject target, string id, Action<BuffEffect> callback = null)
		{
			BuffEffect.<>c__DisplayClass17_0 CS$<>8__locals1 = new BuffEffect.<>c__DisplayClass17_0();
			CS$<>8__locals1.id = id;
			CS$<>8__locals1.callback = callback;
			CS$<>8__locals1.target = target;
			CS$<>8__locals1.selectedEffects = (from x in CS$<>8__locals1.target.GetComponentsInChildren<BuffEffect>(true)
			where x.name == CS$<>8__locals1.id
			select x).ToArray<BuffEffect>();
			if (BuffEffect.multipleEffect)
			{
				CS$<>8__locals1.selectedEffects = (from x in CS$<>8__locals1.selectedEffects
				where !x.gameObject.activeSelf
				select x).ToArray<BuffEffect>();
			}
			CS$<>8__locals1.singleEffect = null;
			if (CS$<>8__locals1.selectedEffects.Length == 0)
			{
				BuffEffect.asyncLoader(CS$<>8__locals1.id ?? "", delegate(BuffEffect template)
				{
					if (template != null)
					{
						BuffEffect buffEffect = UnityEngine.Object.Instantiate<BuffEffect>(template, Vector3.zero, Quaternion.identity, CS$<>8__locals1.target.transform);
						Transform transform = buffEffect.transform;
						transform.localPosition = Vector3.zero;
						transform.localScale = 54f * Vector3.one;
						buffEffect.name = CS$<>8__locals1.id;
						CS$<>8__locals1.selectedEffects = new BuffEffect[]
						{
							buffEffect
						};
					}
					base.<PlayBuff>g__onLoaded|2();
				});
			}
			else
			{
				CS$<>8__locals1.<PlayBuff>g__onLoaded|2();
			}
			return CS$<>8__locals1.singleEffect;
		}

		// Token: 0x040045B8 RID: 17848
		public static bool multipleEffect;

		// Token: 0x040045B9 RID: 17849
		public Animator animator;

		// Token: 0x040045BA RID: 17850
		public AnimationClip clip;

		// Token: 0x040045BB RID: 17851
		public bool looping;

		// Token: 0x040045BC RID: 17852
		public readonly BuffEffectEvent onStart = new BuffEffectEvent();

		// Token: 0x040045BD RID: 17853
		public readonly BuffEffectEvent onEnd = new BuffEffectEvent();

		// Token: 0x040045BE RID: 17854
		private static readonly int Trigger = Animator.StringToHash("skill");

		// Token: 0x040045BF RID: 17855
		private static RuntimeAnimatorController controller;

		// Token: 0x040045C0 RID: 17856
		public static Action<string, Action<BuffEffect>> asyncLoader;
	}
}
