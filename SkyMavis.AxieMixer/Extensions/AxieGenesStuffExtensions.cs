using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace SkyMavis.AxieMixer.Extensions
{
	// Token: 0x0200003C RID: 60
	public static class AxieGenesStuffExtensions
	{
		// Token: 0x06000115 RID: 277 RVA: 0x00006338 File Offset: 0x00004538
		public static int GetAxieColorsVariant(this IAxieGenesStuff stuff, int primaryValue, int bodySkin, string bodyClass)
		{
			int num = -1;
			for (int i = 0; i < stuff.axieSkinColors.Count; i++)
			{
				AxieSkinColor axieSkinColor = stuff.axieSkinColors[i];
				if (axieSkinColor.skin == bodySkin && (axieSkinColor.@class == CharacterClass.none || string.Compare(axieSkinColor.@class.ToString(), bodyClass, true) == 0) && (axieSkinColor.colorValue == -1 || axieSkinColor.colorValue == primaryValue))
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000063B4 File Offset: 0x000045B4
		public static int GetAxieColorPartShift(this IAxieGenesStuff stuff, int variantIndex)
		{
			if (variantIndex < 0 || variantIndex >= stuff.axieSkinColors.Count)
			{
				return 0;
			}
			return stuff.axieSkinColors[variantIndex].partColorShift;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000063DC File Offset: 0x000045DC
		public static string GetBodySample(this IAxieGenesStuff stuff, int value, int skin, bool isMystic)
		{
			int num = -1;
			for (int i = 0; i < stuff.bodySamples.Count; i++)
			{
				AxieBodySample axieBodySample = stuff.bodySamples[i];
				if (axieBodySample.skin == skin && (axieBodySample.mysticValue == -1 || axieBodySample.mysticValue == ((isMystic > false) ? 1 : 0)) && (axieBodySample.bodyValue == -1 || axieBodySample.bodyValue == value))
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				num = 0;
			}
			return stuff.bodySamples[num].bodyName;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00006459 File Offset: 0x00004659
		public static string GetPartSample(this IAxieGenesStuff stuff, AxiePartType partType, AxiePartStructure partStructure)
		{
			return stuff.GetPartSampleCustom(partType.ToString(), partStructure, partStructure.stage, partStructure.skin);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000647C File Offset: 0x0000467C
		public static Dictionary<string, string> GetAdultCombo(this IAxieGenesStuff stuff, AxieBodyStructure bodyStructure)
		{
			int value = bodyStructure.body.FirstOrDefault<int>();
			int bodySkin = bodyStructure.bodySkin;
			bool flag;
			if (bodySkin == 0)
			{
				flag = bodyStructure.parts.Values.Any((AxiePartStructure x) => x.skin == 1);
			}
			else
			{
				flag = false;
			}
			bool isMystic = flag;
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"back",
					stuff.GetPartSample(AxiePartType.back, bodyStructure.parts[AxiePartType.back])
				},
				{
					"body",
					stuff.GetBodySample(value, bodySkin, isMystic)
				},
				{
					"ears",
					stuff.GetPartSample(AxiePartType.ears, bodyStructure.parts[AxiePartType.ears])
				},
				{
					"eyes",
					stuff.GetPartSample(AxiePartType.eyes, bodyStructure.parts[AxiePartType.eyes])
				},
				{
					"horn",
					stuff.GetPartSample(AxiePartType.horn, bodyStructure.parts[AxiePartType.horn])
				},
				{
					"mouth",
					stuff.GetPartSample(AxiePartType.mouth, bodyStructure.parts[AxiePartType.mouth])
				},
				{
					"tail",
					stuff.GetPartSample(AxiePartType.tail, bodyStructure.parts[AxiePartType.tail])
				},
				{
					"body-class",
					bodyStructure.@class.ToString()
				}
			};
			dictionary["ear"] = dictionary["ears"];
			return dictionary;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000065D4 File Offset: 0x000047D4
		public static AxieBodyStructure GetAxieBodyStructure512(this IAxieGenesStuff stuff, BigInteger genes)
		{
			BitExtractor bitExtractor = new BitExtractor(genes, 512);
			int val = bitExtractor.extract(5);
			bitExtractor.extract(45);
			int contribution = bitExtractor.extract(5);
			bitExtractor.extract(1);
			int bodySkin = bitExtractor.extract(9);
			int item = bitExtractor.extract(9);
			int item2 = bitExtractor.extract(9);
			int item3 = bitExtractor.extract(9);
			int item4 = bitExtractor.extract(6);
			int item5 = bitExtractor.extract(6);
			int item6 = bitExtractor.extract(6);
			int item7 = bitExtractor.extract(6);
			int item8 = bitExtractor.extract(6);
			int item9 = bitExtractor.extract(6);
			AxieBodyStructure axieBodyStructure = new AxieBodyStructure
			{
				@class = AxieGenesStuffExtensions.CharacterClassFromValue(val),
				body = new List<int>
				{
					item,
					item2,
					item3
				},
				bodySkin = bodySkin,
				contribution = contribution,
				primaryColors = new List<int>
				{
					item4,
					item5,
					item6
				},
				parts = new Dictionary<AxiePartType, AxiePartStructure>(),
				secondaryColors = new List<int>
				{
					item7,
					item8,
					item9
				}
			};
			for (int i = 0; i < 6; i++)
			{
				int reservation = bitExtractor.extract(12);
				int stage = bitExtractor.extract(3);
				int num = bitExtractor.extract(1);
				int skin = bitExtractor.extract(9);
				int val2 = bitExtractor.extract(5);
				int value = bitExtractor.extract(8);
				int val3 = bitExtractor.extract(5);
				int value2 = bitExtractor.extract(8);
				int val4 = bitExtractor.extract(5);
				int value3 = bitExtractor.extract(8);
				AxiePartType key = AxieGenesStuffExtensions.AXIE_PART_TYPES[i];
				AxiePartStructure axiePartStructure = new AxiePartStructure
				{
					stageCap = 2,
					stage = stage,
					reservation = reservation,
					skinInheritAbility = (num != 0),
					skin = skin,
					groups = new List<AxiePartGroupStructure>()
				};
				axiePartStructure.groups.Add(new AxiePartGroupStructure
				{
					@class = AxieGenesStuffExtensions.CharacterClassFromValue(val2),
					value = value
				});
				axiePartStructure.groups.Add(new AxiePartGroupStructure
				{
					@class = AxieGenesStuffExtensions.CharacterClassFromValue(val3),
					value = value2
				});
				axiePartStructure.groups.Add(new AxiePartGroupStructure
				{
					@class = AxieGenesStuffExtensions.CharacterClassFromValue(val4),
					value = value3
				});
				axieBodyStructure.parts.Add(key, axiePartStructure);
			}
			return axieBodyStructure;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00006840 File Offset: 0x00004A40
		private static CharacterClass CharacterClassFromValue(int val)
		{
			CharacterClass result = CharacterClass.none;
			switch (val)
			{
			case 0:
				result = CharacterClass.beast;
				break;
			case 1:
				result = CharacterClass.bug;
				break;
			case 2:
				result = CharacterClass.bird;
				break;
			case 3:
				result = CharacterClass.plant;
				break;
			case 4:
				result = CharacterClass.aquatic;
				break;
			case 5:
				result = CharacterClass.reptile;
				break;
			default:
				switch (val)
				{
				case 16:
					result = CharacterClass.mech;
					break;
				case 17:
					result = CharacterClass.dawn;
					break;
				case 18:
					result = CharacterClass.dusk;
					break;
				}
				break;
			}
			return result;
		}

		// Token: 0x040000E4 RID: 228
		private static List<AxiePartType> AXIE_PART_TYPES = new List<AxiePartType>
		{
			AxiePartType.eyes,
			AxiePartType.mouth,
			AxiePartType.ears,
			AxiePartType.horn,
			AxiePartType.back,
			AxiePartType.tail
		};
	}
}
