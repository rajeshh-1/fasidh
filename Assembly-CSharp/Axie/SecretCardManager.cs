using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020007A7 RID: 1959
	[UnitySingleton(UnitySingletonAttribute.Type.ExistsInScene, true, "", false, new string[]
	{

	})]
	public class SecretCardManager : UnitySingleton<SecretCardManager>
	{
		// Token: 0x06005AE2 RID: 23266 RVA: 0x000A5A5D File Offset: 0x000A3C5D
		protected override void Awake()
		{
			base.Awake();
			this.OnValidate();
		}

		// Token: 0x06005AE3 RID: 23267 RVA: 0x000A5A6C File Offset: 0x000A3C6C
		private void OnValidate()
		{
			if (this.parentRect == null)
			{
				this.parentRect = base.GetComponent<RectTransform>();
			}
			if (this.mainCamera == null)
			{
				this.mainCamera = Camera.main;
			}
			if (this.mainCamera == null)
			{
				this.mainCamera = UnityEngine.Object.FindObjectOfType<Camera>();
			}
		}

		// Token: 0x06005AE4 RID: 23268 RVA: 0x000A5AC8 File Offset: 0x000A3CC8
		private void Update()
		{
			foreach (KeyValuePair<Transform, Transform> keyValuePair in this.cardsAndTargets)
			{
				if (!(keyValuePair.Key == null) && !(keyValuePair.Key == null))
				{
					Vector3 v = this.mainCamera.WorldToScreenPoint(keyValuePair.Value.position + SecretCardManager.delta);
					Vector2 v2;
					RectTransformUtility.ScreenPointToLocalPointInRectangle(this.parentRect, v, null, out v2);
					keyValuePair.Key.localPosition = v2;
				}
			}
		}

		// Token: 0x06005AE5 RID: 23269 RVA: 0x000A5B7C File Offset: 0x000A3D7C
		public void SpawnSecretCard(Transform target, Transform iconTransform, string cardUniqueId)
		{
			this.OnValidate();
			if (this.mainCamera == null)
			{
				Debug.LogError("Null mainCamera");
				return;
			}
			if (this.parentRect == null)
			{
				Debug.LogError("Null parentRect");
				return;
			}
			BattleCardInfo battleCardInfo = UnitySingleton<BattleCardDictionary>.instance.Find(cardUniqueId);
			if (battleCardInfo == null)
			{
				return;
			}
			GameObject temp = new GameObject("Temporary");
			temp.AddComponent<RectTransform>();
			temp.transform.SetParent(this.parentRect);
			temp.transform.localScale = Vector3.one;
			CommonCard card = CardFactory.NewNormalCard(battleCardInfo, temp.transform);
			Vector3 v = this.mainCamera.WorldToScreenPoint(target.position + SecretCardManager.delta);
			Vector2 v2;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(this.parentRect, v, null, out v2);
			temp.transform.localPosition = v2;
			card.rectTransform.localPosition = Vector3.zero;
			card.SetRotate(0f);
			card.SetScale(1f);
			if (this.spriteIcon == null)
			{
				this.spriteIcon = Resources.Load<Sprite>("Sprites/Common/icon-secret-card@4x");
			}
			GameObject gameObject = new GameObject("icon");
			gameObject.transform.SetParent(card.transform.parent);
			gameObject.transform.SetSiblingIndex(card.transform.GetSiblingIndex() - 1);
			gameObject.transform.localScale = Vector3.one;
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.sizeDelta = new Vector2(36f, 45.5f);
			Image image = gameObject.AddComponent<Image>();
			image.sprite = this.spriteIcon;
			if (iconTransform != null)
			{
				Vector3 v3 = this.mainCamera.WorldToScreenPoint(iconTransform.position);
				Vector2 v4;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(this.parentRect, v3, null, out v4);
				rectTransform.localPosition = v4;
			}
			else
			{
				rectTransform.localPosition = Vector3.zero;
			}
			this.cardsAndTargets.Add(temp.transform, target);
			this.PlayAnimation(card.transform, image, delegate
			{
			}, delegate
			{
				this.cardsAndTargets.Remove(temp.transform);
				UnityEngine.Object.Destroy(card.gameObject);
				UnityEngine.Object.Destroy(temp.gameObject);
			});
		}

		// Token: 0x06005AE6 RID: 23270 RVA: 0x000A5E00 File Offset: 0x000A4000
		private void PlayAnimation(Transform card, Image icon, Action moveComplete, Action onComplete)
		{
			RectTransform cardRect = card.GetComponent<RectTransform>();
			card.gameObject.SetActive(false);
			card.localRotation = Quaternion.Euler(0f, -89.9f, 0f);
			icon.color = Color.white;
			icon.transform.localScale = Vector3.one;
			icon.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			icon.transform.DOScale(1.82f, 0.5f);
			icon.transform.DOBlendableLocalMoveBy(card.localPosition - icon.transform.localPosition, 0.5f, false);
			icon.transform.DOBlendableLocalMoveBy(new Vector3(0f, 20f, 0f), 0.25f, false).OnComplete(delegate
			{
				icon.transform.DOBlendableLocalMoveBy(new Vector3(0f, -20f, 0f), 0.25f, false).SetEase(Ease.InOutSine);
			}).SetEase(Ease.InOutSine);
			TweenCallback <>9__4;
			TweenCallback <>9__2;
			Action <>9__6;
			TweenCallback <>9__5;
			TweenCallback <>9__3;
			icon.transform.DOLocalRotate(new Vector3(0f, 269.9f, 0f), 0.5f, RotateMode.FastBeyond360).OnComplete(delegate
			{
				icon.color = new Color(0f, 0f, 0f, 0f);
				card.gameObject.SetActive(true);
				card.DOLocalRotate(new Vector3(0f, 0f, 0f), 0.5f, RotateMode.Fast);
				cardRect.ChangePivot(new Vector2(0.5f, 0f));
				TweenerCore<Vector3, Vector3, VectorOptions> t = card.DOScaleY(0.8f, 0.25f);
				TweenCallback action;
				if ((action = <>9__2) == null)
				{
					action = (<>9__2 = delegate()
					{
						TweenerCore<Vector3, Vector3, VectorOptions> t3 = card.DOScaleY(1f, 0.25f);
						TweenCallback action3;
						if ((action3 = <>9__4) == null)
						{
							action3 = (<>9__4 = delegate()
							{
								cardRect.ChangePivot(new Vector2(0.5f, 0.5f));
								Action moveComplete2 = moveComplete;
								if (moveComplete2 == null)
								{
									return;
								}
								moveComplete2();
							});
						}
						t3.OnComplete(action3);
					});
				}
				t.OnComplete(action);
				TweenerCore<Vector3, Vector3, VectorOptions> t2 = card.DOScaleX(1.2f, 0.25f);
				TweenCallback action2;
				if ((action2 = <>9__3) == null)
				{
					action2 = (<>9__3 = delegate()
					{
						TweenerCore<Vector3, Vector3, VectorOptions> t3 = card.DOScaleX(1f, 0.25f);
						TweenCallback action3;
						if ((action3 = <>9__5) == null)
						{
							action3 = (<>9__5 = delegate()
							{
								MonoBehaviour <>4__this = this;
								float seconds = 2f;
								Action action4;
								if ((action4 = <>9__6) == null)
								{
									action4 = (<>9__6 = delegate()
									{
										if (icon != null && icon.gameObject != null)
										{
											UnityEngine.Object.Destroy(icon.gameObject, 0.2f);
										}
										Action onComplete2 = onComplete;
										if (onComplete2 == null)
										{
											return;
										}
										onComplete2();
									});
								}
								<>4__this.RunAfterSeconds(seconds, action4);
							});
						}
						t3.OnComplete(action3);
					});
				}
				t2.OnComplete(action2);
			});
		}

		// Token: 0x04001B63 RID: 7011
		public static Vector3 delta = new Vector3(0f, 0.5f, 0f);

		// Token: 0x04001B64 RID: 7012
		public RectTransform parentRect;

		// Token: 0x04001B65 RID: 7013
		public Camera mainCamera;

		// Token: 0x04001B66 RID: 7014
		private readonly Dictionary<Transform, Transform> cardsAndTargets = new Dictionary<Transform, Transform>();

		// Token: 0x04001B67 RID: 7015
		private Sprite spriteIcon;
	}
}
