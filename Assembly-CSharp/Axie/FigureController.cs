using System;
using System.Collections.Generic;
using System.Linq;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020008F2 RID: 2290
	[RequireComponent(typeof(SkeletonGraphic))]
	public class FigureController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x060060CB RID: 24779 RVA: 0x000BBDB8 File Offset: 0x000B9FB8
		public void Initialize()
		{
			if (this.spine == null)
			{
				this.spine = base.GetComponent<SkeletonGraphic>();
				if (this.spine != null && this.spine.Skeleton != null)
				{
					this.spine.Skeleton.SetSkin("default");
				}
			}
			this.ValidateAnimations();
		}

		// Token: 0x060060CC RID: 24780 RVA: 0x000BBE18 File Offset: 0x000BA018
		private void Update()
		{
			if (!this.playingAnimationInfo.isEmpty)
			{
				if (this.playingAnimationInfo.isDone)
				{
					this.playingAnimationInfo.track = null;
					this.playingAnimationInfo.onUpdateNormalized = null;
					this.playingAnimationInfo.isEmpty = true;
					this.PlayIdleAnimation();
					return;
				}
				float num = this.playingAnimationInfo.track.AnimationEnd - this.playingAnimationInfo.track.AnimationStart;
				if (Math.Abs(num) < 1E-45f)
				{
					UnityAction<float> onUpdateNormalized = this.playingAnimationInfo.onUpdateNormalized;
					if (onUpdateNormalized != null)
					{
						onUpdateNormalized(1f);
					}
					this.playingAnimationInfo.isDone = true;
					return;
				}
				float num2 = this.playingAnimationInfo.track.TrackTime / num;
				if (num2 >= 1f && (!this.playingAnimationInfo.track.Loop || !this.spine.AnimationState.GetCurrent(0).Animation.Name.Equals(this.playingAnimationInfo.track.Animation.Name)))
				{
					this.playingAnimationInfo.isDone = true;
				}
				UnityAction<float> onUpdateNormalized2 = this.playingAnimationInfo.onUpdateNormalized;
				if (onUpdateNormalized2 == null)
				{
					return;
				}
				onUpdateNormalized2(num2);
			}
		}

		// Token: 0x060060CD RID: 24781 RVA: 0x000BBF4A File Offset: 0x000BA14A
		public bool IsIdle()
		{
			return this.playingAnimationInfo.isEmpty;
		}

		// Token: 0x060060CE RID: 24782 RVA: 0x000BBF57 File Offset: 0x000BA157
		public MoveAnimationInfo GetMoveAnimationInfo(bool isBack)
		{
			if (!isBack)
			{
				return this.animationWrapper.moveForwardInfo;
			}
			return this.animationWrapper.moveBackwardInfo;
		}

		// Token: 0x060060CF RID: 24783 RVA: 0x000BBF73 File Offset: 0x000BA173
		public void PlayIdleAnimation()
		{
			this.playingAnimationInfo.isEmpty = true;
			this.spine.AnimationState.AddAnimation(0, "action/idle/normal", true, 0f);
		}

		// Token: 0x060060D0 RID: 24784 RVA: 0x000BBF9E File Offset: 0x000BA19E
		public void PlayHealAnimation()
		{
			if (!string.IsNullOrEmpty(this.animationWrapper.heal))
			{
				this.PlayAnimationOnce(this.animationWrapper.heal, 0.1f, new UnityAction(this.PlayIdleAnimation));
			}
		}

		// Token: 0x060060D1 RID: 24785 RVA: 0x000BBFD4 File Offset: 0x000BA1D4
		public void PlayDeathAnimation(UnityAction cb)
		{
			if (!string.IsNullOrEmpty(this.animationWrapper.death))
			{
				this.PlayAnimationOnce(this.animationWrapper.death, 0.1f, cb);
				return;
			}
			if (cb != null)
			{
				cb();
			}
		}

		// Token: 0x060060D2 RID: 24786 RVA: 0x000BC00C File Offset: 0x000BA20C
		public void PlayMoveAnimation(bool isBack, UnityAction<float> onUpdateNormalized = null)
		{
			MoveAnimationInfo moveAnimationInfo = this.GetMoveAnimationInfo(isBack);
			if (moveAnimationInfo != null)
			{
				this.playingAnimationInfo.isEmpty = true;
				this.PlayAnimationOnce(moveAnimationInfo.animName, 0.1f, onUpdateNormalized);
				if (isBack)
				{
					this.spine.AnimationState.AddAnimation(0, "action/idle/normal", true, 0f).MixDuration = 0.1f;
					return;
				}
			}
			else
			{
				this.PlayIdleAnimation();
			}
		}

		// Token: 0x060060D3 RID: 24787 RVA: 0x000BC074 File Offset: 0x000BA274
		public Vector3 GetPartWorldPosition(string id)
		{
			string text;
			this.currentBonesName.TryGetValue(id, out text);
			try
			{
				if (text != null)
				{
					Bone bone = this.spine.Skeleton.FindBone(text);
					if (bone != null)
					{
						return bone.GetWorldPosition(base.transform);
					}
				}
				Bone bone2 = this.spine.Skeleton.FindBone("@body");
				if (bone2 != null)
				{
					return bone2.GetWorldPosition(base.transform);
				}
			}
			catch (Exception)
			{
			}
			return base.transform.position;
		}

		// Token: 0x060060D4 RID: 24788 RVA: 0x000BC104 File Offset: 0x000BA304
		public void ValidateAnimations()
		{
			Spine.Animation animation = null;
			this.animationWrapper.defenses = new List<string>();
			foreach (Spine.Animation animation2 in this.spine.SkeletonData.Animations)
			{
				if (!animation2.Name.CustomEndsWith("/evade") && (animation2.Name.CustomStartsWith("defend/") || animation2.Name.CustomStartsWith("defense/")))
				{
					if (animation2.Name.CustomEndsWith("/hit-die"))
					{
						this.animationWrapper.death = animation2.Name;
					}
					else
					{
						this.animationWrapper.defenses.Add(animation2.Name);
					}
				}
				if (animation2.Name == "action/idle/normal")
				{
					animation = animation2;
				}
				if (animation2.Name == "action/move-forward")
				{
					this.animationWrapper.moveForwardInfo = new MoveAnimationInfo
					{
						animName = animation2.Name,
						duration = animation2.Duration,
						middleTime = animation2.Duration / 6f
					};
					foreach (Timeline timeline in animation2.Timelines)
					{
						EventTimeline eventTimeline = timeline as EventTimeline;
						if (eventTimeline != null)
						{
							Spine.Event @event = eventTimeline.Events.FirstOrDefault((Spine.Event x) => x.Data.Name == "jump");
							if (@event != null)
							{
								this.animationWrapper.moveForwardInfo.middleTime = @event.Time;
								break;
							}
						}
					}
				}
				if (animation2.Name == "action/move-back")
				{
					this.animationWrapper.moveBackwardInfo = new MoveAnimationInfo
					{
						animName = animation2.Name,
						duration = animation2.Duration,
						middleTime = animation2.Duration / 6f
					};
					foreach (Timeline timeline2 in animation2.Timelines)
					{
						EventTimeline eventTimeline2 = timeline2 as EventTimeline;
						if (eventTimeline2 != null)
						{
							Spine.Event event2 = eventTimeline2.Events.FirstOrDefault((Spine.Event x) => x.Data.Name == "jump");
							if (event2 != null)
							{
								this.animationWrapper.moveBackwardInfo.middleTime = event2.Time;
								break;
							}
						}
					}
				}
				if (animation2.Name.Contains("victory"))
				{
					this.animationWrapper.victory = animation2.Name;
				}
				this.animationWrapper.heal = "battle/get-buff";
			}
			if (this.animationWrapper.moveForwardInfo == null)
			{
				Spine.Animation animation3 = animation;
				this.animationWrapper.moveForwardInfo = new MoveAnimationInfo
				{
					animName = animation3.Name,
					duration = animation3.Duration,
					middleTime = animation3.Duration / 6f
				};
				foreach (Timeline timeline3 in animation3.Timelines)
				{
					EventTimeline eventTimeline3 = timeline3 as EventTimeline;
					if (eventTimeline3 != null)
					{
						Spine.Event event3 = eventTimeline3.Events.FirstOrDefault((Spine.Event x) => x.Data.Name == "jump");
						if (event3 != null)
						{
							this.animationWrapper.moveForwardInfo.middleTime = event3.Time;
							break;
						}
					}
				}
			}
			if (this.animationWrapper.moveBackwardInfo == null)
			{
				Spine.Animation animation4 = animation;
				this.animationWrapper.moveBackwardInfo = new MoveAnimationInfo
				{
					animName = animation4.Name,
					duration = animation4.Duration,
					middleTime = animation4.Duration / 6f
				};
				foreach (Timeline timeline4 in animation4.Timelines)
				{
					EventTimeline eventTimeline4 = timeline4 as EventTimeline;
					if (eventTimeline4 != null)
					{
						Spine.Event event4 = eventTimeline4.Events.FirstOrDefault((Spine.Event x) => x.Data.Name == "jump");
						if (event4 != null)
						{
							this.animationWrapper.moveBackwardInfo.middleTime = event4.Time;
							break;
						}
					}
				}
			}
		}

		// Token: 0x060060D5 RID: 24789 RVA: 0x000BC5E4 File Offset: 0x000BA7E4
		public AtlasRegion FindAtlasRegion(string regionName)
		{
			return this.spine.skeletonDataAsset.atlasAssets[0].GetAtlas().FindRegion(regionName);
		}

		// Token: 0x060060D6 RID: 24790 RVA: 0x000BC604 File Offset: 0x000BA804
		private void PlayAnimationOnce(string animName, float mixDuration, UnityAction onCompleted)
		{
			this.PlayAnimationOnce(animName, mixDuration, delegate(float f)
			{
				if (f >= 1f)
				{
					UnityAction onCompleted2 = onCompleted;
					if (onCompleted2 == null)
					{
						return;
					}
					onCompleted2();
				}
			});
		}

		// Token: 0x060060D7 RID: 24791 RVA: 0x000BC634 File Offset: 0x000BA834
		private void PlayAnimationOnce(string animName, float mixDuration, UnityAction<float> onUpdateNormalized)
		{
			Spine.Animation animationKey = this.GetAnimationKey(animName);
			if (animationKey == null)
			{
				this.ForceAnimationDone();
				if (onUpdateNormalized != null)
				{
					TimeScheduler.Create(delegate
					{
						onUpdateNormalized(1.001f);
					}, 0.2f, animName, TimeScheduler.CreateMode.TriggerOld);
				}
				return;
			}
			if (this.playingAnimationInfo.isEmpty)
			{
				this.SetAnimation(animationKey);
			}
			else
			{
				this.SetAnimation(animationKey);
			}
			this.playingAnimationInfo.track.MixDuration = mixDuration;
			this.playingAnimationInfo.isEmpty = false;
			this.playingAnimationInfo.isDone = false;
			this.playingAnimationInfo.onUpdateNormalized = onUpdateNormalized;
		}

		// Token: 0x060060D8 RID: 24792 RVA: 0x000BC6D8 File Offset: 0x000BA8D8
		private void SetAnimation(Spine.Animation spineAnim)
		{
			this.ForceAnimationDone();
			this.playingAnimationInfo.track = this.spine.AnimationState.SetAnimation(0, spineAnim, false);
		}

		// Token: 0x060060D9 RID: 24793 RVA: 0x000BC6FE File Offset: 0x000BA8FE
		private void AddAnimation(Spine.Animation spineAnim)
		{
			this.ForceAnimationDone();
			this.playingAnimationInfo.track = this.spine.AnimationState.AddAnimation(0, spineAnim, false, 0f);
		}

		// Token: 0x060060DA RID: 24794 RVA: 0x000BC72C File Offset: 0x000BA92C
		private void ForceAnimationDone()
		{
			if (!this.playingAnimationInfo.isEmpty && !this.playingAnimationInfo.isDone)
			{
				this.playingAnimationInfo.isDone = true;
				UnityAction<float> onUpdateNormalized = this.playingAnimationInfo.onUpdateNormalized;
				if (onUpdateNormalized != null)
				{
					onUpdateNormalized(1.001f);
				}
				this.playingAnimationInfo.onUpdateNormalized = null;
			}
		}

		// Token: 0x060060DB RID: 24795 RVA: 0x000BC786 File Offset: 0x000BA986
		private void CleanAnimationEvents()
		{
			this.playingAnimationInfo.onUpdateNormalized = null;
			this.playingAnimationInfo.track = null;
		}

		// Token: 0x060060DC RID: 24796 RVA: 0x000BC7A0 File Offset: 0x000BA9A0
		public void PlaySleepAnimation()
		{
			this.playingAnimationInfo.isEmpty = true;
			this.spine.AnimationState.AddAnimation(0, "activity/sleep", true, 0f);
		}

		// Token: 0x060060DD RID: 24797 RVA: 0x000BC7CB File Offset: 0x000BA9CB
		private Spine.Animation GetAnimationKey(string animName)
		{
			return this.spine.AnimationState.Data.SkeletonData.FindAnimation(animName);
		}

		// Token: 0x060060DE RID: 24798 RVA: 0x000BC7E8 File Offset: 0x000BA9E8
		public void PlayAnimation(string animName)
		{
			this.PlayAnimationOnce(animName, 0.1f, null);
		}

		// Token: 0x060060DF RID: 24799 RVA: 0x000BC7F8 File Offset: 0x000BA9F8
		public void SafePlayAnimation(params string[] animNames)
		{
			foreach (string text in animNames)
			{
				if (this.spine.AnimationState.Data.SkeletonData.FindAnimation(text) != null)
				{
					this.PlayAnimationOnce(text, 0.1f, null);
					return;
				}
			}
		}

		// Token: 0x060060E0 RID: 24800 RVA: 0x000BC844 File Offset: 0x000BAA44
		public void OnPointerEnter(PointerEventData eventData)
		{
			UnityAction unityAction = this.onMouseEnter;
			if (unityAction == null)
			{
				return;
			}
			unityAction();
		}

		// Token: 0x060060E1 RID: 24801 RVA: 0x000BC856 File Offset: 0x000BAA56
		public void OnPointerExit(PointerEventData eventData)
		{
			UnityAction unityAction = this.onMouseExit;
			if (unityAction == null)
			{
				return;
			}
			unityAction();
		}

		// Token: 0x060060E2 RID: 24802 RVA: 0x000BC868 File Offset: 0x000BAA68
		public void OnPointerClick(PointerEventData eventData)
		{
			UnityAction unityAction = this.onMouseClick;
			if (unityAction == null)
			{
				return;
			}
			unityAction();
		}

		// Token: 0x040021C0 RID: 8640
		public SkeletonGraphic spine;

		// Token: 0x040021C1 RID: 8641
		private readonly FigureController.AnimationWrapper animationWrapper = new FigureController.AnimationWrapper();

		// Token: 0x040021C2 RID: 8642
		private readonly Dictionary<string, string> currentBonesName = new Dictionary<string, string>
		{
			{
				"eyes",
				"@eyes"
			},
			{
				"back",
				"@back"
			},
			{
				"horn",
				"@horn"
			},
			{
				"shadow",
				"@shadow"
			}
		};

		// Token: 0x040021C3 RID: 8643
		public UnityAction onMouseEnter;

		// Token: 0x040021C4 RID: 8644
		public UnityAction onMouseExit;

		// Token: 0x040021C5 RID: 8645
		public UnityAction onMouseClick;

		// Token: 0x040021C6 RID: 8646
		private readonly FigureController.PlayingAnimationInfo playingAnimationInfo = new FigureController.PlayingAnimationInfo();

		// Token: 0x020008F3 RID: 2291
		private class PlayingAnimationInfo
		{
			// Token: 0x040021C7 RID: 8647
			public bool isDone;

			// Token: 0x040021C8 RID: 8648
			public bool isEmpty = true;

			// Token: 0x040021C9 RID: 8649
			public UnityAction<float> onUpdateNormalized;

			// Token: 0x040021CA RID: 8650
			public TrackEntry track;
		}

		// Token: 0x020008F4 RID: 2292
		public class AnimationWrapper
		{
			// Token: 0x040021CB RID: 8651
			public string death;

			// Token: 0x040021CC RID: 8652
			public List<string> defenses;

			// Token: 0x040021CD RID: 8653
			public string heal;

			// Token: 0x040021CE RID: 8654
			public MoveAnimationInfo moveBackwardInfo;

			// Token: 0x040021CF RID: 8655
			public MoveAnimationInfo moveForwardInfo;

			// Token: 0x040021D0 RID: 8656
			public string victory;
		}
	}
}
