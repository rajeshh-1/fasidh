using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Axie.Tutorial
{
	// Token: 0x02001293 RID: 4755
	public class TutorialView : MonoBehaviour
	{
		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x06008BC2 RID: 35778 RVA: 0x00149340 File Offset: 0x00147540
		// (set) Token: 0x06008BC3 RID: 35779 RVA: 0x0014934D File Offset: 0x0014754D
		private bool raycasterenabled
		{
			get
			{
				return this.raycaster.enabled;
			}
			set
			{
				this.raycaster.enabled = value;
			}
		}

		// Token: 0x170017F3 RID: 6131
		// (get) Token: 0x06008BC4 RID: 35780 RVA: 0x0014935B File Offset: 0x0014755B
		public bool isShown
		{
			get
			{
				return this.raycasterenabled && this.currentStep != null;
			}
		}

		// Token: 0x06008BC5 RID: 35781 RVA: 0x00149370 File Offset: 0x00147570
		private void Initialize()
		{
			if (this.canvas != null && this.canvas.worldCamera == null)
			{
				int goLayer = base.gameObject.layer;
				this.canvas.worldCamera = Camera.allCameras.FirstOrDefault((Camera camera) => (camera.cullingMask & 1 << goLayer) != 0);
			}
		}

		// Token: 0x06008BC6 RID: 35782 RVA: 0x001493D8 File Offset: 0x001475D8
		private void Start()
		{
			base.StartCoroutine(this.UnscaleUpdate());
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this.Initialize();
			if (this.canvasGroup)
			{
				this.canvasGroup.alpha = 0f;
			}
			this.raycasterenabled = false;
			this.arrowRect.SafeActive(false);
			this.rawImage.SafeActive(false);
			SignalHub.Bind<ToggleTutorialPointerSignal>(new Action<ToggleTutorialPointerSignal>(this.HidePointer));
		}

		// Token: 0x06008BC7 RID: 35783 RVA: 0x00149450 File Offset: 0x00147650
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			SignalHub.UnBind<ToggleTutorialPointerSignal>(new Action<ToggleTutorialPointerSignal>(this.HidePointer));
		}

		// Token: 0x06008BC8 RID: 35784 RVA: 0x0014946C File Offset: 0x0014766C
		public void ShowStep(TutorialStep step, GameObject root, Action onSkipFunc)
		{
			this.timeScale = Time.timeScale;
			this.onSkip = onSkipFunc;
			this.Clear();
			this.startShowTime = this.realtimeSinceStartup;
			if (this.startCoroutine != null)
			{
				base.StopCoroutine(this.startCoroutine);
			}
			this.Delay_OnShow();
			this.startCoroutine = base.StartCoroutine(this.ShowStepAsync(step, root));
		}

		// Token: 0x06008BC9 RID: 35785 RVA: 0x001494CB File Offset: 0x001476CB
		private IEnumerator ShowStepAsync(TutorialStep step, GameObject root)
		{
			this.currentStep = step;
			this.currentRoot = root;
			this.Initialize();
			this.raycasterenabled = true;
			if (step.timeout > 1E-45f)
			{
				this.timeToFinish = this.realtimeSinceStartup + step.timeout + step.delay;
			}
			else
			{
				this.timeToFinish = float.MaxValue;
			}
			this.fader.SafeActive(!step.transparent);
			this.fader.SafeColor(new Color(0f, 0f, 0f, step.alpha));
			this.blocker.SafeActive(step.anywhere);
			if (step.delay < 1E-45f)
			{
				this.canvasGroup.alpha = 1f;
				yield return null;
			}
			else
			{
				yield return new WaitForSeconds(step.delay);
			}
			this.PostCardBattleEvent(CardBattleEventID.UnblockTouch, "tutorial");
			if (!string.IsNullOrEmpty(step.storyId))
			{
				base.StartCoroutine(StoryManager.JobShowStory(step.storyId, delegate(string id, bool skipped)
				{
					if (skipped)
					{
						this.Finish();
					}
				}));
				yield break;
			}
			this.InjectUI(step, root);
			this.canvasGroup.alpha = 1f;
			yield break;
		}

		// Token: 0x06008BCA RID: 35786 RVA: 0x001494E8 File Offset: 0x001476E8
		private void InjectUI(TutorialStep step, GameObject root)
		{
			TutorialView.<>c__DisplayClass41_0 CS$<>8__locals1 = new TutorialView.<>c__DisplayClass41_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.step = step;
			if (BattleTutorialManager.isPlaying)
			{
				int num = Mathf.Max(this.floatingText.parent.GetSiblingIndex(), this.ribbonText.transform.parent.GetSiblingIndex());
				if (this.container.GetSiblingIndex() < num)
				{
					this.container.SetSiblingIndex(num);
				}
			}
			else
			{
				int num2 = Mathf.Min(this.floatingText.parent.GetSiblingIndex(), this.ribbonText.transform.parent.GetSiblingIndex());
				if (this.container.GetSiblingIndex() > num2)
				{
					this.container.SetSiblingIndex(num2);
				}
			}
			if (CS$<>8__locals1.step.preScripts.Count > 0)
			{
				foreach (Script script in CS$<>8__locals1.step.preScripts)
				{
					foreach (Transform transform in TutorialView.FindChildAtPath(root.transform, true, script.target, null))
					{
						TutorialView.RunScript(transform.gameObject, script.function, script.delay);
					}
				}
			}
			Transform parent = this.bubbleView.transform.parent;
			BubbleView[] componentsInChildren = parent.GetComponentsInChildren<BubbleView>(true);
			componentsInChildren.ForEach(delegate(BubbleView x)
			{
				x.Hide();
			});
			for (int i = 0; i < CS$<>8__locals1.step.bubbles.Count; i++)
			{
				Bubble bubble = CS$<>8__locals1.step.bubbles[i];
				List<Transform> list = TutorialView.FindChildAtPath(root.transform, true, bubble.target, null);
				for (int j = 0; j < list.Count; j++)
				{
					RectTransform component = list[j].GetComponent<RectTransform>();
					BubbleView bubbleView = (componentsInChildren.Length > i + j) ? componentsInChildren[i + j] : UnityEngine.Object.Instantiate<BubbleView>(this.bubbleView, Vector3.zero, Quaternion.identity, parent);
					bubbleView.Show(bubble.pivot, bubble.textI2, bubble.alignment, bubble.hideAfter);
					RectTransform component2 = bubbleView.GetComponent<RectTransform>();
					component2.sizeDelta = bubble.getSize();
					TutorialView.PositionRectTransforms(component, bubble.anchor, bubble.getOffset(), component2, bubble.pivot, false);
				}
			}
			foreach (string path in CS$<>8__locals1.step.enables)
			{
				foreach (Transform transform2 in TutorialView.FindChildAtPath(root.transform, true, path, null))
				{
					if (!transform2.gameObject.activeSelf)
					{
						transform2.SafeActive(true);
						this.recentEnableObjects.Add(transform2);
					}
				}
			}
			foreach (string path2 in CS$<>8__locals1.step.enablePermanents)
			{
				foreach (Transform transform3 in TutorialView.FindChildAtPath(root.transform, true, path2, null))
				{
					if (!transform3.gameObject.activeSelf)
					{
						transform3.SafeActive(true);
					}
				}
			}
			this.targetOfPointer = null;
			this.pointerRect.SafeActive(CS$<>8__locals1.step.pointer != null);
			if (CS$<>8__locals1.step.pointer != null)
			{
				Transform transform4 = TutorialView.FindChildAtPath(root.transform, false, CS$<>8__locals1.step.pointer.target, null).FirstOrDefault<Transform>();
				this.pointerRect.SafeActive(transform4 != null);
				if (transform4 != null)
				{
					this.targetOfPointer = transform4.GetComponent<RectTransform>();
					TutorialView.PositionRectTransforms(this.targetOfPointer, CS$<>8__locals1.step.pointer.anchor, CS$<>8__locals1.step.pointer.getOffset(), this.pointerRect, CS$<>8__locals1.step.pointer.pivot, false);
					Vector2 anchor = GameDefines.AnchorVectors[CS$<>8__locals1.step.pointer.pivot];
					TutorialView.SetScaleByAnchor(this.pointerRect, anchor);
					PointerAnimator.Anim anim = (CS$<>8__locals1.step.pointer.dragRatio > 0f && Application.isMobilePlatform) ? PointerAnimator.Anim.Drag : PointerAnimator.Anim.Click;
					if (CS$<>8__locals1.step.pointer.anim != PointerAnimator.Anim.Auto)
					{
						anim = CS$<>8__locals1.step.pointer.anim;
					}
					float height = this.canvasGroup.transform.GetComponent<RectTransform>().rect.height;
					Vector2 vector = Vector2.zero;
					if (CS$<>8__locals1.step.pointer.dragTarget != null)
					{
						this.pointerAnimatorScript.Enable(true);
						this.pointerAnimator.enabled = false;
						Transform transform5 = TutorialView.FindChildAtPath(root.transform, false, CS$<>8__locals1.step.pointer.dragTarget.target, null).FirstOrDefault<Transform>();
						if (transform5 != null)
						{
							vector = TutorialView.PositionRectTransforms(transform5.GetComponent<RectTransform>(), CS$<>8__locals1.step.pointer.dragTarget.anchor, CS$<>8__locals1.step.pointer.dragTarget.getOffset(), this.pointerAnimatorScript.GetComponent<RectTransform>(), CS$<>8__locals1.step.pointer.dragTarget.pivot, true);
						}
						this.pointerAnimatorScript.TriggerMove(vector);
					}
					else
					{
						this.pointerAnimatorScript.Enable(false);
						this.pointerAnimator.enabled = true;
						this.pointerAnimator.Setup(new PointerAnimator.PointerInfo
						{
							anim = anim,
							target = vector,
							dragDistance = Mathf.Clamp(CS$<>8__locals1.step.pointer.dragRatio, 0f, 1f) * height,
							dragInterval = CS$<>8__locals1.step.pointer.dragInterval
						});
					}
				}
			}
			RectTransform component3 = this.buttonSkip.GetComponent<RectTransform>();
			this.buttonSkip.SafeActive(CS$<>8__locals1.step.skip != null);
			if (CS$<>8__locals1.step.skip != null)
			{
				Transform transform6 = TutorialView.FindChildAtPath(root.transform, false, CS$<>8__locals1.step.skip.target, null).FirstOrDefault<Transform>();
				this.buttonSkip.SafeActive(transform6 != null);
				if (transform6 != null)
				{
					TutorialView.PositionRectTransforms(transform6.GetComponent<RectTransform>(), CS$<>8__locals1.step.skip.anchor, CS$<>8__locals1.step.skip.getOffset(), component3, CS$<>8__locals1.step.skip.pivot, false);
				}
			}
			foreach (string path3 in CS$<>8__locals1.step.disables)
			{
				foreach (Transform transform7 in TutorialView.FindChildAtPath(root.transform, true, path3, null))
				{
					if (transform7.gameObject.activeSelf)
					{
						transform7.SafeActive(false);
						this.recentDisableObjects.Add(transform7);
					}
				}
			}
			if (CS$<>8__locals1.step.ribbon != null && CS$<>8__locals1.step.ribbon.textI2.IsOk())
			{
				RectTransform ribbonRect = this.ribbonText.transform.parent.GetComponent<RectTransform>();
				ribbonRect.SafeActive(true);
				ribbonRect.anchorMin = new Vector2(0f, CS$<>8__locals1.step.ribbon.y);
				ribbonRect.anchorMax = new Vector2(1f, CS$<>8__locals1.step.ribbon.y);
				ribbonRect.anchoredPosition = Vector2.zero;
				this.ribbonText.SafeText(CS$<>8__locals1.step.ribbon.textI2);
				if (CS$<>8__locals1.step.ribbon.hideAfter > 0.001f)
				{
					Runner.RunAfterSeconds(CS$<>8__locals1.step.ribbon.hideAfter, delegate
					{
						ribbonRect.SafeActive(false);
					}, this.ribbonText);
				}
				ribbonRect.GetComponent<Image>().SafeAlpha(CS$<>8__locals1.step.ribbon.hasBg ? 0.75f : 0f);
				if (CS$<>8__locals1.step.ribbon.avatarUrl.IsOk())
				{
					UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(CS$<>8__locals1.step.ribbon.avatarUrl, delegate(string s, Sprite sprite)
					{
						CS$<>8__locals1.<>4__this.ribbonAvatar.SafeActive(sprite != null);
						if (sprite != null)
						{
							CS$<>8__locals1.<>4__this.ribbonAvatar.SafeSprite(sprite);
						}
					}, null);
				}
				else
				{
					this.ribbonAvatar.SafeActive(false);
				}
			}
			else
			{
				this.ribbonText.transform.parent.SafeActive(false);
				this.ribbonAvatar.SafeActive(false);
			}
			if (CS$<>8__locals1.step.images != null && CS$<>8__locals1.step.images.Count > 0)
			{
				for (int k = 0; k < CS$<>8__locals1.step.images.Count; k++)
				{
					DynamicImage image = CS$<>8__locals1.step.images[k];
					Image img = UnityEngine.Object.Instantiate<Image>(this.rawImage, this.container);
					RectTransform component4 = img.GetComponent<RectTransform>();
					Vector2 vector2 = new Vector2(image.x, image.y);
					component4.anchorMin = vector2;
					component4.anchorMax = vector2;
					component4.anchoredPosition = Vector2.zero;
					img.name = string.Format("{0}({1})", this.rawImage.name, k);
					UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(image.url, delegate(string s, Sprite sprite)
					{
						img.SafeActive(sprite != null);
						if (sprite != null)
						{
							img.SafeSprite(sprite);
							float scale = image.scale;
							img.rectTransform.sizeDelta = new Vector2(sprite.rect.width * scale, sprite.rect.height * scale);
						}
						CS$<>8__locals1.<>4__this.recentImages.Add(img);
					}, null);
				}
			}
			else
			{
				foreach (Image mono in this.recentImages)
				{
					mono.SafeActive(false);
				}
			}
			Transform parent2 = this.floatingText.transform.parent;
			List<RectTransform> list2 = new List<RectTransform>();
			for (int l = 0; l < parent2.childCount; l++)
			{
				list2.Add(parent2.GetChild(l).GetComponent<RectTransform>());
			}
			list2.ForEach(delegate(RectTransform x)
			{
				x.SafeActive(false);
			});
			for (int m = 0; m < CS$<>8__locals1.step.texts.Count; m++)
			{
				FloatingText floatingText = CS$<>8__locals1.step.texts[m];
				RectTransform textRect = (list2.Count > m) ? list2[m] : UnityEngine.Object.Instantiate<RectTransform>(this.floatingText, Vector3.zero, Quaternion.identity, this.floatingText.transform.parent);
				this.floatingText.GetComponent<Image>().SafeEnable(floatingText.hasBg);
				textRect.SafeActive(true);
				TextMeshProUGUI textMeshProUGUI = textRect.GetComponentsInChildren<TextMeshProUGUI>().FirstOrDefault<TextMeshProUGUI>();
				textMeshProUGUI.alignment = floatingText.alignment;
				textMeshProUGUI.SetText(floatingText.textI2, true);
				if (floatingText.hideAfter > 0.001f)
				{
					Runner.RunAfterSeconds(floatingText.hideAfter, delegate
					{
						textRect.SafeActive(false);
					}, textMeshProUGUI);
				}
				float width = this.canvasGroup.transform.GetComponent<RectTransform>().rect.width;
				LayoutElement component5 = textMeshProUGUI.GetComponent<LayoutElement>();
				if (textMeshProUGUI.preferredWidth > width)
				{
					component5.preferredWidth = width;
				}
				else
				{
					component5.preferredWidth = -1f;
				}
				if (floatingText.target.IsNullOrEmpty())
				{
					textRect.anchorMin = new Vector2(0.5f, floatingText.y);
					textRect.anchorMax = new Vector2(0.5f, floatingText.y);
					textRect.anchoredPosition = Vector2.zero;
				}
				else
				{
					Transform transform8 = TutorialView.FindChildAtPath(root.transform, true, floatingText.target, null).FirstOrDefault<Transform>();
					if (!(transform8 == null))
					{
						RectTransform component6 = transform8.GetComponent<RectTransform>();
						textRect.sizeDelta = floatingText.getSize();
						TutorialView.PositionRectTransforms(component6, floatingText.anchor, floatingText.getOffset(), textRect, floatingText.pivot, false);
					}
				}
			}
			if (CS$<>8__locals1.step.arrows != null && CS$<>8__locals1.step.arrows.Count > 0)
			{
				this.recentArrows.Clear();
				this.targetOfArrows.Clear();
				foreach (Arrow arrow in CS$<>8__locals1.step.arrows)
				{
					Transform transform9 = arrow.tutorialRoot ? TutorialView.FindChildAtPath(base.transform, true, arrow.target, null).FirstOrDefault<Transform>() : TutorialView.FindChildAtPath(root.transform, false, arrow.target, null).FirstOrDefault<Transform>();
					if (!(transform9 == null))
					{
						RectTransform rectTransform = UnityEngine.Object.Instantiate<RectTransform>(this.arrowRect, this.container);
						this.recentArrows.Add(rectTransform);
						rectTransform.SafeActive(true);
						RectTransform component7 = transform9.GetComponent<RectTransform>();
						this.targetOfArrows.Add(component7);
						TutorialView.PositionRectTransforms(component7, arrow.anchor, arrow.getOffset(), rectTransform, arrow.pivot, false);
						if (rectTransform.childCount > 0)
						{
							Vector3 offset = arrow.getOffset();
							float z = arrow.rotation ?? (Mathf.Atan2(offset.y, offset.x) * 57.29578f + 180f);
							rectTransform.GetChild(0).rotation = Quaternion.Euler(0f, 0f, z);
						}
					}
				}
			}
			foreach (string path4 in CS$<>8__locals1.step.highlights)
			{
				foreach (Transform transform10 in TutorialView.FindChildAtPath(root.transform, false, path4, null))
				{
					RectTransform component8 = transform10.GetComponent<RectTransform>();
					int siblingIndex = component8.GetSiblingIndex();
					Vector3 position = component8.position;
					Vector2 sizeDelta = component8.sizeDelta;
					Transform parent3 = component8.parent;
					component8.SetParent(this.container);
					RectTransform rectTransform2 = UnityEngine.Object.Instantiate<RectTransform>(component8, parent3, true);
					rectTransform2.name = component8.name;
					rectTransform2.SetSiblingIndex(siblingIndex);
					rectTransform2.position = position;
					rectTransform2.sizeDelta = sizeDelta;
					if (CS$<>8__locals1.step.isAddButton && component8.GetComponentsInChildren<Button>().Length == 0)
					{
						for (int n = 0; n < component8.childCount; n++)
						{
							component8.GetChild(n).gameObject.AddComponent<Button>();
						}
					}
					TutorialView.AddListeners(component8, new UnityAction(CS$<>8__locals1.<InjectUI>g__callback|6), new UnityAction<bool>(CS$<>8__locals1.<InjectUI>g__callbackBool|7));
					this.recentCloneObjects.Add(new ValueTuple<RectTransform, RectTransform, UnityAction, UnityAction<bool>>(component8, rectTransform2, new UnityAction(CS$<>8__locals1.<InjectUI>g__callback|6), new UnityAction<bool>(CS$<>8__locals1.<InjectUI>g__callbackBool|7)));
					CanvasGroup canvasGroup = rectTransform2.GetComponent<CanvasGroup>();
					if (canvasGroup == null)
					{
						canvasGroup = rectTransform2.gameObject.AddComponent<CanvasGroup>();
					}
					canvasGroup.alpha = 0f;
					canvasGroup.interactable = false;
					canvasGroup.blocksRaycasts = false;
					rectTransform2.GetComponentsInChildren<Collider2D>().ForEach(delegate(Collider2D x)
					{
						UnityEngine.Object.Destroy(x);
					});
				}
			}
			foreach (string path5 in CS$<>8__locals1.step.locks)
			{
				foreach (Transform root2 in TutorialView.FindChildAtPath(root.transform, true, path5, null))
				{
					this.Lock(root2);
				}
			}
			if (CS$<>8__locals1.step.pause)
			{
				Time.timeScale = 0f;
			}
		}

		// Token: 0x06008BCB RID: 35787 RVA: 0x0014A744 File Offset: 0x00148944
		private static void SetScaleByAnchor(Transform transform, Vector2 anchor)
		{
			transform.localScale = new Vector3
			{
				x = (float)((anchor.x < 0f) ? 1 : -1),
				y = (float)((anchor.y < 0f) ? -1 : 1)
			};
		}

		// Token: 0x06008BCC RID: 35788 RVA: 0x0014A794 File Offset: 0x00148994
		private void Update()
		{
			foreach (ValueTuple<RectTransform, RectTransform, UnityAction, UnityAction<bool>> valueTuple in this.recentCloneObjects)
			{
				if (!valueTuple.Item1.IsNull() && !valueTuple.Item2.IsNull())
				{
					valueTuple.Item1.position = valueTuple.Item2.position;
					valueTuple.Item1.sizeDelta = valueTuple.Item2.sizeDelta;
				}
			}
			if (!this.targetOfPointer.IsNull() && this.currentStep.pointer != null)
			{
				TutorialView.PositionRectTransforms(this.targetOfPointer, this.currentStep.pointer.anchor, this.currentStep.pointer.getOffset(), this.pointerRect, this.currentStep.pointer.pivot, false);
			}
			if (this.targetOfArrows.Count > 0 && this.recentArrows.Count > 0 && this.currentStep.arrows.Count > 0)
			{
				for (int i = 0; i < this.currentStep.arrows.Count; i++)
				{
					TutorialView.PositionRectTransforms(this.targetOfArrows[i], this.currentStep.arrows[i].anchor, this.currentStep.arrows[i].getOffset(), this.recentArrows[i].GetComponent<RectTransform>(), this.currentStep.arrows[i].pivot, false);
				}
			}
			Transform parent = this.bubbleView.transform.parent;
			BubbleView[] componentsInChildren = parent.GetComponentsInChildren<BubbleView>(true);
			for (int j = 0; j < this.currentStep.bubbles.Count; j++)
			{
				Bubble bubble = this.currentStep.bubbles[j];
				if (!this.currentRoot.IsNull())
				{
					List<Transform> list = TutorialView.FindChildAtPath(this.currentRoot.transform, true, bubble.target, null);
					for (int k = 0; k < list.Count; k++)
					{
						RectTransform component = list[k].GetComponent<RectTransform>();
						RectTransform component2 = ((componentsInChildren.Length > j + k) ? componentsInChildren[j + k] : UnityEngine.Object.Instantiate<BubbleView>(this.bubbleView, Vector3.zero, Quaternion.identity, parent)).GetComponent<RectTransform>();
						component2.sizeDelta = bubble.getSize();
						TutorialView.PositionRectTransforms(component, bubble.anchor, bubble.getOffset(), component2, bubble.pivot, false);
					}
				}
			}
			if (this.currentStep != null && this.currentRoot != null)
			{
				foreach (Script script in this.currentStep.updateScripts)
				{
					foreach (Transform transform in TutorialView.FindChildAtPath(this.currentRoot.transform, true, script.target, null))
					{
						TutorialView.RunScript(transform.gameObject, script.function, script.delay);
					}
				}
			}
		}

		// Token: 0x06008BCD RID: 35789 RVA: 0x0014AB0C File Offset: 0x00148D0C
		private void HidePointer(ToggleTutorialPointerSignal signal)
		{
			this.pointerRect.SafeActive(signal.isOn);
		}

		// Token: 0x06008BCE RID: 35790 RVA: 0x0014AB20 File Offset: 0x00148D20
		[Button]
		public void Clear()
		{
			foreach (ValueTuple<RectTransform, RectTransform, UnityAction, UnityAction<bool>> valueTuple in this.recentCloneObjects)
			{
				if (!(valueTuple.Item1 == null))
				{
					if (valueTuple.Item2 == null)
					{
						UnityEngine.Object.Destroy(valueTuple.Item1.gameObject);
					}
					else
					{
						int siblingIndex = valueTuple.Item2.GetSiblingIndex();
						Vector3 position = valueTuple.Item2.position;
						Vector2 sizeDelta = valueTuple.Item2.sizeDelta;
						Transform parent = valueTuple.Item2.parent;
						if (this.currentStep.isAddButton)
						{
							Button[] componentsInChildren = valueTuple.Item1.GetComponentsInChildren<Button>();
							for (int i = 0; i < componentsInChildren.Length; i++)
							{
								UnityEngine.Object.Destroy(componentsInChildren[i]);
							}
						}
						TutorialView.RemoveListeners(valueTuple.Item1, valueTuple.Item3, valueTuple.Item4);
						UnityEngine.Object.Destroy(valueTuple.Item2.gameObject);
						if (valueTuple.Item1.GetComponent<CommonCard>() == null)
						{
							valueTuple.Item1.SetParent(parent);
							valueTuple.Item1.SetSiblingIndex(siblingIndex);
							valueTuple.Item1.position = position;
							valueTuple.Item1.sizeDelta = sizeDelta;
						}
					}
				}
			}
			this.targetOfPointer = null;
			this.pointerRect.SafeActive(false);
			this.buttonSkip.SafeActive(false);
			foreach (Component component in this.recentArrows)
			{
				UnityEngine.Object.Destroy(component.gameObject);
			}
			this.recentArrows.Clear();
			this.targetOfArrows.Clear();
			this.ribbonText.transform.parent.SafeActive(false);
			this.bubbleView.transform.parent.GetComponentsInChildren<BubbleView>(true).ForEach(delegate(BubbleView x)
			{
				x.Hide();
			});
			foreach (Image image in this.recentImages)
			{
				UnityEngine.Object.Destroy(image.gameObject);
			}
			this.recentImages.Clear();
			Transform parent2 = this.floatingText.transform.parent;
			for (int j = 0; j < parent2.childCount; j++)
			{
				parent2.GetChild(j).SafeActive(false);
			}
			this.recentCloneObjects.Clear();
			foreach (CanvasGroup canvasGroup in this.rencentLockedCanvasGroups)
			{
				if (!(canvasGroup == null))
				{
					canvasGroup.interactable = true;
				}
			}
			this.rencentLockedCanvasGroups.Clear();
			foreach (CanvasGroup canvasGroup2 in this.recentAddedCanvasGroups)
			{
				if (!(canvasGroup2 == null))
				{
					canvasGroup2.interactable = true;
				}
			}
			this.recentAddedCanvasGroups.Clear();
			foreach (Component component2 in this.recentEnableObjects)
			{
				if (!(component2 == null))
				{
					component2.SafeActive(false);
				}
			}
			this.recentEnableObjects.Clear();
			foreach (Component component3 in this.recentDisableObjects)
			{
				if (!(component3 == null))
				{
					component3.SafeActive(true);
				}
			}
			this.recentDisableObjects.Clear();
			this.bubbleView.Hide();
			this.raycasterenabled = false;
			this.canvasGroup.alpha = 0f;
			if (this.currentStep != null && this.currentRoot != null && this.currentStep.postScripts.Count > 0)
			{
				foreach (Script script in this.currentStep.postScripts)
				{
					foreach (Transform transform in TutorialView.FindChildAtPath(this.currentRoot.transform, true, script.target, null))
					{
						TutorialView.RunScript(transform.gameObject, script.function, script.delay);
					}
				}
			}
			this.timeToFinish = float.MaxValue;
			Time.timeScale = this.timeScale;
		}

		// Token: 0x06008BCF RID: 35791 RVA: 0x0014B0C0 File Offset: 0x001492C0
		private void CallFinish(TutorialStep step)
		{
			if (step != this.currentStep)
			{
				return;
			}
			this.Finish();
		}

		// Token: 0x06008BD0 RID: 35792 RVA: 0x0014B0D2 File Offset: 0x001492D2
		[Button]
		public void Finish()
		{
			if (!this.isShown)
			{
				return;
			}
			this.Delay_OnFinish();
			this.Clear();
			UnityEvent<TutorialStep, GameObject> onFinish = this.OnFinish;
			if (onFinish == null)
			{
				return;
			}
			onFinish.Invoke(this.currentStep, this.currentRoot);
		}

		// Token: 0x06008BD1 RID: 35793 RVA: 0x0014B108 File Offset: 0x00149308
		private void Lock(Component root)
		{
			if (root == null)
			{
				return;
			}
			CanvasGroup canvasGroup = root.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = root.gameObject.AddComponent<CanvasGroup>();
				canvasGroup.interactable = false;
				this.recentAddedCanvasGroups.Add(canvasGroup);
				return;
			}
			if (canvasGroup.interactable)
			{
				canvasGroup.interactable = false;
				this.rencentLockedCanvasGroups.Add(canvasGroup);
			}
		}

		// Token: 0x06008BD2 RID: 35794 RVA: 0x0014B16A File Offset: 0x0014936A
		[Button]
		public void OnClickSkip()
		{
			Action action = this.onSkip;
			if (action != null)
			{
				action();
			}
			this.Delay_OnFinish();
			this.Clear();
		}

		// Token: 0x06008BD3 RID: 35795 RVA: 0x0014B189 File Offset: 0x00149389
		private void Delay_OnShow()
		{
			this.blockerDelay.SafeActive(true);
			if (this.coroutineDelay != null)
			{
				base.StopCoroutine(this.coroutineDelay);
			}
			this.coroutineDelay = base.StartCoroutine(this.Delay_Wait());
		}

		// Token: 0x06008BD4 RID: 35796 RVA: 0x0014B1BD File Offset: 0x001493BD
		private IEnumerator Delay_Wait()
		{
			for (float counter = 0f; counter < 0.5f; counter += Time.unscaledDeltaTime)
			{
				yield return null;
			}
			this.blockerDelay.SafeActive(false);
			yield break;
		}

		// Token: 0x06008BD5 RID: 35797 RVA: 0x0014B1CC File Offset: 0x001493CC
		private void Delay_OnFinish()
		{
			if (this.coroutineDelay != null)
			{
				base.StopCoroutine(this.coroutineDelay);
			}
			this.blockerDelay.SafeActive(false);
		}

		// Token: 0x06008BD6 RID: 35798 RVA: 0x0014B1F0 File Offset: 0x001493F0
		public static void RunScript(GameObject target, string script, float delay)
		{
			int num = script.IndexOf('(');
			if (num < 0)
			{
				return;
			}
			int num2 = script.Substring(num).IndexOf(')');
			string funcName = script.Substring(0, num).Trim();
			string parameter = script.Substring(num + 1, num2 - 1);
			Runner.RunAfterSeconds(delay, delegate
			{
				if (target.gameObject.activeInHierarchy)
				{
					target.SendMessage(funcName, parameter, SendMessageOptions.DontRequireReceiver);
					return;
				}
				target.SendMessageToAll(funcName, new object[]
				{
					parameter
				});
			}, null);
		}

		// Token: 0x06008BD7 RID: 35799 RVA: 0x0014B260 File Offset: 0x00149460
		public static Vector3 PositionRectTransforms(RectTransform targetRect, TextAnchor fromAnchor, Vector3 fromOffset, RectTransform currentRect, TextAnchor toPivot, bool dryRun = false)
		{
			Vector2 vector = AnchorVector.vectors[toPivot] / 2f + Vector2.one / 2f;
			if (!dryRun)
			{
				currentRect.anchorMin = vector;
				currentRect.anchorMax = vector;
				currentRect.pivot = vector;
				currentRect.anchoredPosition = Vector2.zero;
			}
			Vector3 localScale = targetRect.localScale;
			Rect rect = targetRect.rect;
			Vector3 vector2 = new Vector3(rect.width * localScale.x, rect.height * localScale.y, 0f);
			Vector2 vector3 = AnchorVector.vectors[fromAnchor];
			Vector3 vector4 = new Vector3(vector3.x * vector2.x, vector3.y * vector2.y);
			vector4 /= 2f;
			vector4 += fromOffset;
			Vector3 position = targetRect.parent.TransformPoint(targetRect.localPosition + vector4);
			Vector3 vector5 = currentRect.parent.InverseTransformPoint(position);
			if (!dryRun)
			{
				currentRect.localPosition = vector5;
			}
			LayoutRebuilder.MarkLayoutForRebuild(currentRect);
			return vector5;
		}

		// Token: 0x06008BD8 RID: 35800 RVA: 0x0014B378 File Offset: 0x00149578
		private static void AppendPathsFromRoot(Transform root, string currentPath, List<string> paths)
		{
			currentPath = (currentPath.IsNullOrEmpty() ? root.name : (currentPath + "/" + root.name));
			if (root.childCount == 0)
			{
				paths.Add(currentPath);
				return;
			}
			foreach (object obj in root)
			{
				Transform transform = (Transform)obj;
				if (!(transform == null))
				{
					TutorialView.AppendPathsFromRoot(transform, currentPath, paths);
				}
			}
		}

		// Token: 0x06008BD9 RID: 35801 RVA: 0x0014B40C File Offset: 0x0014960C
		public static List<Transform> FindChildAtPath(Transform root, bool includeUnactive, string path, string[] splits = null)
		{
			if (path != null && path.StartsWith("regex-"))
			{
				return TutorialView.FindTransformsWithRegex(root, path);
			}
			if (path != null && path.StartsWith("!"))
			{
				return TutorialView.FindTransformsWithAbsoulutePath(path);
			}
			if (path != null && path.StartsWith("/"))
			{
				root = null;
			}
			return TutorialView.FindTransformsWithPath(root, includeUnactive, path, splits);
		}

		// Token: 0x06008BDA RID: 35802 RVA: 0x0014B464 File Offset: 0x00149664
		private static List<Transform> FindTransformsWithRegex(Transform root, string path)
		{
			List<string> list = new List<string>();
			List<Transform> list2 = new List<Transform>();
			List<string> list3 = new List<string>();
			TutorialView.AppendPathsFromRoot(root, string.Empty, list);
			string pattern = path.Substring(6);
			foreach (string input in list)
			{
				foreach (object obj in Regex.Matches(input, pattern))
				{
					string value = ((Match)obj).Value;
					if (!list3.Contains(value))
					{
						list3.Add(value);
						GameObject gameObject = GameObject.Find(value);
						if (!(gameObject == null))
						{
							list2.Add(gameObject.transform);
						}
					}
				}
			}
			return list2;
		}

		// Token: 0x06008BDB RID: 35803 RVA: 0x0014B558 File Offset: 0x00149758
		private static List<Transform> FindTransformsWithAbsoulutePath(string path)
		{
			GameObject gameObject = GameObject.Find(path.Substring(1, path.Length - 1));
			List<Transform> list = new List<Transform>();
			if (gameObject != null)
			{
				list.Add(gameObject.transform);
			}
			return list;
		}

		// Token: 0x06008BDC RID: 35804 RVA: 0x0014B598 File Offset: 0x00149798
		private static List<Transform> FindTransformsWithPath(Transform root, bool includeUnactive, string path, string[] splits)
		{
			if (string.IsNullOrEmpty(path) && splits == null)
			{
				return new List<Transform>
				{
					root
				};
			}
			if (splits == null)
			{
				splits = path.Split('/', StringSplitOptions.None);
			}
			string[] array = splits[0].Split('#', StringSplitOptions.None);
			string findName = array[0];
			int num = -1;
			if (array.Length > 1)
			{
				int.TryParse(array[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out num);
			}
			List<Transform> list = new List<Transform>();
			if (root == null)
			{
				list = (from x in SceneManager.GetActiveScene().GetRootGameObjects()
				select x.transform).ToList<Transform>();
			}
			else
			{
				for (int i = 0; i < root.childCount; i++)
				{
					Transform child = root.GetChild(i);
					if (includeUnactive || child.gameObject.activeSelf)
					{
						list.Add(child);
					}
				}
			}
			List<Transform> list2;
			if (findName.StartsWith("%") && findName.EndsWith("%"))
			{
				string find = findName.Substring(1, findName.Length - 2);
				list2 = (from x in list
				where x.name.Contains(find)
				select x).ToList<Transform>();
			}
			else if (findName.StartsWith("%"))
			{
				string find = findName.Substring(1, findName.Length - 1);
				list2 = (from x in list
				where x.name.EndsWith(find)
				select x).ToList<Transform>();
			}
			else if (findName.EndsWith("%"))
			{
				string find = findName.Substring(0, findName.Length - 1);
				list2 = (from x in list
				where x.name.StartsWith(find)
				select x).ToList<Transform>();
			}
			else
			{
				list2 = (from x in list
				where x.name == findName
				select x).ToList<Transform>();
			}
			List<Transform> list3 = new List<Transform>();
			if (num > -1 && list2.Count > 0)
			{
				list3.Add(list2[num]);
			}
			else
			{
				list3 = new List<Transform>(list2);
			}
			if (splits.Length > 1)
			{
				List<Transform> list4 = new List<Transform>();
				foreach (Transform root2 in list3)
				{
					list4.AddRange(TutorialView.FindChildAtPath(root2, includeUnactive, null, splits.Skip(1).ToArray<string>()));
				}
				return list4;
			}
			return list3;
		}

		// Token: 0x06008BDD RID: 35805 RVA: 0x0014B848 File Offset: 0x00149A48
		public static void AddListeners(Component root, UnityAction callback, UnityAction<bool> callbackBool)
		{
			Toggle[] componentsInChildren = root.GetComponentsInChildren<Toggle>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].onValueChanged.AddListener(callbackBool);
			}
			Button[] componentsInChildren2 = root.GetComponentsInChildren<Button>();
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].onClick.AddListener(callback);
			}
		}

		// Token: 0x06008BDE RID: 35806 RVA: 0x0014B89C File Offset: 0x00149A9C
		public static void RemoveListeners(Component root, UnityAction callback, UnityAction<bool> callbackBool)
		{
			Toggle[] componentsInChildren = root.GetComponentsInChildren<Toggle>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].onValueChanged.RemoveListener(callbackBool);
			}
			Button[] componentsInChildren2 = root.GetComponentsInChildren<Button>();
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].onClick.RemoveListener(callback);
			}
		}

		// Token: 0x170017F4 RID: 6132
		// (get) Token: 0x06008BDF RID: 35807 RVA: 0x0014B8F0 File Offset: 0x00149AF0
		public float shownDuration
		{
			get
			{
				return this.realtimeSinceStartup - this.startShowTime;
			}
		}

		// Token: 0x06008BE0 RID: 35808 RVA: 0x0014B8FF File Offset: 0x00149AFF
		private void Awake()
		{
			this.realtimeSinceStartup = Time.realtimeSinceStartup;
		}

		// Token: 0x06008BE1 RID: 35809 RVA: 0x0014B90C File Offset: 0x00149B0C
		private IEnumerator UnscaleUpdate()
		{
			for (;;)
			{
				yield return null;
				this.realtimeSinceStartup += Time.unscaledDeltaTime;
				if (this.isShown && this.realtimeSinceStartup >= this.timeToFinish)
				{
					base.SendMessage("Finish");
				}
			}
			yield break;
		}

		// Token: 0x040042B2 RID: 17074
		public Canvas canvas;

		// Token: 0x040042B3 RID: 17075
		public GraphicRaycaster raycaster;

		// Token: 0x040042B4 RID: 17076
		public CanvasGroup canvasGroup;

		// Token: 0x040042B5 RID: 17077
		public Graphic fader;

		// Token: 0x040042B6 RID: 17078
		public Graphic blocker;

		// Token: 0x040042B7 RID: 17079
		public Transform container;

		// Token: 0x040042B8 RID: 17080
		public Image rawImage;

		// Token: 0x040042B9 RID: 17081
		public BubbleView bubbleView;

		// Token: 0x040042BA RID: 17082
		public TextMeshProUGUI ribbonText;

		// Token: 0x040042BB RID: 17083
		public Image ribbonAvatar;

		// Token: 0x040042BC RID: 17084
		public RectTransform pointerRect;

		// Token: 0x040042BD RID: 17085
		public PointerAnimator pointerAnimator;

		// Token: 0x040042BE RID: 17086
		public PointerAnimatorScript pointerAnimatorScript;

		// Token: 0x040042BF RID: 17087
		public RectTransform floatingText;

		// Token: 0x040042C0 RID: 17088
		public RectTransform arrowRect;

		// Token: 0x040042C1 RID: 17089
		public Button buttonSkip;

		// Token: 0x040042C2 RID: 17090
		private Action onSkip;

		// Token: 0x040042C3 RID: 17091
		public TutorialStep currentStep;

		// Token: 0x040042C4 RID: 17092
		private GameObject currentRoot;

		// Token: 0x040042C5 RID: 17093
		[TupleElementNames(new string[]
		{
			"source",
			"clone",
			"callback",
			"callbackBool"
		})]
		private readonly List<ValueTuple<RectTransform, RectTransform, UnityAction, UnityAction<bool>>> recentCloneObjects = new List<ValueTuple<RectTransform, RectTransform, UnityAction, UnityAction<bool>>>();

		// Token: 0x040042C6 RID: 17094
		private readonly List<CanvasGroup> recentAddedCanvasGroups = new List<CanvasGroup>();

		// Token: 0x040042C7 RID: 17095
		private readonly List<CanvasGroup> rencentLockedCanvasGroups = new List<CanvasGroup>();

		// Token: 0x040042C8 RID: 17096
		private readonly List<Component> recentDisableObjects = new List<Component>();

		// Token: 0x040042C9 RID: 17097
		private readonly List<Component> recentEnableObjects = new List<Component>();

		// Token: 0x040042CA RID: 17098
		private readonly List<Component> recentArrows = new List<Component>();

		// Token: 0x040042CB RID: 17099
		private readonly List<Image> recentImages = new List<Image>();

		// Token: 0x040042CC RID: 17100
		private RectTransform targetOfPointer;

		// Token: 0x040042CD RID: 17101
		private List<RectTransform> targetOfArrows = new List<RectTransform>();

		// Token: 0x040042CE RID: 17102
		private Coroutine startCoroutine;

		// Token: 0x040042CF RID: 17103
		private float timeScale = 1f;

		// Token: 0x040042D0 RID: 17104
		public UnityEvent<TutorialStep, GameObject> OnFinish;

		// Token: 0x040042D1 RID: 17105
		public const float DelayDuration = 0.5f;

		// Token: 0x040042D2 RID: 17106
		public GameObject blockerDelay;

		// Token: 0x040042D3 RID: 17107
		private Coroutine coroutineDelay;

		// Token: 0x040042D4 RID: 17108
		private float timeToFinish = float.MaxValue;

		// Token: 0x040042D5 RID: 17109
		private float startShowTime;

		// Token: 0x040042D6 RID: 17110
		public float realtimeSinceStartup;
	}
}
