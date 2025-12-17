using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x02001260 RID: 4704
	public class UITransitionElement : MonoBehaviour
	{
		// Token: 0x06008AEC RID: 35564 RVA: 0x001462E0 File Offset: 0x001444E0
		public void PlayAnim(UITransitionSheetRow row)
		{
			switch (row.type)
			{
			case UITransitionElementType.Single:
				this.PlayAnimSingle(row);
				return;
			case UITransitionElementType.GroupAsc:
			case UITransitionElementType.GroupDesc:
				this.PlayAnimGroup(row);
				return;
			case UITransitionElementType.DynamicScrollerAsc:
			case UITransitionElementType.DynamicScrollerDesc:
				this.PlayAnimDynamicScroller(row);
				return;
			case UITransitionElementType.SingleSpine:
				this.PlayAnimSpineSingle(row);
				return;
			default:
				return;
			}
		}

		// Token: 0x06008AED RID: 35565 RVA: 0x00146334 File Offset: 0x00144534
		private void PlayAnimSingle(UITransitionSheetRow row)
		{
			UnityEngine.Animation animation;
			if (!base.TryGetComponent<UnityEngine.Animation>(out animation))
			{
				return;
			}
			if (animation.gameObject.activeSelf || row.includeInactive)
			{
				this.PlayAnim(animation, row);
			}
		}

		// Token: 0x06008AEE RID: 35566 RVA: 0x0014636C File Offset: 0x0014456C
		private void PlayAnimGroup(UITransitionSheetRow row)
		{
			IOrderedEnumerable<UnityEngine.Animation> animations = this.GetChildAnimations(base.transform, row.includeInactive).OrderBy(delegate(UnityEngine.Animation anim)
			{
				int siblingIndex = anim.transform.GetSiblingIndex();
				if (row.type != UITransitionElementType.GroupAsc)
				{
					return -siblingIndex;
				}
				return siblingIndex;
			});
			if (row.delayPerChild == 0f)
			{
				this.PlayAnimGroupImmediately(row, animations);
				return;
			}
			if (base.gameObject.activeInHierarchy)
			{
				base.StartCoroutine(this._PlayAnimGroupWithOffset(row, animations));
			}
		}

		// Token: 0x06008AEF RID: 35567 RVA: 0x001463F0 File Offset: 0x001445F0
		private void PlayAnimDynamicScroller(UITransitionSheetRow row)
		{
			IOrderedEnumerable<UnityEngine.Animation> animations = this.GetChildAnimations(base.transform, row.includeInactive).OrderBy(delegate(UnityEngine.Animation anim)
			{
				int num = anim.transform.parent.GetSiblingIndex() * 100 + anim.transform.GetSiblingIndex();
				if (row.type != UITransitionElementType.DynamicScrollerAsc)
				{
					return -num;
				}
				return num;
			});
			if (row.delayPerChild == 0f)
			{
				this.PlayAnimGroupImmediately(row, animations);
				return;
			}
			if (base.gameObject.activeInHierarchy)
			{
				base.StartCoroutine(this._PlayAnimGroupWithOffset(row, animations));
			}
		}

		// Token: 0x06008AF0 RID: 35568 RVA: 0x00146474 File Offset: 0x00144674
		private void PlayAnimGroupImmediately(UITransitionSheetRow row, IEnumerable<UnityEngine.Animation> animations)
		{
			foreach (UnityEngine.Animation animation in animations)
			{
				this.PlayAnim(animation, row);
			}
		}

		// Token: 0x06008AF1 RID: 35569 RVA: 0x001464C0 File Offset: 0x001446C0
		private IEnumerator _PlayAnimGroupWithOffset(UITransitionSheetRow row, IEnumerable<UnityEngine.Animation> animations)
		{
			WaitForSeconds waitForSeconds = new WaitForSeconds(row.delayPerChild);
			foreach (UnityEngine.Animation animation in animations)
			{
				this.PlayAnim(animation, row);
				if (row.delayPerChild > 0f)
				{
					yield return waitForSeconds;
				}
			}
			IEnumerator<UnityEngine.Animation> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06008AF2 RID: 35570 RVA: 0x001464E0 File Offset: 0x001446E0
		private IEnumerable<UnityEngine.Animation> GetChildAnimations(Transform root, bool includeInactive = false)
		{
			IEnumerable<UnityEngine.Animation> enumerable = from anim in base.GetComponentsInChildren<UnityEngine.Animation>(includeInactive)
			where anim.transform != root
			select anim;
			IEnumerable<UITransitionElement> enumerable2 = from element in base.GetComponentsInChildren<UITransitionElement>()
			where element != this
			select element;
			if (enumerable2.Count<UITransitionElement>() == 0)
			{
				return enumerable;
			}
			List<UnityEngine.Animation> list = new List<UnityEngine.Animation>();
			foreach (UITransitionElement uitransitionElement in enumerable2)
			{
				list.AddRange(uitransitionElement.GetComponentsInChildren<UnityEngine.Animation>());
			}
			return enumerable.Except(list);
		}

		// Token: 0x06008AF3 RID: 35571 RVA: 0x00146590 File Offset: 0x00144790
		private void PlayAnimSpineSingle(UITransitionSheetRow row)
		{
			SkeletonGraphic skeletonGraphic;
			if (!base.TryGetComponent<SkeletonGraphic>(out skeletonGraphic))
			{
				return;
			}
			if (skeletonGraphic.gameObject.activeSelf)
			{
				if (skeletonGraphic.SkeletonDataAsset == null)
				{
					Log.Error("SkeletonDataAsset null!", null);
				}
				if (skeletonGraphic.SkeletonDataAsset.GetSkeletonData(false).Animations.All((Spine.Animation anim) => anim.Name != row.animName))
				{
					Log.Error("Not found Spine anim: " + row.animName + " in path: " + row.path, null);
					return;
				}
				Spine.AnimationState animationState = skeletonGraphic.AnimationState;
				if (animationState != null)
				{
					animationState.SetEmptyAnimation(0, 0f);
				}
				Spine.AnimationState animationState2 = skeletonGraphic.AnimationState;
				TrackEntry trackEntry = (animationState2 != null) ? animationState2.SetAnimation(0, row.animName, false) : null;
				if (trackEntry != null)
				{
					trackEntry.TimeScale = row.timeScale;
				}
			}
		}

		// Token: 0x06008AF4 RID: 35572 RVA: 0x0014667A File Offset: 0x0014487A
		private void PlayAnim(UnityEngine.Animation animation, UITransitionSheetRow row)
		{
			animation.Play(row.animName);
			animation[row.animName].speed = row.timeScale;
		}
	}
}
