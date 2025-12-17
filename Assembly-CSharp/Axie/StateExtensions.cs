using System;
using Origin.State;

namespace Axie
{
	// Token: 0x0200071D RID: 1821
	public static class StateExtensions
	{
		// Token: 0x060057ED RID: 22509 RVA: 0x000991D8 File Offset: 0x000973D8
		public static CardVisualState visualState(this CardState self)
		{
			if (!self.playable)
			{
				return CardVisualState.Unplayable;
			}
			if (self.Disabled > 0U)
			{
				return CardVisualState.Disabled;
			}
			if (self.fighterState != null)
			{
				if (!self.fighterState.CanAttack)
				{
					return CardVisualState.Disabled;
				}
				if (self.fighterState.AttackDisabled > 0U && self.Info.AbilityType.AttackVariant != null)
				{
					return CardVisualState.Disabled;
				}
				if (self.fighterState.SkillDisabled > 0U && self.Info.AbilityType.SkillVariant != null)
				{
					return CardVisualState.Disabled;
				}
				if (self.fighterState.PowerDisabled > 0U && self.Info.AbilityType.PowerVariant != null)
				{
					return CardVisualState.Disabled;
				}
			}
			PlayerState playerState;
			if ((playerState = self.playerState) == null)
			{
				FighterState fighterState = self.fighterState;
				playerState = ((fighterState != null) ? fighterState.playerState : null);
			}
			PlayerState playerState2 = playerState;
			if (playerState2 == null)
			{
				return CardVisualState.Playable;
			}
			int num = playerState2.EnergyClient;
			if (BattleData.instance.liveMode == LiveMode.Replay || BattleData.instance.liveMode == LiveMode.LiveView)
			{
				num = (int)playerState2.Energy;
			}
			if (self.energy > num)
			{
				return CardVisualState.Unplayable;
			}
			if (self.energy < 0 && num == 0)
			{
				return CardVisualState.Unplayable;
			}
			return CardVisualState.Playable;
		}

		// Token: 0x060057EE RID: 22510 RVA: 0x000992DC File Offset: 0x000974DC
		public static AxieClass axieClass(this FighterState self)
		{
			switch (self.Info.CharacterClass.Tag)
			{
			case 0U:
				return AxieClass.Beast;
			case 1U:
				return AxieClass.Bug;
			case 2U:
				return AxieClass.Bird;
			case 3U:
				return AxieClass.Plant;
			case 4U:
				return AxieClass.Aquatic;
			case 5U:
				return AxieClass.Reptile;
			case 8U:
				return AxieClass.Mech;
			case 9U:
				return AxieClass.Dawn;
			case 10U:
				return AxieClass.Dusk;
			}
			return AxieClass.Beast;
		}
	}
}
