using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x020010B0 RID: 4272
	public class GuideReplayTutorial : BaseUIView
	{
		// Token: 0x06008324 RID: 33572 RVA: 0x0012DED9 File Offset: 0x0012C0D9
		public static bool IsShowReplayGuide(string tutorialId)
		{
			return GuideReplayTutorial.supportTutorialIds.Contains(tutorialId);
		}

		// Token: 0x06008325 RID: 33573 RVA: 0x0012DEE6 File Offset: 0x0012C0E6
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this.viewData = (GuideReplayTutorial.ViewData)initData;
			this.Setup(this.viewData.tutorialId);
		}

		// Token: 0x06008326 RID: 33574 RVA: 0x0012DF0C File Offset: 0x0012C10C
		private GameObject GetReplayLocation(string locationId)
		{
			GuideReplayTutorial.ReplayLocation replayLocation = this.locationTemplates.FirstOrDefault((GuideReplayTutorial.ReplayLocation dest) => dest.guideIcon == locationId);
			if (replayLocation == null)
			{
				return null;
			}
			return replayLocation.view;
		}

		// Token: 0x06008327 RID: 33575 RVA: 0x0012DF48 File Offset: 0x0012C148
		private void Setup(string tutorialId)
		{
			if (tutorialId == "combat_tutorial4")
			{
				this.SetupGuide(I2L.adventure_mode, string.Empty, "button_replay_tutorial_pve");
				return;
			}
			if (tutorialId == "rune_tutorial" || tutorialId == "charm_tutorial")
			{
				this.SetupGuide(I2L.choose_one_axie, string.Empty, "button_replay_tutorial");
				return;
			}
			if (tutorialId == "my_team_tutorial")
			{
				this.SetupGuide(string.Empty, "button_team", "button_replay_tutorial");
				return;
			}
			if (tutorialId == "crafting_tutorial")
			{
				this.SetupGuide(string.Empty, "button_craft", "button_replay_tutorial");
				return;
			}
			if (!(tutorialId == "pvp_practice_tutorial"))
			{
				return;
			}
			this.SetupGuide(I2L.arena_mode, string.Empty, "button_replay_tutorial");
		}

		// Token: 0x06008328 RID: 33576 RVA: 0x0012E014 File Offset: 0x0012C214
		private void SetupGuide(string startLocationTxt, string startLocationId, string endLocationId)
		{
			this.HideAll();
			object obj = startLocationTxt.IsNullOrEmpty() ? this.GetReplayLocation(startLocationId) : this.txtLocationGuide.gameObject;
			this.txtLocationGuide.SafeText(startLocationTxt);
			object gameObject = obj;
			gameObject.SafeActive(true);
			gameObject.SafeParent(this.startLocationHolder);
			GameObject replayLocation = this.GetReplayLocation(endLocationId);
			replayLocation.SafeActive(true);
			replayLocation.SafeParent(this.endLocationHolder);
		}

		// Token: 0x06008329 RID: 33577 RVA: 0x0012E07C File Offset: 0x0012C27C
		private void HideAll()
		{
			foreach (GuideReplayTutorial.ReplayLocation replayLocation in this.locationTemplates)
			{
				replayLocation.view.SafeActive(false);
			}
			this.txtLocationGuide.SafeActive(false);
		}

		// Token: 0x04003CB6 RID: 15542
		private static readonly List<string> supportTutorialIds = new List<string>
		{
			"combat_tutorial4",
			"rune_tutorial",
			"charm_tutorial",
			"my_team_tutorial",
			"crafting_tutorial",
			"pvp_practice_tutorial"
		};

		// Token: 0x04003CB7 RID: 15543
		[SerializeField]
		private TextMeshProUGUI txtLocationGuide;

		// Token: 0x04003CB8 RID: 15544
		[SerializeField]
		private List<GuideReplayTutorial.ReplayLocation> locationTemplates;

		// Token: 0x04003CB9 RID: 15545
		[SerializeField]
		private Transform startLocationHolder;

		// Token: 0x04003CBA RID: 15546
		[SerializeField]
		private Transform endLocationHolder;

		// Token: 0x04003CBB RID: 15547
		private GuideReplayTutorial.ViewData viewData;

		// Token: 0x020010B1 RID: 4273
		public class ViewData
		{
			// Token: 0x04003CBC RID: 15548
			public string tutorialId;
		}

		// Token: 0x020010B2 RID: 4274
		[Serializable]
		public class ReplayLocation
		{
			// Token: 0x04003CBD RID: 15549
			private static readonly string[] guideIcons = GuideReplayTutorial.GuideIcon.guideIcons;

			// Token: 0x04003CBE RID: 15550
			public string guideIcon;

			// Token: 0x04003CBF RID: 15551
			public GameObject view;
		}

		// Token: 0x020010B3 RID: 4275
		private class GuideIcon
		{
			// Token: 0x04003CC0 RID: 15552
			public const string craftButton = "button_craft";

			// Token: 0x04003CC1 RID: 15553
			public const string teamButton = "button_team";

			// Token: 0x04003CC2 RID: 15554
			public const string replayTutorialButton = "button_replay_tutorial";

			// Token: 0x04003CC3 RID: 15555
			public const string replayTutorialPveButton = "button_replay_tutorial_pve";

			// Token: 0x04003CC4 RID: 15556
			public static string[] guideIcons = (from fieldInfo in typeof(GuideReplayTutorial.GuideIcon).GetFields()
			where fieldInfo.FieldType == typeof(string)
			select (string)fieldInfo.GetValue(null)).ToArray<string>();
		}
	}
}
