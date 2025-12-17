using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000260 RID: 608
	public sealed class ChimeraAbility : IEnumState, IState
	{
		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x0003D430 File Offset: 0x0003B630
		[JsonIgnore]
		public string AbilityId
		{
			get
			{
				Type type = this.Variant.GetType();
				PropertyInfo property = this.Variant.GetType().GetProperty("F0");
				object arg = (property != null) ? property.GetValue(this.Variant) : null;
				return string.Format("{0}-{1:D2}", ChimeraAbility.SnakeCase(type.Name, '-'), arg).ToLower();
			}
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x0003D490 File Offset: 0x0003B690
		public static string SnakeCase(string s, char separator = '_')
		{
			if (string.IsNullOrEmpty(s))
			{
				return s;
			}
			StringBuilder stringBuilder = new StringBuilder();
			ChimeraAbility.SnakeCaseState snakeCaseState = ChimeraAbility.SnakeCaseState.Start;
			for (int i = 0; i < s.Length; i++)
			{
				if (s[i] == ' ')
				{
					if (snakeCaseState != ChimeraAbility.SnakeCaseState.Start)
					{
						snakeCaseState = ChimeraAbility.SnakeCaseState.NewWord;
					}
				}
				else if (char.IsUpper(s[i]) || char.IsNumber(s[i]))
				{
					switch (snakeCaseState)
					{
					case ChimeraAbility.SnakeCaseState.Lower:
					case ChimeraAbility.SnakeCaseState.NewWord:
						stringBuilder.Append(separator);
						break;
					case ChimeraAbility.SnakeCaseState.Upper:
					{
						bool flag = i + 1 < s.Length;
						if (i > 0 && flag)
						{
							char c = s[i + 1];
							if (!char.IsUpper(c) && c != separator)
							{
								stringBuilder.Append(separator);
							}
						}
						break;
					}
					}
					char value = char.ToLower(s[i], CultureInfo.InvariantCulture);
					stringBuilder.Append(value);
					snakeCaseState = ChimeraAbility.SnakeCaseState.Upper;
				}
				else if (s[i] == separator)
				{
					stringBuilder.Append(separator);
					snakeCaseState = ChimeraAbility.SnakeCaseState.Start;
				}
				else
				{
					if (snakeCaseState == ChimeraAbility.SnakeCaseState.NewWord)
					{
						stringBuilder.Append(separator);
					}
					stringBuilder.Append(s[i]);
					snakeCaseState = ChimeraAbility.SnakeCaseState.Lower;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060018A7 RID: 6311 RVA: 0x0003D5A7 File Offset: 0x0003B7A7
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060018A8 RID: 6312 RVA: 0x0003D5AF File Offset: 0x0003B7AF
		// (set) Token: 0x060018A9 RID: 6313 RVA: 0x0003D5B7 File Offset: 0x0003B7B7
		public uint Tag { get; set; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060018AA RID: 6314 RVA: 0x0003D5C0 File Offset: 0x0003B7C0
		// (set) Token: 0x060018AB RID: 6315 RVA: 0x0003D5C8 File Offset: 0x0003B7C8
		public IState Variant { get; set; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x0003D5D1 File Offset: 0x0003B7D1
		[JsonIgnore]
		public ChimeraAbility.Slime SlimeVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.Slime;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060018AD RID: 6317 RVA: 0x0003D5DE File Offset: 0x0003B7DE
		[JsonIgnore]
		public ChimeraAbility.GrayWolf GrayWolfVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.GrayWolf;
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x0003D5EB File Offset: 0x0003B7EB
		[JsonIgnore]
		public ChimeraAbility.Treant TreantVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.Treant;
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x0003D5F8 File Offset: 0x0003B7F8
		[JsonIgnore]
		public ChimeraAbility.FloweringTreant FloweringTreantVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.FloweringTreant;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x0003D605 File Offset: 0x0003B805
		[JsonIgnore]
		public ChimeraAbility.AlphaWolf AlphaWolfVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.AlphaWolf;
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x060018B1 RID: 6321 RVA: 0x0003D612 File Offset: 0x0003B812
		[JsonIgnore]
		public ChimeraAbility.Werewolf WerewolfVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.Werewolf;
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x060018B2 RID: 6322 RVA: 0x0003D61F File Offset: 0x0003B81F
		[JsonIgnore]
		public ChimeraAbility.TreantFighter TreantFighterVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.TreantFighter;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x0003D62C File Offset: 0x0003B82C
		[JsonIgnore]
		public ChimeraAbility.DryadFighter DryadFighterVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.DryadFighter;
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x0003D639 File Offset: 0x0003B839
		[JsonIgnore]
		public ChimeraAbility.DryadRanger DryadRangerVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.DryadRanger;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x0003D646 File Offset: 0x0003B846
		[JsonIgnore]
		public ChimeraAbility.DryadMage DryadMageVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.DryadMage;
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x060018B6 RID: 6326 RVA: 0x0003D653 File Offset: 0x0003B853
		[JsonIgnore]
		public ChimeraAbility.ForestSlimeFlower ForestSlimeFlowerVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.ForestSlimeFlower;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x0003D660 File Offset: 0x0003B860
		[JsonIgnore]
		public ChimeraAbility.ForestSlimeFighter ForestSlimeFighterVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.ForestSlimeFighter;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x0003D66D File Offset: 0x0003B86D
		[JsonIgnore]
		public ChimeraAbility.AquaSlimeSup AquaSlimeSupVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.AquaSlimeSup;
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x0003D67A File Offset: 0x0003B87A
		[JsonIgnore]
		public ChimeraAbility.AquaSlimeAtk AquaSlimeAtkVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.AquaSlimeAtk;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x0003D687 File Offset: 0x0003B887
		[JsonIgnore]
		public ChimeraAbility.AquaSlimeDef AquaSlimeDefVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.AquaSlimeDef;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x0003D694 File Offset: 0x0003B894
		[JsonIgnore]
		public ChimeraAbility.AquaSlimeBoss AquaSlimeBossVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.AquaSlimeBoss;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x0003D6A1 File Offset: 0x0003B8A1
		[JsonIgnore]
		public ChimeraAbility.AquaAlphaWolf AquaAlphaWolfVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.AquaAlphaWolf;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x0003D6AE File Offset: 0x0003B8AE
		[JsonIgnore]
		public ChimeraAbility.DaddyBear DaddyBearVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.DaddyBear;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x0003D6BB File Offset: 0x0003B8BB
		[JsonIgnore]
		public ChimeraAbility.MommyBear MommyBearVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.MommyBear;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x0003D6C8 File Offset: 0x0003B8C8
		[JsonIgnore]
		public ChimeraAbility.Shilin ShilinVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.Shilin;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x0003D6D5 File Offset: 0x0003B8D5
		[JsonIgnore]
		public ChimeraAbility.Machito MachitoVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.Machito;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x0003D6E2 File Offset: 0x0003B8E2
		[JsonIgnore]
		public ChimeraAbility.AquaWolf AquaWolfVariant
		{
			get
			{
				return this.Variant as ChimeraAbility.AquaWolf;
			}
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x0003D6EF File Offset: 0x0003B8EF
		public ChimeraAbility(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x0003D6FC File Offset: 0x0003B8FC
		public ChimeraAbility(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new ChimeraAbility.Slime(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new ChimeraAbility.GrayWolf(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new ChimeraAbility.Treant(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new ChimeraAbility.FloweringTreant(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new ChimeraAbility.AlphaWolf(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new ChimeraAbility.Werewolf(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new ChimeraAbility.TreantFighter(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new ChimeraAbility.DryadFighter(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new ChimeraAbility.DryadRanger(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new ChimeraAbility.DryadMage(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new ChimeraAbility.ForestSlimeFlower(this.Path.GetNested(10U));
				return;
			case 11U:
				this.Variant = new ChimeraAbility.ForestSlimeFighter(this.Path.GetNested(11U));
				return;
			case 12U:
				this.Variant = new ChimeraAbility.AquaSlimeSup(this.Path.GetNested(12U));
				return;
			case 13U:
				this.Variant = new ChimeraAbility.AquaSlimeAtk(this.Path.GetNested(13U));
				return;
			case 14U:
				this.Variant = new ChimeraAbility.AquaSlimeDef(this.Path.GetNested(14U));
				return;
			case 15U:
				this.Variant = new ChimeraAbility.AquaSlimeBoss(this.Path.GetNested(15U));
				return;
			case 16U:
				this.Variant = new ChimeraAbility.AquaAlphaWolf(this.Path.GetNested(16U));
				return;
			case 17U:
				this.Variant = new ChimeraAbility.DaddyBear(this.Path.GetNested(17U));
				return;
			case 18U:
				this.Variant = new ChimeraAbility.MommyBear(this.Path.GetNested(18U));
				return;
			case 19U:
				this.Variant = new ChimeraAbility.Shilin(this.Path.GetNested(19U));
				return;
			case 20U:
				this.Variant = new ChimeraAbility.Machito(this.Path.GetNested(20U));
				return;
			case 21U:
				this.Variant = new ChimeraAbility.AquaWolf(this.Path.GetNested(21U));
				return;
			default:
				this.Variant = new ChimeraAbility.Slime(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x0003D9BD File Offset: 0x0003BBBD
		public static ChimeraAbility NewSlime(Path path = null)
		{
			return new ChimeraAbility(path, 0U);
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x0003D9C6 File Offset: 0x0003BBC6
		public static ChimeraAbility NewGrayWolf(Path path = null)
		{
			return new ChimeraAbility(path, 1U);
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x0003D9CF File Offset: 0x0003BBCF
		public static ChimeraAbility NewTreant(Path path = null)
		{
			return new ChimeraAbility(path, 2U);
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x0003D9D8 File Offset: 0x0003BBD8
		public static ChimeraAbility NewFloweringTreant(Path path = null)
		{
			return new ChimeraAbility(path, 3U);
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x0003D9E1 File Offset: 0x0003BBE1
		public static ChimeraAbility NewAlphaWolf(Path path = null)
		{
			return new ChimeraAbility(path, 4U);
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x0003D9EA File Offset: 0x0003BBEA
		public static ChimeraAbility NewWerewolf(Path path = null)
		{
			return new ChimeraAbility(path, 5U);
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x0003D9F3 File Offset: 0x0003BBF3
		public static ChimeraAbility NewTreantFighter(Path path = null)
		{
			return new ChimeraAbility(path, 6U);
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x0003D9FC File Offset: 0x0003BBFC
		public static ChimeraAbility NewDryadFighter(Path path = null)
		{
			return new ChimeraAbility(path, 7U);
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x0003DA05 File Offset: 0x0003BC05
		public static ChimeraAbility NewDryadRanger(Path path = null)
		{
			return new ChimeraAbility(path, 8U);
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x0003DA0E File Offset: 0x0003BC0E
		public static ChimeraAbility NewDryadMage(Path path = null)
		{
			return new ChimeraAbility(path, 9U);
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x0003DA18 File Offset: 0x0003BC18
		public static ChimeraAbility NewForestSlimeFlower(Path path = null)
		{
			return new ChimeraAbility(path, 10U);
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x0003DA22 File Offset: 0x0003BC22
		public static ChimeraAbility NewForestSlimeFighter(Path path = null)
		{
			return new ChimeraAbility(path, 11U);
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x0003DA2C File Offset: 0x0003BC2C
		public static ChimeraAbility NewAquaSlimeSup(Path path = null)
		{
			return new ChimeraAbility(path, 12U);
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x0003DA36 File Offset: 0x0003BC36
		public static ChimeraAbility NewAquaSlimeAtk(Path path = null)
		{
			return new ChimeraAbility(path, 13U);
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x0003DA40 File Offset: 0x0003BC40
		public static ChimeraAbility NewAquaSlimeDef(Path path = null)
		{
			return new ChimeraAbility(path, 14U);
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x0003DA4A File Offset: 0x0003BC4A
		public static ChimeraAbility NewAquaSlimeBoss(Path path = null)
		{
			return new ChimeraAbility(path, 15U);
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x0003DA54 File Offset: 0x0003BC54
		public static ChimeraAbility NewAquaAlphaWolf(Path path = null)
		{
			return new ChimeraAbility(path, 16U);
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x0003DA5E File Offset: 0x0003BC5E
		public static ChimeraAbility NewDaddyBear(Path path = null)
		{
			return new ChimeraAbility(path, 17U);
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x0003DA68 File Offset: 0x0003BC68
		public static ChimeraAbility NewMommyBear(Path path = null)
		{
			return new ChimeraAbility(path, 18U);
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x0003DA72 File Offset: 0x0003BC72
		public static ChimeraAbility NewShilin(Path path = null)
		{
			return new ChimeraAbility(path, 19U);
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x0003DA7C File Offset: 0x0003BC7C
		public static ChimeraAbility NewMachito(Path path = null)
		{
			return new ChimeraAbility(path, 20U);
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x0003DA86 File Offset: 0x0003BC86
		public static ChimeraAbility NewAquaWolf(Path path = null)
		{
			return new ChimeraAbility(path, 21U);
		}

		// Token: 0x14000175 RID: 373
		// (add) Token: 0x060018DA RID: 6362 RVA: 0x0003DA90 File Offset: 0x0003BC90
		// (remove) Token: 0x060018DB RID: 6363 RVA: 0x0003DAC4 File Offset: 0x0003BCC4
		public static event EventHandler<VariantUpdateEventArgs<ChimeraAbility>> OnUpdate;

		// Token: 0x060018DC RID: 6364 RVA: 0x0003DAF7 File Offset: 0x0003BCF7
		public static void ClearUpdateHandlers()
		{
			ChimeraAbility.OnUpdate = null;
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x0003DAFF File Offset: 0x0003BCFF
		public static ChimeraAbility Deserialize(IReader reader, Path path = null)
		{
			ChimeraAbility chimeraAbility = new ChimeraAbility(path);
			chimeraAbility.Replace(reader, false);
			return chimeraAbility;
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x0003DB10 File Offset: 0x0003BD10
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Sized);
			case 6U:
				return new WireType?(WireType.Sized);
			case 7U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 11U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			case 13U:
				return new WireType?(WireType.Sized);
			case 14U:
				return new WireType?(WireType.Sized);
			case 15U:
				return new WireType?(WireType.Sized);
			case 16U:
				return new WireType?(WireType.Sized);
			case 17U:
				return new WireType?(WireType.Sized);
			case 18U:
				return new WireType?(WireType.Sized);
			case 19U:
				return new WireType?(WireType.Sized);
			case 20U:
				return new WireType?(WireType.Sized);
			case 21U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x0003DC23 File Offset: 0x0003BE23
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x0003DC38 File Offset: 0x0003BE38
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, ChimeraAbility.Slime.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, ChimeraAbility.GrayWolf.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, ChimeraAbility.Treant.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, ChimeraAbility.FloweringTreant.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, ChimeraAbility.AlphaWolf.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, ChimeraAbility.Werewolf.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, ChimeraAbility.TreantFighter.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, ChimeraAbility.DryadFighter.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, ChimeraAbility.DryadRanger.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, ChimeraAbility.DryadMage.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, ChimeraAbility.ForestSlimeFlower.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 11U:
				this.UpdateAndNotify(11U, ChimeraAbility.ForestSlimeFighter.Deserialize(reader, this.Path.GetNested(11U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, ChimeraAbility.AquaSlimeSup.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			case 13U:
				this.UpdateAndNotify(13U, ChimeraAbility.AquaSlimeAtk.Deserialize(reader, this.Path.GetNested(13U)), shouldNotify);
				return;
			case 14U:
				this.UpdateAndNotify(14U, ChimeraAbility.AquaSlimeDef.Deserialize(reader, this.Path.GetNested(14U)), shouldNotify);
				return;
			case 15U:
				this.UpdateAndNotify(15U, ChimeraAbility.AquaSlimeBoss.Deserialize(reader, this.Path.GetNested(15U)), shouldNotify);
				return;
			case 16U:
				this.UpdateAndNotify(16U, ChimeraAbility.AquaAlphaWolf.Deserialize(reader, this.Path.GetNested(16U)), shouldNotify);
				return;
			case 17U:
				this.UpdateAndNotify(17U, ChimeraAbility.DaddyBear.Deserialize(reader, this.Path.GetNested(17U)), shouldNotify);
				return;
			case 18U:
				this.UpdateAndNotify(18U, ChimeraAbility.MommyBear.Deserialize(reader, this.Path.GetNested(18U)), shouldNotify);
				return;
			case 19U:
				this.UpdateAndNotify(19U, ChimeraAbility.Shilin.Deserialize(reader, this.Path.GetNested(19U)), shouldNotify);
				return;
			case 20U:
				this.UpdateAndNotify(20U, ChimeraAbility.Machito.Deserialize(reader, this.Path.GetNested(20U)), shouldNotify);
				return;
			case 21U:
				this.UpdateAndNotify(21U, ChimeraAbility.AquaWolf.Deserialize(reader, this.Path.GetNested(21U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x0003DF30 File Offset: 0x0003C130
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<ChimeraAbility> e = new VariantUpdateEventArgs<ChimeraAbility>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<ChimeraAbility>> onUpdate = ChimeraAbility.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04000B3A RID: 2874
		public const uint SlimeTag = 0U;

		// Token: 0x04000B3B RID: 2875
		public const uint GrayWolfTag = 1U;

		// Token: 0x04000B3C RID: 2876
		public const uint TreantTag = 2U;

		// Token: 0x04000B3D RID: 2877
		public const uint FloweringTreantTag = 3U;

		// Token: 0x04000B3E RID: 2878
		public const uint AlphaWolfTag = 4U;

		// Token: 0x04000B3F RID: 2879
		public const uint WerewolfTag = 5U;

		// Token: 0x04000B40 RID: 2880
		public const uint TreantFighterTag = 6U;

		// Token: 0x04000B41 RID: 2881
		public const uint DryadFighterTag = 7U;

		// Token: 0x04000B42 RID: 2882
		public const uint DryadRangerTag = 8U;

		// Token: 0x04000B43 RID: 2883
		public const uint DryadMageTag = 9U;

		// Token: 0x04000B44 RID: 2884
		public const uint ForestSlimeFlowerTag = 10U;

		// Token: 0x04000B45 RID: 2885
		public const uint ForestSlimeFighterTag = 11U;

		// Token: 0x04000B46 RID: 2886
		public const uint AquaSlimeSupTag = 12U;

		// Token: 0x04000B47 RID: 2887
		public const uint AquaSlimeAtkTag = 13U;

		// Token: 0x04000B48 RID: 2888
		public const uint AquaSlimeDefTag = 14U;

		// Token: 0x04000B49 RID: 2889
		public const uint AquaSlimeBossTag = 15U;

		// Token: 0x04000B4A RID: 2890
		public const uint AquaAlphaWolfTag = 16U;

		// Token: 0x04000B4B RID: 2891
		public const uint DaddyBearTag = 17U;

		// Token: 0x04000B4C RID: 2892
		public const uint MommyBearTag = 18U;

		// Token: 0x04000B4D RID: 2893
		public const uint ShilinTag = 19U;

		// Token: 0x04000B4E RID: 2894
		public const uint MachitoTag = 20U;

		// Token: 0x04000B4F RID: 2895
		public const uint AquaWolfTag = 21U;

		// Token: 0x02000261 RID: 609
		private enum SnakeCaseState
		{
			// Token: 0x04000B55 RID: 2901
			Start,
			// Token: 0x04000B56 RID: 2902
			Lower,
			// Token: 0x04000B57 RID: 2903
			Upper,
			// Token: 0x04000B58 RID: 2904
			NewWord
		}

		// Token: 0x02000262 RID: 610
		public sealed class Slime : IState
		{
			// Token: 0x170006B9 RID: 1721
			// (get) Token: 0x060018E5 RID: 6373 RVA: 0x0003DF75 File Offset: 0x0003C175
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006BA RID: 1722
			// (get) Token: 0x060018E6 RID: 6374 RVA: 0x0003DF7D File Offset: 0x0003C17D
			// (set) Token: 0x060018E7 RID: 6375 RVA: 0x0003DF85 File Offset: 0x0003C185
			public byte F0 { get; set; }

			// Token: 0x060018E8 RID: 6376 RVA: 0x0003DF8E File Offset: 0x0003C18E
			internal Slime(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000176 RID: 374
			// (add) Token: 0x060018E9 RID: 6377 RVA: 0x0003DFA8 File Offset: 0x0003C1A8
			// (remove) Token: 0x060018EA RID: 6378 RVA: 0x0003DFDC File Offset: 0x0003C1DC
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.Slime>> OnF0Update;

			// Token: 0x060018EB RID: 6379 RVA: 0x0003E00F File Offset: 0x0003C20F
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.Slime.OnF0Update = null;
			}

			// Token: 0x060018EC RID: 6380 RVA: 0x0003E00F File Offset: 0x0003C20F
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.Slime.OnF0Update = null;
			}

			// Token: 0x060018ED RID: 6381 RVA: 0x0003E017 File Offset: 0x0003C217
			internal static ChimeraAbility.Slime Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.Slime slime = new ChimeraAbility.Slime(path);
				slime.Replace(reader, false);
				return slime;
			}

			// Token: 0x060018EE RID: 6382 RVA: 0x0003E028 File Offset: 0x0003C228
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x060018EF RID: 6383 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060018F0 RID: 6384 RVA: 0x0003E048 File Offset: 0x0003C248
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.Slime.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060018F1 RID: 6385 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060018F2 RID: 6386 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060018F3 RID: 6387 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060018F4 RID: 6388 RVA: 0x0003E078 File Offset: 0x0003C278
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.Slime>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.Slime> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.Slime>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000263 RID: 611
		public sealed class GrayWolf : IState
		{
			// Token: 0x170006BB RID: 1723
			// (get) Token: 0x060018F5 RID: 6389 RVA: 0x0003E0A1 File Offset: 0x0003C2A1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006BC RID: 1724
			// (get) Token: 0x060018F6 RID: 6390 RVA: 0x0003E0A9 File Offset: 0x0003C2A9
			// (set) Token: 0x060018F7 RID: 6391 RVA: 0x0003E0B1 File Offset: 0x0003C2B1
			public byte F0 { get; set; }

			// Token: 0x060018F8 RID: 6392 RVA: 0x0003E0BA File Offset: 0x0003C2BA
			internal GrayWolf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000177 RID: 375
			// (add) Token: 0x060018F9 RID: 6393 RVA: 0x0003E0D4 File Offset: 0x0003C2D4
			// (remove) Token: 0x060018FA RID: 6394 RVA: 0x0003E108 File Offset: 0x0003C308
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.GrayWolf>> OnF0Update;

			// Token: 0x060018FB RID: 6395 RVA: 0x0003E13B File Offset: 0x0003C33B
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.GrayWolf.OnF0Update = null;
			}

			// Token: 0x060018FC RID: 6396 RVA: 0x0003E13B File Offset: 0x0003C33B
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.GrayWolf.OnF0Update = null;
			}

			// Token: 0x060018FD RID: 6397 RVA: 0x0003E143 File Offset: 0x0003C343
			internal static ChimeraAbility.GrayWolf Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.GrayWolf grayWolf = new ChimeraAbility.GrayWolf(path);
				grayWolf.Replace(reader, false);
				return grayWolf;
			}

			// Token: 0x060018FE RID: 6398 RVA: 0x0003E154 File Offset: 0x0003C354
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x060018FF RID: 6399 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001900 RID: 6400 RVA: 0x0003E174 File Offset: 0x0003C374
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.GrayWolf.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001901 RID: 6401 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001902 RID: 6402 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001903 RID: 6403 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001904 RID: 6404 RVA: 0x0003E1A4 File Offset: 0x0003C3A4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.GrayWolf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.GrayWolf> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.GrayWolf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000264 RID: 612
		public sealed class Treant : IState
		{
			// Token: 0x170006BD RID: 1725
			// (get) Token: 0x06001905 RID: 6405 RVA: 0x0003E1CD File Offset: 0x0003C3CD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006BE RID: 1726
			// (get) Token: 0x06001906 RID: 6406 RVA: 0x0003E1D5 File Offset: 0x0003C3D5
			// (set) Token: 0x06001907 RID: 6407 RVA: 0x0003E1DD File Offset: 0x0003C3DD
			public byte F0 { get; set; }

			// Token: 0x06001908 RID: 6408 RVA: 0x0003E1E6 File Offset: 0x0003C3E6
			internal Treant(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000178 RID: 376
			// (add) Token: 0x06001909 RID: 6409 RVA: 0x0003E200 File Offset: 0x0003C400
			// (remove) Token: 0x0600190A RID: 6410 RVA: 0x0003E234 File Offset: 0x0003C434
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.Treant>> OnF0Update;

			// Token: 0x0600190B RID: 6411 RVA: 0x0003E267 File Offset: 0x0003C467
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.Treant.OnF0Update = null;
			}

			// Token: 0x0600190C RID: 6412 RVA: 0x0003E267 File Offset: 0x0003C467
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.Treant.OnF0Update = null;
			}

			// Token: 0x0600190D RID: 6413 RVA: 0x0003E26F File Offset: 0x0003C46F
			internal static ChimeraAbility.Treant Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.Treant treant = new ChimeraAbility.Treant(path);
				treant.Replace(reader, false);
				return treant;
			}

			// Token: 0x0600190E RID: 6414 RVA: 0x0003E280 File Offset: 0x0003C480
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x0600190F RID: 6415 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001910 RID: 6416 RVA: 0x0003E2A0 File Offset: 0x0003C4A0
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.Treant.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001911 RID: 6417 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001912 RID: 6418 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001913 RID: 6419 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001914 RID: 6420 RVA: 0x0003E2D0 File Offset: 0x0003C4D0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.Treant>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.Treant> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.Treant>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000265 RID: 613
		public sealed class FloweringTreant : IState
		{
			// Token: 0x170006BF RID: 1727
			// (get) Token: 0x06001915 RID: 6421 RVA: 0x0003E2F9 File Offset: 0x0003C4F9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006C0 RID: 1728
			// (get) Token: 0x06001916 RID: 6422 RVA: 0x0003E301 File Offset: 0x0003C501
			// (set) Token: 0x06001917 RID: 6423 RVA: 0x0003E309 File Offset: 0x0003C509
			public byte F0 { get; set; }

			// Token: 0x06001918 RID: 6424 RVA: 0x0003E312 File Offset: 0x0003C512
			internal FloweringTreant(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000179 RID: 377
			// (add) Token: 0x06001919 RID: 6425 RVA: 0x0003E32C File Offset: 0x0003C52C
			// (remove) Token: 0x0600191A RID: 6426 RVA: 0x0003E360 File Offset: 0x0003C560
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.FloweringTreant>> OnF0Update;

			// Token: 0x0600191B RID: 6427 RVA: 0x0003E393 File Offset: 0x0003C593
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.FloweringTreant.OnF0Update = null;
			}

			// Token: 0x0600191C RID: 6428 RVA: 0x0003E393 File Offset: 0x0003C593
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.FloweringTreant.OnF0Update = null;
			}

			// Token: 0x0600191D RID: 6429 RVA: 0x0003E39B File Offset: 0x0003C59B
			internal static ChimeraAbility.FloweringTreant Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.FloweringTreant floweringTreant = new ChimeraAbility.FloweringTreant(path);
				floweringTreant.Replace(reader, false);
				return floweringTreant;
			}

			// Token: 0x0600191E RID: 6430 RVA: 0x0003E3AC File Offset: 0x0003C5AC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x0600191F RID: 6431 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001920 RID: 6432 RVA: 0x0003E3CC File Offset: 0x0003C5CC
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.FloweringTreant.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001921 RID: 6433 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001922 RID: 6434 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001923 RID: 6435 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001924 RID: 6436 RVA: 0x0003E3FC File Offset: 0x0003C5FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.FloweringTreant>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.FloweringTreant> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.FloweringTreant>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000266 RID: 614
		public sealed class AlphaWolf : IState
		{
			// Token: 0x170006C1 RID: 1729
			// (get) Token: 0x06001925 RID: 6437 RVA: 0x0003E425 File Offset: 0x0003C625
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006C2 RID: 1730
			// (get) Token: 0x06001926 RID: 6438 RVA: 0x0003E42D File Offset: 0x0003C62D
			// (set) Token: 0x06001927 RID: 6439 RVA: 0x0003E435 File Offset: 0x0003C635
			public byte F0 { get; set; }

			// Token: 0x06001928 RID: 6440 RVA: 0x0003E43E File Offset: 0x0003C63E
			internal AlphaWolf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400017A RID: 378
			// (add) Token: 0x06001929 RID: 6441 RVA: 0x0003E458 File Offset: 0x0003C658
			// (remove) Token: 0x0600192A RID: 6442 RVA: 0x0003E48C File Offset: 0x0003C68C
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.AlphaWolf>> OnF0Update;

			// Token: 0x0600192B RID: 6443 RVA: 0x0003E4BF File Offset: 0x0003C6BF
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.AlphaWolf.OnF0Update = null;
			}

			// Token: 0x0600192C RID: 6444 RVA: 0x0003E4BF File Offset: 0x0003C6BF
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.AlphaWolf.OnF0Update = null;
			}

			// Token: 0x0600192D RID: 6445 RVA: 0x0003E4C7 File Offset: 0x0003C6C7
			internal static ChimeraAbility.AlphaWolf Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.AlphaWolf alphaWolf = new ChimeraAbility.AlphaWolf(path);
				alphaWolf.Replace(reader, false);
				return alphaWolf;
			}

			// Token: 0x0600192E RID: 6446 RVA: 0x0003E4D8 File Offset: 0x0003C6D8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x0600192F RID: 6447 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001930 RID: 6448 RVA: 0x0003E4F8 File Offset: 0x0003C6F8
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.AlphaWolf.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001931 RID: 6449 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001932 RID: 6450 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001933 RID: 6451 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001934 RID: 6452 RVA: 0x0003E528 File Offset: 0x0003C728
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.AlphaWolf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.AlphaWolf> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.AlphaWolf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000267 RID: 615
		public sealed class Werewolf : IState
		{
			// Token: 0x170006C3 RID: 1731
			// (get) Token: 0x06001935 RID: 6453 RVA: 0x0003E551 File Offset: 0x0003C751
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006C4 RID: 1732
			// (get) Token: 0x06001936 RID: 6454 RVA: 0x0003E559 File Offset: 0x0003C759
			// (set) Token: 0x06001937 RID: 6455 RVA: 0x0003E561 File Offset: 0x0003C761
			public byte F0 { get; set; }

			// Token: 0x06001938 RID: 6456 RVA: 0x0003E56A File Offset: 0x0003C76A
			internal Werewolf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400017B RID: 379
			// (add) Token: 0x06001939 RID: 6457 RVA: 0x0003E584 File Offset: 0x0003C784
			// (remove) Token: 0x0600193A RID: 6458 RVA: 0x0003E5B8 File Offset: 0x0003C7B8
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.Werewolf>> OnF0Update;

			// Token: 0x0600193B RID: 6459 RVA: 0x0003E5EB File Offset: 0x0003C7EB
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.Werewolf.OnF0Update = null;
			}

			// Token: 0x0600193C RID: 6460 RVA: 0x0003E5EB File Offset: 0x0003C7EB
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.Werewolf.OnF0Update = null;
			}

			// Token: 0x0600193D RID: 6461 RVA: 0x0003E5F3 File Offset: 0x0003C7F3
			internal static ChimeraAbility.Werewolf Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.Werewolf werewolf = new ChimeraAbility.Werewolf(path);
				werewolf.Replace(reader, false);
				return werewolf;
			}

			// Token: 0x0600193E RID: 6462 RVA: 0x0003E604 File Offset: 0x0003C804
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x0600193F RID: 6463 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001940 RID: 6464 RVA: 0x0003E624 File Offset: 0x0003C824
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.Werewolf.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001941 RID: 6465 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001942 RID: 6466 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001943 RID: 6467 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001944 RID: 6468 RVA: 0x0003E654 File Offset: 0x0003C854
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.Werewolf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.Werewolf> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.Werewolf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000268 RID: 616
		public sealed class TreantFighter : IState
		{
			// Token: 0x170006C5 RID: 1733
			// (get) Token: 0x06001945 RID: 6469 RVA: 0x0003E67D File Offset: 0x0003C87D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006C6 RID: 1734
			// (get) Token: 0x06001946 RID: 6470 RVA: 0x0003E685 File Offset: 0x0003C885
			// (set) Token: 0x06001947 RID: 6471 RVA: 0x0003E68D File Offset: 0x0003C88D
			public byte F0 { get; set; }

			// Token: 0x06001948 RID: 6472 RVA: 0x0003E696 File Offset: 0x0003C896
			internal TreantFighter(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400017C RID: 380
			// (add) Token: 0x06001949 RID: 6473 RVA: 0x0003E6B0 File Offset: 0x0003C8B0
			// (remove) Token: 0x0600194A RID: 6474 RVA: 0x0003E6E4 File Offset: 0x0003C8E4
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.TreantFighter>> OnF0Update;

			// Token: 0x0600194B RID: 6475 RVA: 0x0003E717 File Offset: 0x0003C917
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.TreantFighter.OnF0Update = null;
			}

			// Token: 0x0600194C RID: 6476 RVA: 0x0003E717 File Offset: 0x0003C917
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.TreantFighter.OnF0Update = null;
			}

			// Token: 0x0600194D RID: 6477 RVA: 0x0003E71F File Offset: 0x0003C91F
			internal static ChimeraAbility.TreantFighter Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.TreantFighter treantFighter = new ChimeraAbility.TreantFighter(path);
				treantFighter.Replace(reader, false);
				return treantFighter;
			}

			// Token: 0x0600194E RID: 6478 RVA: 0x0003E730 File Offset: 0x0003C930
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x0600194F RID: 6479 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001950 RID: 6480 RVA: 0x0003E750 File Offset: 0x0003C950
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.TreantFighter.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001951 RID: 6481 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001952 RID: 6482 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001953 RID: 6483 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001954 RID: 6484 RVA: 0x0003E780 File Offset: 0x0003C980
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.TreantFighter>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.TreantFighter> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.TreantFighter>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000269 RID: 617
		public sealed class DryadFighter : IState
		{
			// Token: 0x170006C7 RID: 1735
			// (get) Token: 0x06001955 RID: 6485 RVA: 0x0003E7A9 File Offset: 0x0003C9A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006C8 RID: 1736
			// (get) Token: 0x06001956 RID: 6486 RVA: 0x0003E7B1 File Offset: 0x0003C9B1
			// (set) Token: 0x06001957 RID: 6487 RVA: 0x0003E7B9 File Offset: 0x0003C9B9
			public byte F0 { get; set; }

			// Token: 0x06001958 RID: 6488 RVA: 0x0003E7C2 File Offset: 0x0003C9C2
			internal DryadFighter(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400017D RID: 381
			// (add) Token: 0x06001959 RID: 6489 RVA: 0x0003E7DC File Offset: 0x0003C9DC
			// (remove) Token: 0x0600195A RID: 6490 RVA: 0x0003E810 File Offset: 0x0003CA10
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.DryadFighter>> OnF0Update;

			// Token: 0x0600195B RID: 6491 RVA: 0x0003E843 File Offset: 0x0003CA43
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.DryadFighter.OnF0Update = null;
			}

			// Token: 0x0600195C RID: 6492 RVA: 0x0003E843 File Offset: 0x0003CA43
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.DryadFighter.OnF0Update = null;
			}

			// Token: 0x0600195D RID: 6493 RVA: 0x0003E84B File Offset: 0x0003CA4B
			internal static ChimeraAbility.DryadFighter Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.DryadFighter dryadFighter = new ChimeraAbility.DryadFighter(path);
				dryadFighter.Replace(reader, false);
				return dryadFighter;
			}

			// Token: 0x0600195E RID: 6494 RVA: 0x0003E85C File Offset: 0x0003CA5C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x0600195F RID: 6495 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001960 RID: 6496 RVA: 0x0003E87C File Offset: 0x0003CA7C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.DryadFighter.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001961 RID: 6497 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001962 RID: 6498 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001963 RID: 6499 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001964 RID: 6500 RVA: 0x0003E8AC File Offset: 0x0003CAAC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.DryadFighter>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.DryadFighter> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.DryadFighter>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200026A RID: 618
		public sealed class DryadRanger : IState
		{
			// Token: 0x170006C9 RID: 1737
			// (get) Token: 0x06001965 RID: 6501 RVA: 0x0003E8D5 File Offset: 0x0003CAD5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006CA RID: 1738
			// (get) Token: 0x06001966 RID: 6502 RVA: 0x0003E8DD File Offset: 0x0003CADD
			// (set) Token: 0x06001967 RID: 6503 RVA: 0x0003E8E5 File Offset: 0x0003CAE5
			public byte F0 { get; set; }

			// Token: 0x06001968 RID: 6504 RVA: 0x0003E8EE File Offset: 0x0003CAEE
			internal DryadRanger(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400017E RID: 382
			// (add) Token: 0x06001969 RID: 6505 RVA: 0x0003E908 File Offset: 0x0003CB08
			// (remove) Token: 0x0600196A RID: 6506 RVA: 0x0003E93C File Offset: 0x0003CB3C
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.DryadRanger>> OnF0Update;

			// Token: 0x0600196B RID: 6507 RVA: 0x0003E96F File Offset: 0x0003CB6F
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.DryadRanger.OnF0Update = null;
			}

			// Token: 0x0600196C RID: 6508 RVA: 0x0003E96F File Offset: 0x0003CB6F
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.DryadRanger.OnF0Update = null;
			}

			// Token: 0x0600196D RID: 6509 RVA: 0x0003E977 File Offset: 0x0003CB77
			internal static ChimeraAbility.DryadRanger Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.DryadRanger dryadRanger = new ChimeraAbility.DryadRanger(path);
				dryadRanger.Replace(reader, false);
				return dryadRanger;
			}

			// Token: 0x0600196E RID: 6510 RVA: 0x0003E988 File Offset: 0x0003CB88
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x0600196F RID: 6511 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001970 RID: 6512 RVA: 0x0003E9A8 File Offset: 0x0003CBA8
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.DryadRanger.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001971 RID: 6513 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001972 RID: 6514 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001973 RID: 6515 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001974 RID: 6516 RVA: 0x0003E9D8 File Offset: 0x0003CBD8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.DryadRanger>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.DryadRanger> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.DryadRanger>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200026B RID: 619
		public sealed class DryadMage : IState
		{
			// Token: 0x170006CB RID: 1739
			// (get) Token: 0x06001975 RID: 6517 RVA: 0x0003EA01 File Offset: 0x0003CC01
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006CC RID: 1740
			// (get) Token: 0x06001976 RID: 6518 RVA: 0x0003EA09 File Offset: 0x0003CC09
			// (set) Token: 0x06001977 RID: 6519 RVA: 0x0003EA11 File Offset: 0x0003CC11
			public byte F0 { get; set; }

			// Token: 0x06001978 RID: 6520 RVA: 0x0003EA1A File Offset: 0x0003CC1A
			internal DryadMage(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400017F RID: 383
			// (add) Token: 0x06001979 RID: 6521 RVA: 0x0003EA34 File Offset: 0x0003CC34
			// (remove) Token: 0x0600197A RID: 6522 RVA: 0x0003EA68 File Offset: 0x0003CC68
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.DryadMage>> OnF0Update;

			// Token: 0x0600197B RID: 6523 RVA: 0x0003EA9B File Offset: 0x0003CC9B
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.DryadMage.OnF0Update = null;
			}

			// Token: 0x0600197C RID: 6524 RVA: 0x0003EA9B File Offset: 0x0003CC9B
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.DryadMage.OnF0Update = null;
			}

			// Token: 0x0600197D RID: 6525 RVA: 0x0003EAA3 File Offset: 0x0003CCA3
			internal static ChimeraAbility.DryadMage Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.DryadMage dryadMage = new ChimeraAbility.DryadMage(path);
				dryadMage.Replace(reader, false);
				return dryadMage;
			}

			// Token: 0x0600197E RID: 6526 RVA: 0x0003EAB4 File Offset: 0x0003CCB4
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x0600197F RID: 6527 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001980 RID: 6528 RVA: 0x0003EAD4 File Offset: 0x0003CCD4
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.DryadMage.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001981 RID: 6529 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001982 RID: 6530 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001983 RID: 6531 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001984 RID: 6532 RVA: 0x0003EB04 File Offset: 0x0003CD04
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.DryadMage>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.DryadMage> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.DryadMage>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200026C RID: 620
		public sealed class ForestSlimeFlower : IState
		{
			// Token: 0x170006CD RID: 1741
			// (get) Token: 0x06001985 RID: 6533 RVA: 0x0003EB2D File Offset: 0x0003CD2D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006CE RID: 1742
			// (get) Token: 0x06001986 RID: 6534 RVA: 0x0003EB35 File Offset: 0x0003CD35
			// (set) Token: 0x06001987 RID: 6535 RVA: 0x0003EB3D File Offset: 0x0003CD3D
			public byte F0 { get; set; }

			// Token: 0x06001988 RID: 6536 RVA: 0x0003EB46 File Offset: 0x0003CD46
			internal ForestSlimeFlower(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000180 RID: 384
			// (add) Token: 0x06001989 RID: 6537 RVA: 0x0003EB60 File Offset: 0x0003CD60
			// (remove) Token: 0x0600198A RID: 6538 RVA: 0x0003EB94 File Offset: 0x0003CD94
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.ForestSlimeFlower>> OnF0Update;

			// Token: 0x0600198B RID: 6539 RVA: 0x0003EBC7 File Offset: 0x0003CDC7
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.ForestSlimeFlower.OnF0Update = null;
			}

			// Token: 0x0600198C RID: 6540 RVA: 0x0003EBC7 File Offset: 0x0003CDC7
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.ForestSlimeFlower.OnF0Update = null;
			}

			// Token: 0x0600198D RID: 6541 RVA: 0x0003EBCF File Offset: 0x0003CDCF
			internal static ChimeraAbility.ForestSlimeFlower Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.ForestSlimeFlower forestSlimeFlower = new ChimeraAbility.ForestSlimeFlower(path);
				forestSlimeFlower.Replace(reader, false);
				return forestSlimeFlower;
			}

			// Token: 0x0600198E RID: 6542 RVA: 0x0003EBE0 File Offset: 0x0003CDE0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x0600198F RID: 6543 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001990 RID: 6544 RVA: 0x0003EC00 File Offset: 0x0003CE00
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.ForestSlimeFlower.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001991 RID: 6545 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001992 RID: 6546 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001993 RID: 6547 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001994 RID: 6548 RVA: 0x0003EC30 File Offset: 0x0003CE30
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.ForestSlimeFlower>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.ForestSlimeFlower> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.ForestSlimeFlower>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200026D RID: 621
		public sealed class ForestSlimeFighter : IState
		{
			// Token: 0x170006CF RID: 1743
			// (get) Token: 0x06001995 RID: 6549 RVA: 0x0003EC59 File Offset: 0x0003CE59
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006D0 RID: 1744
			// (get) Token: 0x06001996 RID: 6550 RVA: 0x0003EC61 File Offset: 0x0003CE61
			// (set) Token: 0x06001997 RID: 6551 RVA: 0x0003EC69 File Offset: 0x0003CE69
			public byte F0 { get; set; }

			// Token: 0x06001998 RID: 6552 RVA: 0x0003EC72 File Offset: 0x0003CE72
			internal ForestSlimeFighter(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000181 RID: 385
			// (add) Token: 0x06001999 RID: 6553 RVA: 0x0003EC8C File Offset: 0x0003CE8C
			// (remove) Token: 0x0600199A RID: 6554 RVA: 0x0003ECC0 File Offset: 0x0003CEC0
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.ForestSlimeFighter>> OnF0Update;

			// Token: 0x0600199B RID: 6555 RVA: 0x0003ECF3 File Offset: 0x0003CEF3
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.ForestSlimeFighter.OnF0Update = null;
			}

			// Token: 0x0600199C RID: 6556 RVA: 0x0003ECF3 File Offset: 0x0003CEF3
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.ForestSlimeFighter.OnF0Update = null;
			}

			// Token: 0x0600199D RID: 6557 RVA: 0x0003ECFB File Offset: 0x0003CEFB
			internal static ChimeraAbility.ForestSlimeFighter Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.ForestSlimeFighter forestSlimeFighter = new ChimeraAbility.ForestSlimeFighter(path);
				forestSlimeFighter.Replace(reader, false);
				return forestSlimeFighter;
			}

			// Token: 0x0600199E RID: 6558 RVA: 0x0003ED0C File Offset: 0x0003CF0C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x0600199F RID: 6559 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060019A0 RID: 6560 RVA: 0x0003ED2C File Offset: 0x0003CF2C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.ForestSlimeFighter.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060019A1 RID: 6561 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019A2 RID: 6562 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019A3 RID: 6563 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019A4 RID: 6564 RVA: 0x0003ED5C File Offset: 0x0003CF5C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.ForestSlimeFighter>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.ForestSlimeFighter> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.ForestSlimeFighter>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200026E RID: 622
		public sealed class AquaSlimeSup : IState
		{
			// Token: 0x170006D1 RID: 1745
			// (get) Token: 0x060019A5 RID: 6565 RVA: 0x0003ED85 File Offset: 0x0003CF85
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006D2 RID: 1746
			// (get) Token: 0x060019A6 RID: 6566 RVA: 0x0003ED8D File Offset: 0x0003CF8D
			// (set) Token: 0x060019A7 RID: 6567 RVA: 0x0003ED95 File Offset: 0x0003CF95
			public byte F0 { get; set; }

			// Token: 0x060019A8 RID: 6568 RVA: 0x0003ED9E File Offset: 0x0003CF9E
			internal AquaSlimeSup(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000182 RID: 386
			// (add) Token: 0x060019A9 RID: 6569 RVA: 0x0003EDB8 File Offset: 0x0003CFB8
			// (remove) Token: 0x060019AA RID: 6570 RVA: 0x0003EDEC File Offset: 0x0003CFEC
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.AquaSlimeSup>> OnF0Update;

			// Token: 0x060019AB RID: 6571 RVA: 0x0003EE1F File Offset: 0x0003D01F
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.AquaSlimeSup.OnF0Update = null;
			}

			// Token: 0x060019AC RID: 6572 RVA: 0x0003EE1F File Offset: 0x0003D01F
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.AquaSlimeSup.OnF0Update = null;
			}

			// Token: 0x060019AD RID: 6573 RVA: 0x0003EE27 File Offset: 0x0003D027
			internal static ChimeraAbility.AquaSlimeSup Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.AquaSlimeSup aquaSlimeSup = new ChimeraAbility.AquaSlimeSup(path);
				aquaSlimeSup.Replace(reader, false);
				return aquaSlimeSup;
			}

			// Token: 0x060019AE RID: 6574 RVA: 0x0003EE38 File Offset: 0x0003D038
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x060019AF RID: 6575 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060019B0 RID: 6576 RVA: 0x0003EE58 File Offset: 0x0003D058
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.AquaSlimeSup.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060019B1 RID: 6577 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019B2 RID: 6578 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019B3 RID: 6579 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019B4 RID: 6580 RVA: 0x0003EE88 File Offset: 0x0003D088
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeSup>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeSup> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeSup>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200026F RID: 623
		public sealed class AquaSlimeAtk : IState
		{
			// Token: 0x170006D3 RID: 1747
			// (get) Token: 0x060019B5 RID: 6581 RVA: 0x0003EEB1 File Offset: 0x0003D0B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006D4 RID: 1748
			// (get) Token: 0x060019B6 RID: 6582 RVA: 0x0003EEB9 File Offset: 0x0003D0B9
			// (set) Token: 0x060019B7 RID: 6583 RVA: 0x0003EEC1 File Offset: 0x0003D0C1
			public byte F0 { get; set; }

			// Token: 0x060019B8 RID: 6584 RVA: 0x0003EECA File Offset: 0x0003D0CA
			internal AquaSlimeAtk(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000183 RID: 387
			// (add) Token: 0x060019B9 RID: 6585 RVA: 0x0003EEE4 File Offset: 0x0003D0E4
			// (remove) Token: 0x060019BA RID: 6586 RVA: 0x0003EF18 File Offset: 0x0003D118
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.AquaSlimeAtk>> OnF0Update;

			// Token: 0x060019BB RID: 6587 RVA: 0x0003EF4B File Offset: 0x0003D14B
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.AquaSlimeAtk.OnF0Update = null;
			}

			// Token: 0x060019BC RID: 6588 RVA: 0x0003EF4B File Offset: 0x0003D14B
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.AquaSlimeAtk.OnF0Update = null;
			}

			// Token: 0x060019BD RID: 6589 RVA: 0x0003EF53 File Offset: 0x0003D153
			internal static ChimeraAbility.AquaSlimeAtk Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.AquaSlimeAtk aquaSlimeAtk = new ChimeraAbility.AquaSlimeAtk(path);
				aquaSlimeAtk.Replace(reader, false);
				return aquaSlimeAtk;
			}

			// Token: 0x060019BE RID: 6590 RVA: 0x0003EF64 File Offset: 0x0003D164
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x060019BF RID: 6591 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060019C0 RID: 6592 RVA: 0x0003EF84 File Offset: 0x0003D184
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.AquaSlimeAtk.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060019C1 RID: 6593 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019C2 RID: 6594 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019C3 RID: 6595 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019C4 RID: 6596 RVA: 0x0003EFB4 File Offset: 0x0003D1B4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeAtk>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeAtk> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeAtk>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000270 RID: 624
		public sealed class AquaSlimeDef : IState
		{
			// Token: 0x170006D5 RID: 1749
			// (get) Token: 0x060019C5 RID: 6597 RVA: 0x0003EFDD File Offset: 0x0003D1DD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006D6 RID: 1750
			// (get) Token: 0x060019C6 RID: 6598 RVA: 0x0003EFE5 File Offset: 0x0003D1E5
			// (set) Token: 0x060019C7 RID: 6599 RVA: 0x0003EFED File Offset: 0x0003D1ED
			public byte F0 { get; set; }

			// Token: 0x060019C8 RID: 6600 RVA: 0x0003EFF6 File Offset: 0x0003D1F6
			internal AquaSlimeDef(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000184 RID: 388
			// (add) Token: 0x060019C9 RID: 6601 RVA: 0x0003F010 File Offset: 0x0003D210
			// (remove) Token: 0x060019CA RID: 6602 RVA: 0x0003F044 File Offset: 0x0003D244
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.AquaSlimeDef>> OnF0Update;

			// Token: 0x060019CB RID: 6603 RVA: 0x0003F077 File Offset: 0x0003D277
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.AquaSlimeDef.OnF0Update = null;
			}

			// Token: 0x060019CC RID: 6604 RVA: 0x0003F077 File Offset: 0x0003D277
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.AquaSlimeDef.OnF0Update = null;
			}

			// Token: 0x060019CD RID: 6605 RVA: 0x0003F07F File Offset: 0x0003D27F
			internal static ChimeraAbility.AquaSlimeDef Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.AquaSlimeDef aquaSlimeDef = new ChimeraAbility.AquaSlimeDef(path);
				aquaSlimeDef.Replace(reader, false);
				return aquaSlimeDef;
			}

			// Token: 0x060019CE RID: 6606 RVA: 0x0003F090 File Offset: 0x0003D290
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x060019CF RID: 6607 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060019D0 RID: 6608 RVA: 0x0003F0B0 File Offset: 0x0003D2B0
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.AquaSlimeDef.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060019D1 RID: 6609 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019D2 RID: 6610 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019D3 RID: 6611 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019D4 RID: 6612 RVA: 0x0003F0E0 File Offset: 0x0003D2E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeDef>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeDef> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeDef>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000271 RID: 625
		public sealed class AquaSlimeBoss : IState
		{
			// Token: 0x170006D7 RID: 1751
			// (get) Token: 0x060019D5 RID: 6613 RVA: 0x0003F109 File Offset: 0x0003D309
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006D8 RID: 1752
			// (get) Token: 0x060019D6 RID: 6614 RVA: 0x0003F111 File Offset: 0x0003D311
			// (set) Token: 0x060019D7 RID: 6615 RVA: 0x0003F119 File Offset: 0x0003D319
			public byte F0 { get; set; }

			// Token: 0x060019D8 RID: 6616 RVA: 0x0003F122 File Offset: 0x0003D322
			internal AquaSlimeBoss(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000185 RID: 389
			// (add) Token: 0x060019D9 RID: 6617 RVA: 0x0003F13C File Offset: 0x0003D33C
			// (remove) Token: 0x060019DA RID: 6618 RVA: 0x0003F170 File Offset: 0x0003D370
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.AquaSlimeBoss>> OnF0Update;

			// Token: 0x060019DB RID: 6619 RVA: 0x0003F1A3 File Offset: 0x0003D3A3
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.AquaSlimeBoss.OnF0Update = null;
			}

			// Token: 0x060019DC RID: 6620 RVA: 0x0003F1A3 File Offset: 0x0003D3A3
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.AquaSlimeBoss.OnF0Update = null;
			}

			// Token: 0x060019DD RID: 6621 RVA: 0x0003F1AB File Offset: 0x0003D3AB
			internal static ChimeraAbility.AquaSlimeBoss Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.AquaSlimeBoss aquaSlimeBoss = new ChimeraAbility.AquaSlimeBoss(path);
				aquaSlimeBoss.Replace(reader, false);
				return aquaSlimeBoss;
			}

			// Token: 0x060019DE RID: 6622 RVA: 0x0003F1BC File Offset: 0x0003D3BC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x060019DF RID: 6623 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060019E0 RID: 6624 RVA: 0x0003F1DC File Offset: 0x0003D3DC
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.AquaSlimeBoss.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060019E1 RID: 6625 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019E2 RID: 6626 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019E3 RID: 6627 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019E4 RID: 6628 RVA: 0x0003F20C File Offset: 0x0003D40C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeBoss>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeBoss> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.AquaSlimeBoss>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000272 RID: 626
		public sealed class AquaAlphaWolf : IState
		{
			// Token: 0x170006D9 RID: 1753
			// (get) Token: 0x060019E5 RID: 6629 RVA: 0x0003F235 File Offset: 0x0003D435
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006DA RID: 1754
			// (get) Token: 0x060019E6 RID: 6630 RVA: 0x0003F23D File Offset: 0x0003D43D
			// (set) Token: 0x060019E7 RID: 6631 RVA: 0x0003F245 File Offset: 0x0003D445
			public byte F0 { get; set; }

			// Token: 0x060019E8 RID: 6632 RVA: 0x0003F24E File Offset: 0x0003D44E
			internal AquaAlphaWolf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000186 RID: 390
			// (add) Token: 0x060019E9 RID: 6633 RVA: 0x0003F268 File Offset: 0x0003D468
			// (remove) Token: 0x060019EA RID: 6634 RVA: 0x0003F29C File Offset: 0x0003D49C
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.AquaAlphaWolf>> OnF0Update;

			// Token: 0x060019EB RID: 6635 RVA: 0x0003F2CF File Offset: 0x0003D4CF
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.AquaAlphaWolf.OnF0Update = null;
			}

			// Token: 0x060019EC RID: 6636 RVA: 0x0003F2CF File Offset: 0x0003D4CF
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.AquaAlphaWolf.OnF0Update = null;
			}

			// Token: 0x060019ED RID: 6637 RVA: 0x0003F2D7 File Offset: 0x0003D4D7
			internal static ChimeraAbility.AquaAlphaWolf Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.AquaAlphaWolf aquaAlphaWolf = new ChimeraAbility.AquaAlphaWolf(path);
				aquaAlphaWolf.Replace(reader, false);
				return aquaAlphaWolf;
			}

			// Token: 0x060019EE RID: 6638 RVA: 0x0003F2E8 File Offset: 0x0003D4E8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x060019EF RID: 6639 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060019F0 RID: 6640 RVA: 0x0003F308 File Offset: 0x0003D508
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.AquaAlphaWolf.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060019F1 RID: 6641 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019F2 RID: 6642 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019F3 RID: 6643 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060019F4 RID: 6644 RVA: 0x0003F338 File Offset: 0x0003D538
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.AquaAlphaWolf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.AquaAlphaWolf> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.AquaAlphaWolf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000273 RID: 627
		public sealed class DaddyBear : IState
		{
			// Token: 0x170006DB RID: 1755
			// (get) Token: 0x060019F5 RID: 6645 RVA: 0x0003F361 File Offset: 0x0003D561
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006DC RID: 1756
			// (get) Token: 0x060019F6 RID: 6646 RVA: 0x0003F369 File Offset: 0x0003D569
			// (set) Token: 0x060019F7 RID: 6647 RVA: 0x0003F371 File Offset: 0x0003D571
			public byte F0 { get; set; }

			// Token: 0x060019F8 RID: 6648 RVA: 0x0003F37A File Offset: 0x0003D57A
			internal DaddyBear(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000187 RID: 391
			// (add) Token: 0x060019F9 RID: 6649 RVA: 0x0003F394 File Offset: 0x0003D594
			// (remove) Token: 0x060019FA RID: 6650 RVA: 0x0003F3C8 File Offset: 0x0003D5C8
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.DaddyBear>> OnF0Update;

			// Token: 0x060019FB RID: 6651 RVA: 0x0003F3FB File Offset: 0x0003D5FB
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.DaddyBear.OnF0Update = null;
			}

			// Token: 0x060019FC RID: 6652 RVA: 0x0003F3FB File Offset: 0x0003D5FB
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.DaddyBear.OnF0Update = null;
			}

			// Token: 0x060019FD RID: 6653 RVA: 0x0003F403 File Offset: 0x0003D603
			internal static ChimeraAbility.DaddyBear Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.DaddyBear daddyBear = new ChimeraAbility.DaddyBear(path);
				daddyBear.Replace(reader, false);
				return daddyBear;
			}

			// Token: 0x060019FE RID: 6654 RVA: 0x0003F414 File Offset: 0x0003D614
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x060019FF RID: 6655 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001A00 RID: 6656 RVA: 0x0003F434 File Offset: 0x0003D634
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.DaddyBear.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001A01 RID: 6657 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A02 RID: 6658 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A03 RID: 6659 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A04 RID: 6660 RVA: 0x0003F464 File Offset: 0x0003D664
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.DaddyBear>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.DaddyBear> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.DaddyBear>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000274 RID: 628
		public sealed class MommyBear : IState
		{
			// Token: 0x170006DD RID: 1757
			// (get) Token: 0x06001A05 RID: 6661 RVA: 0x0003F48D File Offset: 0x0003D68D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006DE RID: 1758
			// (get) Token: 0x06001A06 RID: 6662 RVA: 0x0003F495 File Offset: 0x0003D695
			// (set) Token: 0x06001A07 RID: 6663 RVA: 0x0003F49D File Offset: 0x0003D69D
			public byte F0 { get; set; }

			// Token: 0x06001A08 RID: 6664 RVA: 0x0003F4A6 File Offset: 0x0003D6A6
			internal MommyBear(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000188 RID: 392
			// (add) Token: 0x06001A09 RID: 6665 RVA: 0x0003F4C0 File Offset: 0x0003D6C0
			// (remove) Token: 0x06001A0A RID: 6666 RVA: 0x0003F4F4 File Offset: 0x0003D6F4
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.MommyBear>> OnF0Update;

			// Token: 0x06001A0B RID: 6667 RVA: 0x0003F527 File Offset: 0x0003D727
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.MommyBear.OnF0Update = null;
			}

			// Token: 0x06001A0C RID: 6668 RVA: 0x0003F527 File Offset: 0x0003D727
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.MommyBear.OnF0Update = null;
			}

			// Token: 0x06001A0D RID: 6669 RVA: 0x0003F52F File Offset: 0x0003D72F
			internal static ChimeraAbility.MommyBear Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.MommyBear mommyBear = new ChimeraAbility.MommyBear(path);
				mommyBear.Replace(reader, false);
				return mommyBear;
			}

			// Token: 0x06001A0E RID: 6670 RVA: 0x0003F540 File Offset: 0x0003D740
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x06001A0F RID: 6671 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001A10 RID: 6672 RVA: 0x0003F560 File Offset: 0x0003D760
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.MommyBear.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001A11 RID: 6673 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A12 RID: 6674 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A13 RID: 6675 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A14 RID: 6676 RVA: 0x0003F590 File Offset: 0x0003D790
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.MommyBear>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.MommyBear> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.MommyBear>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000275 RID: 629
		public sealed class Shilin : IState
		{
			// Token: 0x170006DF RID: 1759
			// (get) Token: 0x06001A15 RID: 6677 RVA: 0x0003F5B9 File Offset: 0x0003D7B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006E0 RID: 1760
			// (get) Token: 0x06001A16 RID: 6678 RVA: 0x0003F5C1 File Offset: 0x0003D7C1
			// (set) Token: 0x06001A17 RID: 6679 RVA: 0x0003F5C9 File Offset: 0x0003D7C9
			public byte F0 { get; set; }

			// Token: 0x06001A18 RID: 6680 RVA: 0x0003F5D2 File Offset: 0x0003D7D2
			internal Shilin(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x14000189 RID: 393
			// (add) Token: 0x06001A19 RID: 6681 RVA: 0x0003F5EC File Offset: 0x0003D7EC
			// (remove) Token: 0x06001A1A RID: 6682 RVA: 0x0003F620 File Offset: 0x0003D820
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.Shilin>> OnF0Update;

			// Token: 0x06001A1B RID: 6683 RVA: 0x0003F653 File Offset: 0x0003D853
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.Shilin.OnF0Update = null;
			}

			// Token: 0x06001A1C RID: 6684 RVA: 0x0003F653 File Offset: 0x0003D853
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.Shilin.OnF0Update = null;
			}

			// Token: 0x06001A1D RID: 6685 RVA: 0x0003F65B File Offset: 0x0003D85B
			internal static ChimeraAbility.Shilin Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.Shilin shilin = new ChimeraAbility.Shilin(path);
				shilin.Replace(reader, false);
				return shilin;
			}

			// Token: 0x06001A1E RID: 6686 RVA: 0x0003F66C File Offset: 0x0003D86C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x06001A1F RID: 6687 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001A20 RID: 6688 RVA: 0x0003F68C File Offset: 0x0003D88C
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.Shilin.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001A21 RID: 6689 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A22 RID: 6690 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A23 RID: 6691 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A24 RID: 6692 RVA: 0x0003F6BC File Offset: 0x0003D8BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.Shilin>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.Shilin> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.Shilin>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000276 RID: 630
		public sealed class Machito : IState
		{
			// Token: 0x170006E1 RID: 1761
			// (get) Token: 0x06001A25 RID: 6693 RVA: 0x0003F6E5 File Offset: 0x0003D8E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006E2 RID: 1762
			// (get) Token: 0x06001A26 RID: 6694 RVA: 0x0003F6ED File Offset: 0x0003D8ED
			// (set) Token: 0x06001A27 RID: 6695 RVA: 0x0003F6F5 File Offset: 0x0003D8F5
			public byte F0 { get; set; }

			// Token: 0x06001A28 RID: 6696 RVA: 0x0003F6FE File Offset: 0x0003D8FE
			internal Machito(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400018A RID: 394
			// (add) Token: 0x06001A29 RID: 6697 RVA: 0x0003F718 File Offset: 0x0003D918
			// (remove) Token: 0x06001A2A RID: 6698 RVA: 0x0003F74C File Offset: 0x0003D94C
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.Machito>> OnF0Update;

			// Token: 0x06001A2B RID: 6699 RVA: 0x0003F77F File Offset: 0x0003D97F
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.Machito.OnF0Update = null;
			}

			// Token: 0x06001A2C RID: 6700 RVA: 0x0003F77F File Offset: 0x0003D97F
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.Machito.OnF0Update = null;
			}

			// Token: 0x06001A2D RID: 6701 RVA: 0x0003F787 File Offset: 0x0003D987
			internal static ChimeraAbility.Machito Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.Machito machito = new ChimeraAbility.Machito(path);
				machito.Replace(reader, false);
				return machito;
			}

			// Token: 0x06001A2E RID: 6702 RVA: 0x0003F798 File Offset: 0x0003D998
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x06001A2F RID: 6703 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001A30 RID: 6704 RVA: 0x0003F7B8 File Offset: 0x0003D9B8
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.Machito.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001A31 RID: 6705 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A32 RID: 6706 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A33 RID: 6707 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A34 RID: 6708 RVA: 0x0003F7E8 File Offset: 0x0003D9E8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.Machito>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.Machito> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.Machito>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000277 RID: 631
		public sealed class AquaWolf : IState
		{
			// Token: 0x170006E3 RID: 1763
			// (get) Token: 0x06001A35 RID: 6709 RVA: 0x0003F811 File Offset: 0x0003DA11
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006E4 RID: 1764
			// (get) Token: 0x06001A36 RID: 6710 RVA: 0x0003F819 File Offset: 0x0003DA19
			// (set) Token: 0x06001A37 RID: 6711 RVA: 0x0003F821 File Offset: 0x0003DA21
			public byte F0 { get; set; }

			// Token: 0x06001A38 RID: 6712 RVA: 0x0003F82A File Offset: 0x0003DA2A
			internal AquaWolf(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400018B RID: 395
			// (add) Token: 0x06001A39 RID: 6713 RVA: 0x0003F844 File Offset: 0x0003DA44
			// (remove) Token: 0x06001A3A RID: 6714 RVA: 0x0003F878 File Offset: 0x0003DA78
			public static event EventHandler<FieldUpdateEventArgs<byte, ChimeraAbility.AquaWolf>> OnF0Update;

			// Token: 0x06001A3B RID: 6715 RVA: 0x0003F8AB File Offset: 0x0003DAAB
			public static void ClearF0UpdateHandlers()
			{
				ChimeraAbility.AquaWolf.OnF0Update = null;
			}

			// Token: 0x06001A3C RID: 6716 RVA: 0x0003F8AB File Offset: 0x0003DAAB
			public static void ClearUpdateHandlers()
			{
				ChimeraAbility.AquaWolf.OnF0Update = null;
			}

			// Token: 0x06001A3D RID: 6717 RVA: 0x0003F8B3 File Offset: 0x0003DAB3
			internal static ChimeraAbility.AquaWolf Deserialize(IReader reader, Path path = null)
			{
				ChimeraAbility.AquaWolf aquaWolf = new ChimeraAbility.AquaWolf(path);
				aquaWolf.Replace(reader, false);
				return aquaWolf;
			}

			// Token: 0x06001A3E RID: 6718 RVA: 0x0003F8C4 File Offset: 0x0003DAC4
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x06001A3F RID: 6719 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001A40 RID: 6720 RVA: 0x0003F8E4 File Offset: 0x0003DAE4
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<byte>(0U, reader.ReadByte(), this.F0, ChimeraAbility.AquaWolf.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001A41 RID: 6721 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A42 RID: 6722 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A43 RID: 6723 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A44 RID: 6724 RVA: 0x0003F914 File Offset: 0x0003DB14
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, ChimeraAbility.AquaWolf>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, ChimeraAbility.AquaWolf> e = new FieldUpdateEventArgs<TValue, ChimeraAbility.AquaWolf>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}
	}
}
