using System;
using System.Runtime.CompilerServices;
using EasyButtons;
using Origin.State;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000832 RID: 2098
	public class BattlePlayerInfo : MonoBehaviour
	{
		// Token: 0x06005CDB RID: 23771 RVA: 0x000AE694 File Offset: 0x000AC894
		public void SetUICustom(bool isPvE)
		{
			BattlePlayerInfo.UICustom uicustom = isPvE ? this.customPVE : this.customPVP;
			this.customPVE.SetActive(false);
			this.customPVP.SetActive(false);
			uicustom.SetActive(true);
			this.hpBar = uicustom.hpBar;
			this.eloText = uicustom.txtElo;
			this.playerStatusesView = uicustom.statusesView;
		}

		// Token: 0x06005CDC RID: 23772 RVA: 0x000AE6F6 File Offset: 0x000AC8F6
		[return: TupleElementNames(new string[]
		{
			"hand",
			"input"
		})]
		public ValueTuple<HandController, PlayerInput> handAndInput()
		{
			return new ValueTuple<HandController, PlayerInput>((this.handController == null) ? null : this.handController, (this.playerInput == null) ? null : this.playerInput);
		}

		// Token: 0x17001085 RID: 4229
		// (set) Token: 0x06005CDD RID: 23773 RVA: 0x000AE72B File Offset: 0x000AC92B
		public float HighlightEnergy
		{
			set
			{
				if (this.energyHighlighter != null)
				{
					this.energyHighlighter.additive = value;
				}
			}
		}

		// Token: 0x06005CDE RID: 23774 RVA: 0x000AE748 File Offset: 0x000AC948
		[Button]
		public void ToggleEnableAll(bool enable)
		{
			if (this.energyText != null)
			{
				this.energyText.transform.parent.gameObject.SetActive(enable);
			}
			if (this.energyView != null)
			{
				this.energyView.gameObject.SetActive(enable);
			}
			if (this.drawText != null)
			{
				this.drawText.transform.parent.gameObject.SetActive(enable);
			}
			if (this.discardText != null)
			{
				this.discardText.transform.parent.gameObject.SetActive(enable);
			}
			if (this.banishText != null)
			{
				this.banishText.transform.parent.gameObject.SetActive(enable);
			}
			if (this.drawPileView != null)
			{
				this.drawPileView.gameObject.SetActive(enable);
			}
			if (this.discardPileView != null)
			{
				this.discardPileView.gameObject.SetActive(enable);
			}
			if (this.playerStatusesView != null)
			{
				this.playerStatusesView.gameObject.SetActive(enable);
			}
		}

		// Token: 0x06005CDF RID: 23775 RVA: 0x000AE878 File Offset: 0x000ACA78
		public void SetPlayer(PlayerState player, string username)
		{
			this.playerState = player;
			if (this.energyView)
			{
				this.energyView.playerState = player;
			}
			AddressBookStateCache.GetProfile(player.Info.UserId, delegate(IProfileData profile)
			{
				if (profile == null)
				{
					profile = new ProfileData
					{
						userID = player.Info.UserId,
						name = username
					};
				}
				this.nameText.SafeText(profile.name);
				if (this.avatarView != null)
				{
					this.avatarView.Setup(profile);
				}
			});
		}

		// Token: 0x06005CE0 RID: 23776 RVA: 0x000AE8EC File Offset: 0x000ACAEC
		public void SetEnergy(int energy, int energyPerTurn)
		{
			string str = I2L.energy_text.Replace("{energy}", energy.ToString()).Replace("{energy_per_turn}", energyPerTurn.ToString());
			if (this.energyText)
			{
				this.energyText.SetPunchableText(str, true);
			}
			if (this.energyView)
			{
				this.energyView.SetEnergy(energy);
			}
		}

		// Token: 0x04001DEC RID: 7660
		public PlayerState playerState;

		// Token: 0x04001DED RID: 7661
		public TextMeshProUGUI nameText;

		// Token: 0x04001DEE RID: 7662
		public TextMeshProUGUI eloText;

		// Token: 0x04001DEF RID: 7663
		public FighterHpBar hpBar;

		// Token: 0x04001DF0 RID: 7664
		public UserAvatarView avatarView;

		// Token: 0x04001DF1 RID: 7665
		public TextMeshProUGUI energyText;

		// Token: 0x04001DF2 RID: 7666
		public EnergyView energyView;

		// Token: 0x04001DF3 RID: 7667
		public TextMeshProUGUI drawText;

		// Token: 0x04001DF4 RID: 7668
		public TextMeshProUGUI handText;

		// Token: 0x04001DF5 RID: 7669
		public TextMeshProUGUI discardText;

		// Token: 0x04001DF6 RID: 7670
		public DelayCounterText banishText;

		// Token: 0x04001DF7 RID: 7671
		public Transform toolcardFrom;

		// Token: 0x04001DF8 RID: 7672
		public Transform unknowCardFrom;

		// Token: 0x04001DF9 RID: 7673
		public DrawPileView drawPileView;

		// Token: 0x04001DFA RID: 7674
		public DiscardPileView discardPileView;

		// Token: 0x04001DFB RID: 7675
		public BanishPileView banishPileView;

		// Token: 0x04001DFC RID: 7676
		public PlayerStatusesView playerStatusesView;

		// Token: 0x04001DFD RID: 7677
		public EndturnButton endturnButton;

		// Token: 0x04001DFE RID: 7678
		public PlayerInput playerInput;

		// Token: 0x04001DFF RID: 7679
		public HandController handController;

		// Token: 0x04001E00 RID: 7680
		public SpriteDefaultAdditive energyHighlighter;

		// Token: 0x04001E01 RID: 7681
		public EnergyBurstView energyBurstView;

		// Token: 0x04001E02 RID: 7682
		public BattlePlayerInfo.UICustom customPVP;

		// Token: 0x04001E03 RID: 7683
		public BattlePlayerInfo.UICustom customPVE;

		// Token: 0x02000833 RID: 2099
		[Serializable]
		public class UICustom
		{
			// Token: 0x06005CE2 RID: 23778 RVA: 0x000AE954 File Offset: 0x000ACB54
			public void SetActive(bool isActive)
			{
				this.hpBar.SafeActive(isActive);
				this.txtElo.SafeActive(isActive);
				this.statusesView.SafeActive(isActive);
			}

			// Token: 0x04001E04 RID: 7684
			public FighterHpBar hpBar;

			// Token: 0x04001E05 RID: 7685
			public TextMeshProUGUI txtElo;

			// Token: 0x04001E06 RID: 7686
			public PlayerStatusesView statusesView;
		}
	}
}
