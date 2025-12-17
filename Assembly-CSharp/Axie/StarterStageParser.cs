using System;
using System.Linq;

namespace Axie
{
	// Token: 0x0200116F RID: 4463
	public static class StarterStageParser
	{
		// Token: 0x06008610 RID: 34320 RVA: 0x00136694 File Offset: 0x00134894
		public static StarterStageData Parse(string genes512)
		{
			GeneBitPosition geneBitPosition = HttpConstants.Current.geneBitPosition;
			BitReader bitReader = new BitReader(genes512, 512);
			StarterStageData starterStageData = new StarterStageData();
			starterStageData.bodyStage = bitReader.GetInt(geneBitPosition.bodyStage.index, geneBitPosition.bodyStage.length);
			foreach (PartType key in Enum.GetValues(typeof(PartType)).Cast<PartType>())
			{
				GeneBitPosition.Position position;
				if (geneBitPosition.partLevels.TryGetValue(key, out position))
				{
					starterStageData.partStages[key] = bitReader.GetInt(position.index, position.length);
				}
			}
			return starterStageData;
		}
	}
}
