using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x0200137F RID: 4991
	public class SkillEffect : MonoBehaviour
	{
		// Token: 0x0600902D RID: 36909 RVA: 0x001596C0 File Offset: 0x001578C0
		public void CopyData()
		{
			SkillEffectData component = base.GetComponent<SkillEffectData>();
			this.animator = component.animator;
			this.clip = component.clip;
			this.loopCount = component.loopCount;
			this.projectile = component.projectile;
			this.rotateProjectile = component.rotateProjectile;
		}

		// Token: 0x0600902E RID: 36910 RVA: 0x00159710 File Offset: 0x00157910
		public static Vector3 GetTargetPosition(AttackType attackType, List<Transform> transforms)
		{
			if (transforms.Count == 0)
			{
				return Vector3.zero;
			}
			if (attackType == AttackType.Melee)
			{
				List<Vector3> list = (from x in transforms
				select x.position).ToList<Vector3>();
				Vector3 vector = SkillEffect.<GetTargetPosition>g__getMinX|23_2(list);
				if (!SkillEffect.<GetTargetPosition>g__areSameYList|23_1(list))
				{
					foreach (Vector3 vector2 in list)
					{
						if (!SkillEffect.<GetTargetPosition>g__areSameY|23_0(vector, vector2))
						{
							vector.y = (vector.y + vector2.y) / 2f;
						}
					}
				}
				return vector;
			}
			List<Vector3> list2 = (from x in transforms
			select x.position).ToList<Vector3>();
			float x2 = (from p in list2
			select p.x).Sum() / (float)transforms.Count;
			float y = (from p in list2
			select p.y).Sum() / (float)transforms.Count;
			return new Vector3(x2, y, list2[0].z);
		}

		// Token: 0x0600902F RID: 36911 RVA: 0x00159874 File Offset: 0x00157A74
		private Vector3 targetPosition()
		{
			return SkillEffect.GetTargetPosition(this.clip.events.Any((AnimationEvent x) => x.functionName == "OnThrow") ? AttackType.Ranged : AttackType.Melee, (from x in this.defenders
			select x.transform).ToList<Transform>());
		}

		// Token: 0x06009030 RID: 36912 RVA: 0x001598EC File Offset: 0x00157AEC
		private void OnValidate()
		{
			if (this.animator == null)
			{
				this.animator = base.GetComponent<Animator>();
			}
			if (this.attacker == null)
			{
				this.attacker = base.GetComponentInParent<FighterEffect>();
			}
			if (this.attacker != null)
			{
				this.defenders = this.attacker.defenders;
			}
		}

		// Token: 0x06009031 RID: 36913 RVA: 0x0015994C File Offset: 0x00157B4C
		public void GenerateRuntimeAnimator()
		{
			if (this.animator.runtimeAnimatorController == null || this.animator.runtimeAnimatorController.name != base.name)
			{
				if (SkillEffect.controller == null)
				{
					SkillEffect.controller = Resources.Load<RuntimeAnimatorController>("Effects/AnimatorController");
				}
				AnimatorOverrideController animatorOverrideController = new AnimatorOverrideController(SkillEffect.controller);
				animatorOverrideController.name = base.name;
				animatorOverrideController["skill"] = this.clip;
				AnimatorOverrideController runtimeAnimatorController = animatorOverrideController;
				this.animator.runtimeAnimatorController = runtimeAnimatorController;
			}
		}

		// Token: 0x06009032 RID: 36914 RVA: 0x001599DC File Offset: 0x00157BDC
		[Button]
		public void Play(string attackAnim, string hitAnim)
		{
			this.overrideAttack = attackAnim;
			this.overrideHit = hitAnim;
			base.gameObject.SetActive(true);
			if (this.loopCount < 0)
			{
				this.loopCount = 1;
			}
			this.recentLoopCount = this.loopCount;
			this.GenerateRuntimeAnimator();
			this.startLoop = -1f;
			float num = -1f;
			foreach (AnimationEvent animationEvent in this.clip.events)
			{
				if (animationEvent.functionName == "OnStartLoop")
				{
					this.startLoop = animationEvent.time;
				}
				else if (animationEvent.functionName == "OnStart")
				{
					num = animationEvent.time;
				}
			}
			this.startLoop = ((this.startLoop < 0f) ? num : this.startLoop);
			this.startLoop = ((this.startLoop < 0f) ? 0f : this.startLoop);
			this.startLoop /= this.clip.length;
			this.animator.SetTrigger(SkillEffect.Trigger);
		}

		// Token: 0x06009033 RID: 36915 RVA: 0x00159AF4 File Offset: 0x00157CF4
		private void LateUpdate()
		{
			bool leftSide = base.transform.lossyScale.x < 0f;
			base.transform.ForeachChildrenRecursive(delegate(Transform child)
			{
				string name = child.name;
				if (!(name == "@attacker"))
				{
					if (name == "@defender")
					{
						if (this.defenders != null)
						{
							child.position = this.targetPosition();
						}
					}
				}
				else if (this.attacker != null)
				{
					child.position = this.attacker.transform.position;
				}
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

		// Token: 0x06009034 RID: 36916 RVA: 0x00159B42 File Offset: 0x00157D42
		public void OnStartLoop()
		{
			SkillEffectEvent skillEffectEvent = this.onStartLoop;
			if (skillEffectEvent == null)
			{
				return;
			}
			skillEffectEvent.Invoke(this);
		}

		// Token: 0x06009035 RID: 36917 RVA: 0x00159B55 File Offset: 0x00157D55
		public void OnAttack(string animAttack)
		{
			string.IsNullOrEmpty(this.overrideAttack);
			AttackEvent attackEvent = this.onAttack;
			if (attackEvent == null)
			{
				return;
			}
			attackEvent.Invoke(this, this.overrideAttack ?? animAttack);
		}

		// Token: 0x06009036 RID: 36918 RVA: 0x00159B80 File Offset: 0x00157D80
		public void OnThrow(float duration)
		{
			ThrowEvent throwEvent = this.onThrow;
			if (throwEvent != null)
			{
				throwEvent.Invoke(this, duration);
			}
			foreach (object obj in base.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.name == "@projectile")
				{
					transform.transform.localPosition = Vector3.zero;
					Vector3 endValue = this.targetPosition();
					transform.DOMove(endValue, duration, false).SetEase(Ease.Linear);
					this.projectile = transform;
					if (transform.gameObject.GetComponent<SpriteRenderer>() == null)
					{
						Sprite sprite = Resources.Load<Sprite>("arrow");
						if (sprite != null)
						{
							transform.gameObject.AddComponent<SpriteRenderer>().sprite = sprite;
						}
					}
					this.RotateProjectile();
				}
			}
		}

		// Token: 0x06009037 RID: 36919 RVA: 0x00159C6C File Offset: 0x00157E6C
		private void RotateProjectile()
		{
			if (this.projectile == null)
			{
				return;
			}
			Transform transform = this.projectile.transform;
			if (!this.rotateProjectile)
			{
				transform.rotation = Quaternion.identity;
				transform.localScale = Vector3.one;
				return;
			}
			Vector3 vector = this.targetPosition() - base.transform.position;
			float angle = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
			transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
			if (base.transform.parent.localScale.x > 0f)
			{
				transform.localScale = new Vector3(-1f, -1f, 1f);
				return;
			}
			transform.localScale = Vector3.one;
		}

		// Token: 0x06009038 RID: 36920 RVA: 0x00159D38 File Offset: 0x00157F38
		public void OnHit(string animDefense)
		{
			HitEvent hitEvent = this.onHit;
			if (hitEvent != null)
			{
				hitEvent.Invoke(this, this.overrideHit ?? animDefense);
			}
			if (this.projectile != null)
			{
				SpriteRenderer component = this.projectile.gameObject.GetComponent<SpriteRenderer>();
				if (component != null)
				{
					UnityEngine.Object.Destroy(component);
				}
			}
		}

		// Token: 0x06009039 RID: 36921 RVA: 0x00159D90 File Offset: 0x00157F90
		public void OnEndLoop()
		{
			SkillEffectEvent skillEffectEvent = this.onEndLoop;
			if (skillEffectEvent != null)
			{
				skillEffectEvent.Invoke(this);
			}
			this.recentLoopCount = this.loopCount;
			if (this.loopCount > 1)
			{
				this.loopCount--;
				this.animator.Play("skill", 0, this.startLoop);
			}
		}

		// Token: 0x0600903A RID: 36922 RVA: 0x00159DE9 File Offset: 0x00157FE9
		public void OnBack()
		{
			if (this.recentLoopCount > 1)
			{
				return;
			}
			SkillEffectEvent skillEffectEvent = this.onBack;
			if (skillEffectEvent != null)
			{
				skillEffectEvent.Invoke(this);
			}
			base.StartCoroutine(this.<OnBack>g__waitToEnd|36_0());
		}

		// Token: 0x0600903B RID: 36923 RVA: 0x00159E14 File Offset: 0x00158014
		public void OnStateEnter(StateEvent stateEvent)
		{
			SkillEffectEvent skillEffectEvent = this.onStart;
			if (skillEffectEvent == null)
			{
				return;
			}
			skillEffectEvent.Invoke(this);
		}

		// Token: 0x0600903C RID: 36924 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnStateExit(StateEvent stateEvent)
		{
		}

		// Token: 0x0600903F RID: 36927 RVA: 0x00159EBD File Offset: 0x001580BD
		[CompilerGenerated]
		internal static bool <GetTargetPosition>g__areSameY|23_0(Vector3 p1, Vector3 p2)
		{
			return Math.Abs(p1.y - p2.y) < 0.05f;
		}

		// Token: 0x06009040 RID: 36928 RVA: 0x00159ED8 File Offset: 0x001580D8
		[CompilerGenerated]
		internal static bool <GetTargetPosition>g__areSameYList|23_1(IReadOnlyList<Vector3> ps)
		{
			for (int i = 0; i < ps.Count - 1; i++)
			{
				if (!SkillEffect.<GetTargetPosition>g__areSameY|23_0(ps[i], ps[i + 1]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06009041 RID: 36929 RVA: 0x00159F14 File Offset: 0x00158114
		[CompilerGenerated]
		internal static Vector3 <GetTargetPosition>g__getMinX|23_2(IReadOnlyList<Vector3> ps)
		{
			float x = ps[0].x;
			Vector3 result = ps[0];
			foreach (Vector3 vector in ps)
			{
				if (vector.x < x)
				{
					x = vector.x;
					result = vector;
				}
			}
			return result;
		}

		// Token: 0x06009042 RID: 36930 RVA: 0x00159F80 File Offset: 0x00158180
		[CompilerGenerated]
		private IEnumerator <OnBack>g__waitToEnd|36_0()
		{
			yield return new WaitForSeconds(1f);
			if (SkillEffect.multipleEffect)
			{
				base.gameObject.SetActive(false);
			}
			SkillEffectEvent skillEffectEvent = this.onEnd;
			if (skillEffectEvent != null)
			{
				skillEffectEvent.Invoke(this);
			}
			yield break;
		}

		// Token: 0x04004626 RID: 17958
		public static Action<string, Action<SkillEffect>> asyncLoader;

		// Token: 0x04004627 RID: 17959
		public static bool multipleEffect;

		// Token: 0x04004628 RID: 17960
		[HideInInspector]
		public AttackEvent onAttack = new AttackEvent();

		// Token: 0x04004629 RID: 17961
		[HideInInspector]
		public SkillEffectEvent onBack = new SkillEffectEvent();

		// Token: 0x0400462A RID: 17962
		[HideInInspector]
		public ThrowEvent onThrow = new ThrowEvent();

		// Token: 0x0400462B RID: 17963
		[HideInInspector]
		public HitEvent onHit = new HitEvent();

		// Token: 0x0400462C RID: 17964
		[HideInInspector]
		public SkillEffectEvent onStartLoop = new SkillEffectEvent();

		// Token: 0x0400462D RID: 17965
		[HideInInspector]
		public SkillEffectEvent onEndLoop = new SkillEffectEvent();

		// Token: 0x0400462E RID: 17966
		[HideInInspector]
		public SkillEffectEvent onStart = new SkillEffectEvent();

		// Token: 0x0400462F RID: 17967
		[HideInInspector]
		public SkillEffectEvent onEnd = new SkillEffectEvent();

		// Token: 0x04004630 RID: 17968
		public Animator animator;

		// Token: 0x04004631 RID: 17969
		public AnimationClip clip;

		// Token: 0x04004632 RID: 17970
		public FighterEffect attacker;

		// Token: 0x04004633 RID: 17971
		public List<FighterEffect> defenders = new List<FighterEffect>();

		// Token: 0x04004634 RID: 17972
		public int loopCount = 1;

		// Token: 0x04004635 RID: 17973
		public Transform projectile;

		// Token: 0x04004636 RID: 17974
		public bool rotateProjectile = true;

		// Token: 0x04004637 RID: 17975
		private string overrideAttack;

		// Token: 0x04004638 RID: 17976
		private string overrideHit;

		// Token: 0x04004639 RID: 17977
		private float startLoop;

		// Token: 0x0400463A RID: 17978
		private static readonly int Trigger = Animator.StringToHash("skill");

		// Token: 0x0400463B RID: 17979
		private static RuntimeAnimatorController controller;

		// Token: 0x0400463C RID: 17980
		private int recentLoopCount;
	}
}
