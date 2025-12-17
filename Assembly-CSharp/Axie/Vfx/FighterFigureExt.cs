using System;
using System.Collections;
using Core;
using Origin.State;
using UnityEngine;

namespace Axie.Vfx
{
	// Token: 0x0200138A RID: 5002
	public static class FighterFigureExt
	{
		// Token: 0x06009078 RID: 36984 RVA: 0x0015A849 File Offset: 0x00158A49
		public static void StartMorphing(this FighterFigure fighter, FighterState state)
		{
			fighter.StartCoroutine(FighterFigureExt._PlayMorphSpine(fighter, state));
			fighter.StartCoroutine(FighterFigureExt._PlayMorphVFX(fighter, state));
		}

		// Token: 0x06009079 RID: 36985 RVA: 0x0015A867 File Offset: 0x00158A67
		private static IEnumerator _PlayMorphVFX(FighterFigure fighter, FighterState state)
		{
			MetamorphConfig config = HttpConstants.Current.metamorph;
			if (!config.battleVFXEnable)
			{
				yield break;
			}
			fighter.fighterEffect.PlayBuff(config.battleVFXAuraBurstId, null);
			yield return new WaitForSecondsRealtime(config.battleVFXAuraLoopDelay);
			fighter.fighterEffect.PlayBuff(config.battleVFXAuraLoopId, null);
			yield break;
		}

		// Token: 0x0600907A RID: 36986 RVA: 0x0015A876 File Offset: 0x00158A76
		private static IEnumerator _PlayMorphSpine(FighterFigure fighter, FighterState state)
		{
			MetamorphConfig metamorph = HttpConstants.Current.metamorph;
			if (!metamorph.battleMorphGeneEnable)
			{
				yield break;
			}
			yield return new WaitForSecondsRealtime(metamorph.battleMorphGeneDelay);
			FighterFigureExt.ChangeAxieSpine(fighter, state);
			yield break;
		}

		// Token: 0x0600907B RID: 36987 RVA: 0x0015A88C File Offset: 0x00158A8C
		public static void StartHauntedMorph(this FighterFigure fighter, FighterState state)
		{
			if (HttpConstants.Current.haunted.battleVFXEnable)
			{
				fighter.StartCoroutine(FighterFigureExt._PlayHauntedSpine(fighter, state));
				fighter.StartCoroutine(FighterFigureExt._PlayHauntedVFX(fighter, state));
			}
		}

		// Token: 0x0600907C RID: 36988 RVA: 0x0015A8BB File Offset: 0x00158ABB
		private static IEnumerator _PlayHauntedVFX(FighterFigure fighter, FighterState state)
		{
			HauntedConfig config = HttpConstants.Current.haunted;
			yield return new WaitForSecondsRealtime(config.battleChangeGeneralDelay);
			fighter.fighterEffect.PlayBuff(config.battleVFXHauntedId, null);
			yield return null;
			yield break;
		}

		// Token: 0x0600907D RID: 36989 RVA: 0x0015A8CA File Offset: 0x00158ACA
		private static IEnumerator _PlayHauntedSpine(FighterFigure fighter, FighterState state)
		{
			HauntedConfig config = HttpConstants.Current.haunted;
			yield return new WaitForSecondsRealtime(config.battleChangeGeneralDelay);
			yield return new WaitForSecondsRealtime(config.battleChangeGeneDelay);
			FighterFigureExt.ChangeAxieSpine(fighter, state);
			yield break;
		}

		// Token: 0x0600907E RID: 36990 RVA: 0x0015A8E0 File Offset: 0x00158AE0
		private static void ChangeAxieSpine(FighterFigure fighter, FighterState state)
		{
			string id = state.Info.Id;
			ValueTuple<AxieType, long, string> valueTuple = id.UnpackId();
			AxieType item = valueTuple.Item1;
			long item2 = valueTuple.Item2;
			UserAxieAccessoryData userAxieAccessoryData = Locators.DataSystem.Get<UserAxieAccessoryData>(null);
			AxieAccessory axieAccessory = HttpConstants.Current.accessory.showAtBattleGround ? userAxieAccessoryData.Get(item2, item) : new AxieAccessory();
			Locator<Axie2dSpineGenerator>.Instance.RenderAxieAsync(fighter.figure.spine, id, state.Info.GenesMetamorph, (axieAccessory != null) ? axieAccessory.Meta : null, null, false, "", true);
		}
	}
}
