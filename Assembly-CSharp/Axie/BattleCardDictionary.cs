using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Origin.State;

namespace Axie
{
	// Token: 0x0200081A RID: 2074
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, true, "", false, new string[]
	{
		"Splash"
	})]
	public class BattleCardDictionary : UnitySingleton<BattleCardDictionary>
	{
		// Token: 0x06005C77 RID: 23671 RVA: 0x000ADB45 File Offset: 0x000ABD45
		public bool TryFind(string uniqueId, out BattleCardInfo cardInfo)
		{
			cardInfo = null;
			return uniqueId.IsOk() && this.uniqueMap.TryGetValue(uniqueId, out cardInfo) && cardInfo != null;
		}

		// Token: 0x06005C78 RID: 23672 RVA: 0x000ADB68 File Offset: 0x000ABD68
		public BattleCardInfo Find(string uniqueId)
		{
			if (string.IsNullOrEmpty(uniqueId))
			{
				return null;
			}
			if (this.uniqueMap.ContainsKey(uniqueId))
			{
				return this.uniqueMap[uniqueId];
			}
			return null;
		}

		// Token: 0x06005C79 RID: 23673 RVA: 0x000ADB90 File Offset: 0x000ABD90
		public BattleCardInfo Add(ChimeraAbility chimeraAbility, FighterState fighterState)
		{
			string abilityId = chimeraAbility.AbilityId;
			CardInfo cardInfo = CardInfoDictionary.Find(chimeraAbility.AbilityId);
			if (cardInfo == null)
			{
				Log.Error("Not found chimera card info: " + abilityId, null);
			}
			BattleCardInfo battleCardInfo = new BattleCardInfo();
			battleCardInfo.SetMaster(cardInfo);
			battleCardInfo.SetCard(null);
			battleCardInfo.SetFighter(fighterState);
			battleCardInfo.uniqueId = chimeraAbility.AbilityId;
			battleCardInfo.energy = ((cardInfo != null) ? cardInfo.energy : 0);
			battleCardInfo.attack = ((cardInfo != null) ? cardInfo.attack : 0);
			battleCardInfo.defense = ((cardInfo != null) ? cardInfo.defense : 0);
			battleCardInfo.healing = ((cardInfo != null) ? cardInfo.healing : 0);
			battleCardInfo.customs = new int[0];
			if (!this.uniqueMap.ContainsKey(abilityId))
			{
				this.uniqueMap.Add(abilityId, battleCardInfo);
			}
			else
			{
				this.uniqueMap[abilityId] = battleCardInfo;
			}
			return this.uniqueMap[abilityId];
		}

		// Token: 0x06005C7A RID: 23674 RVA: 0x000ADC78 File Offset: 0x000ABE78
		public BattleCardInfo Add(CardState cardState, FighterState fighterState)
		{
			string key = cardState.uniqueId.ToString();
			if (!this.uniqueMap.ContainsKey(key))
			{
				CardSource.TheAxiePart theAxiePartVariant = cardState.Info.Source.TheAxiePartVariant;
				CardInfo cardInfo = (theAxiePartVariant == null) ? CardInfoDictionary.Find(cardState.abilityId) : CardInfoDictionary.Find(cardState.abilityId, (int)theAxiePartVariant.PartStage);
				if (cardInfo == null)
				{
					Log.Error("Not found card info: " + cardState.abilityId, null);
				}
				BattleCardInfo battleCardInfo = new BattleCardInfo();
				battleCardInfo.SetMaster(cardInfo);
				battleCardInfo.SetCard(cardState);
				battleCardInfo.SetFighter(fighterState);
				this.uniqueMap.Add(key, battleCardInfo);
				return battleCardInfo;
			}
			return this.uniqueMap[key];
		}

		// Token: 0x04001D7F RID: 7551
		private readonly Dictionary<string, BattleCardInfo> uniqueMap = new Dictionary<string, BattleCardInfo>();
	}
}
