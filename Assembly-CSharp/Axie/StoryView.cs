using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020010BA RID: 4282
	public class StoryView : BaseUIView
	{
		// Token: 0x06008345 RID: 33605 RVA: 0x0012E554 File Offset: 0x0012C754
		protected override void OnBeforeShow(object initData)
		{
			this.skipped = false;
			this.viewData = (StoryView.ViewData)initData;
			DataSystem instance = Locator<DataSystem>.Instance;
			this.stories = (from x in instance.Get<StoryStepInfos>(null)
			where x.storyId == this.viewData.storyId
			select x).ToList<StoryStepInfo>();
			if (this.stories.Count == 0)
			{
				this.RunAfterFrames(3, new Action(this.CompleteStoryAndHide));
			}
		}

		// Token: 0x06008346 RID: 33606 RVA: 0x0012E5BE File Offset: 0x0012C7BE
		protected override void OnShown()
		{
			this.index = -1;
			this.Next();
		}

		// Token: 0x06008347 RID: 33607 RVA: 0x0012E5D0 File Offset: 0x0012C7D0
		public void SkipTyping()
		{
			if (this.tmpLeftMessage.gameObject.activeInHierarchy)
			{
				if (this.tmpLeftMessage.isTyping)
				{
					this.tmpLeftMessage.CompleteText();
					return;
				}
				this.Next();
				return;
			}
			else
			{
				if (!this.tmpMidMessage.gameObject.activeInHierarchy)
				{
					if (this.tmpRightMessage.gameObject.activeInHierarchy)
					{
						if (this.tmpRightMessage.isTyping)
						{
							this.tmpRightMessage.CompleteText();
							return;
						}
						this.Next();
					}
					return;
				}
				if (this.tmpMidMessage.isTyping)
				{
					this.tmpMidMessage.CompleteText();
					return;
				}
				this.Next();
				return;
			}
		}

		// Token: 0x06008348 RID: 33608 RVA: 0x0012E674 File Offset: 0x0012C874
		public void Next()
		{
			this.index++;
			if (this.index >= this.stories.Count)
			{
				this.CompleteStoryAndHide();
				return;
			}
			StoryStepInfo story = this.stories[this.index];
			if (story.background.IsOk())
			{
				if (story.background.EndsWith("prefab"))
				{
					this.background.SafeActive(false);
					GameObject gameObject = this.backgrounds.FirstOrDefault((GameObject go) => go.name == story.background);
					if (gameObject)
					{
						gameObject.SafeActive(true);
					}
					else
					{
						UnitySingleton<MasterAssetDB>.instance.LoadAsync<GameObject>(story.background, delegate(string s, GameObject o)
						{
							if (!o)
							{
								return;
							}
							GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(o, Vector3.zero, Quaternion.identity, this.backgroundParent);
							gameObject2.name = story.background;
							gameObject2.GetComponent<RectTransform>().SetFullParent();
							this.backgrounds.Add(gameObject2);
						}, null);
					}
				}
				else
				{
					this.backgrounds.ForEach(delegate(GameObject x)
					{
						x.SafeActive(false);
					});
					UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(story.background, delegate(string s, Sprite sprite)
					{
						this.background.SafeActive(sprite != null);
						if (sprite == null)
						{
							return;
						}
						this.background.sprite = sprite;
						this.ratioFitter.aspectRatio = sprite.rect.width / sprite.rect.height;
						this.ratioFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
					}, null);
				}
			}
			else
			{
				this.background.SafeActive(false);
				this.backgrounds.ForEach(delegate(GameObject x)
				{
					x.SafeActive(false);
				});
			}
			this.messageBox.SafeActive(story.leftMessage.IsOk() || story.rightMessage.IsOk());
			if (story.leftNames.IsOk())
			{
				this.tmpLeftName.transform.parent.SafeActive(true);
				this.tmpLeftName.SafeText(I2L.SafeGet("StoryStep/" + story.leftNames, story.leftNames, null));
			}
			else
			{
				this.tmpLeftName.transform.parent.SafeActive(false);
			}
			if (story.rightNames.IsOk())
			{
				this.tmpRightName.transform.parent.SafeActive(true);
				this.tmpRightName.SafeText(I2L.SafeGet("StoryStep/" + story.rightNames, story.rightNames, null));
			}
			else
			{
				this.tmpRightName.transform.parent.SafeActive(false);
			}
			if (story.leftMessage.IsOk())
			{
				this.tmpLeftMessage.transform.parent.SafeActive(true);
				this.tmpLeftMessage.SetText(I2L.SafeGet("StoryStep/" + story.leftMessage, null, null));
			}
			else
			{
				this.tmpLeftMessage.transform.parent.SafeActive(false);
			}
			if (story.midMessage.IsOk())
			{
				this.tmpMidMessage.transform.SafeActive(true);
				this.tmpMidMessage.SetText(I2L.SafeGet("StoryStep/" + story.midMessage, null, null));
			}
			else
			{
				this.tmpMidMessage.transform.SafeActive(false);
			}
			if (story.rightMessage.IsOk())
			{
				this.tmpRightMessage.transform.parent.SafeActive(true);
				this.tmpRightMessage.SetText(I2L.SafeGet("StoryStep/" + story.rightMessage, null, null));
			}
			else
			{
				this.tmpRightMessage.transform.parent.SafeActive(false);
			}
			Utils.ShowCachedViews<string>(this.leftAvatar, story.GetLeftAvatars(), this.listLeftAvatars, delegate(GameObject avatar, string url)
			{
				Image image = avatar.GetComponentsInChildren<Image>().First<Image>();
				image.SafeActive(false);
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(url, delegate(string s, Sprite sprite)
				{
					image.sprite = sprite;
					image.SafeActive(image.sprite != null);
					if (image.sprite == null)
					{
						Log.Error("Not found avatar: " + url, null);
					}
					AspectRatioFitter component = image.GetComponent<AspectRatioFitter>();
					if (component && image.sprite)
					{
						component.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
						component.aspectRatio = image.sprite.rect.width / image.sprite.rect.height;
					}
				}, null);
			});
			Utils.ShowCachedViews<string>(this.rightAvatar, story.GetRightAvatars(), this.listRightAvatars, delegate(GameObject avatar, string url)
			{
				Image image = avatar.GetComponentsInChildren<Image>().First<Image>();
				image.SafeActive(false);
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(url, delegate(string s, Sprite sprite)
				{
					image.sprite = sprite;
					image.SafeActive(image.sprite != null);
					if (image.sprite == null)
					{
						Log.Error("Not found avatar: " + url, null);
					}
					AspectRatioFitter component = image.GetComponent<AspectRatioFitter>();
					if (component && image.sprite != null)
					{
						component.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
						component.aspectRatio = image.sprite.rect.width / image.sprite.rect.height;
					}
				}, null);
			});
			if (this.index == this.stories.Count - 1)
			{
				this.buttonSkip.SafeActive(false);
				Runner.RunAfterSeconds(3f, new Action(this.OnClickSkip), null);
			}
		}

		// Token: 0x06008349 RID: 33609 RVA: 0x0012EAC8 File Offset: 0x0012CCC8
		protected override void OnHided()
		{
			base.OnHided();
			Action<string, bool> onHidden = this.viewData.onHidden;
			if (onHidden == null)
			{
				return;
			}
			onHidden(this.viewData.storyId, this.skipped);
		}

		// Token: 0x0600834A RID: 33610 RVA: 0x0012EAF6 File Offset: 0x0012CCF6
		public void CompleteStoryAndHide()
		{
			UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
			GameServerAPI.Dispatch(FluxActions.CompleteStory(this.viewData.storyId), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
				this.Hide();
			});
		}

		// Token: 0x0600834B RID: 33611 RVA: 0x0012EB35 File Offset: 0x0012CD35
		public void OnClickSkip()
		{
			this.skipped = true;
			this.CompleteStoryAndHide();
		}

		// Token: 0x04003CDC RID: 15580
		public RectTransform backgroundParent;

		// Token: 0x04003CDD RID: 15581
		public Image background;

		// Token: 0x04003CDE RID: 15582
		public AspectRatioFitter ratioFitter;

		// Token: 0x04003CDF RID: 15583
		public GameObject buttonSkip;

		// Token: 0x04003CE0 RID: 15584
		public GameObject messageBox;

		// Token: 0x04003CE1 RID: 15585
		public GameObject leftAvatar;

		// Token: 0x04003CE2 RID: 15586
		public GameObject rightAvatar;

		// Token: 0x04003CE3 RID: 15587
		public TextMeshProUGUI tmpLeftName;

		// Token: 0x04003CE4 RID: 15588
		public TextMeshProUGUI tmpRightName;

		// Token: 0x04003CE5 RID: 15589
		public TypingTextMesh tmpLeftMessage;

		// Token: 0x04003CE6 RID: 15590
		public TypingTextMesh tmpMidMessage;

		// Token: 0x04003CE7 RID: 15591
		public TypingTextMesh tmpRightMessage;

		// Token: 0x04003CE8 RID: 15592
		private List<GameObject> backgrounds = new List<GameObject>();

		// Token: 0x04003CE9 RID: 15593
		private readonly List<GameObject> listLeftAvatars = new List<GameObject>();

		// Token: 0x04003CEA RID: 15594
		private readonly List<GameObject> listRightAvatars = new List<GameObject>();

		// Token: 0x04003CEB RID: 15595
		private List<StoryStepInfo> stories = new List<StoryStepInfo>();

		// Token: 0x04003CEC RID: 15596
		private int index;

		// Token: 0x04003CED RID: 15597
		private StoryView.ViewData viewData;

		// Token: 0x04003CEE RID: 15598
		private bool skipped;

		// Token: 0x020010BB RID: 4283
		public class ViewData
		{
			// Token: 0x04003CEF RID: 15599
			public string storyId;

			// Token: 0x04003CF0 RID: 15600
			public Action<string, bool> onHidden;
		}
	}
}
