using System;
using System.Collections.Generic;
using Axie;
using Newtonsoft.Json;
using Origin.Common;
using SkyMavis.AxieMixer;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000287 RID: 647
	public sealed class FighterInfo : IState
	{
		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x000408E9 File Offset: 0x0003EAE9
		[JsonIgnore]
		public AxieBodyStructure BodyStructure
		{
			get
			{
				this.LazyParseGenes();
				return this._bodyStructure;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x000408F7 File Offset: 0x0003EAF7
		[JsonIgnore]
		public List<Part> Parts
		{
			get
			{
				this.LazyParseGenes();
				return this._parts;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x00040905 File Offset: 0x0003EB05
		[JsonIgnore]
		public string MorphedOrOriginGene
		{
			get
			{
				if (!this.IsMorphed())
				{
					return this.Genes;
				}
				return this.GenesMetamorph;
			}
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x0004091C File Offset: 0x0003EB1C
		private void LazyParseGenes()
		{
			if (!this.IsAxie() || !this.Genes.IsOk())
			{
				return;
			}
			if (this._bodyStructure == null)
			{
				ValueTuple<AxieBodyStructure, List<Part>> valueTuple = BaseAxieData.ParseGenes(this.Id.UnpackId().Item1, this.Genes);
				this._bodyStructure = valueTuple.Item1;
				this._parts = valueTuple.Item2;
			}
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x00040980 File Offset: 0x0003EB80
		public bool IsMorphed()
		{
			return (!this.IsAxie() || this.GenesMetamorph.IsOk()) && this.Genes != this.GenesMetamorph;
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x000409AA File Offset: 0x0003EBAA
		public bool IsClassMorphed()
		{
			if (!this.IsMorphed())
			{
				return false;
			}
			this.LazyParseMorphedGenes();
			return this._morphedBodyStructure.@class != this.BodyStructure.@class;
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x000409D7 File Offset: 0x0003EBD7
		public AxieClass GetMorphedOrNormalClass()
		{
			this.LazyParseMorphedGenes();
			if (this._morphedBodyStructure != null)
			{
				return (AxieClass)this._morphedBodyStructure.@class;
			}
			if (this.BodyStructure != null)
			{
				return (AxieClass)this.BodyStructure.@class;
			}
			return this.CharacterClass.AxieClass;
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x00040A14 File Offset: 0x0003EC14
		private void LazyParseMorphedGenes()
		{
			if (!this.IsAxie() || !this.GenesMetamorph.IsOk())
			{
				return;
			}
			ValueTuple<AxieBodyStructure, List<Part>> valueTuple = BaseAxieData.ParseGenes(this.Id.UnpackId().Item1, this.GenesMetamorph);
			this._morphedBodyStructure = valueTuple.Item1;
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x00040A64 File Offset: 0x0003EC64
		public bool IsAxie()
		{
			return this.FighterCode == "Axie";
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x00040A76 File Offset: 0x0003EC76
		public bool IsChimera()
		{
			return this.FighterCode == "Chimera";
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001B28 RID: 6952 RVA: 0x00040A88 File Offset: 0x0003EC88
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001B29 RID: 6953 RVA: 0x00040A90 File Offset: 0x0003EC90
		// (set) Token: 0x06001B2A RID: 6954 RVA: 0x00040A98 File Offset: 0x0003EC98
		public string Id { get; set; }

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001B2B RID: 6955 RVA: 0x00040AA1 File Offset: 0x0003ECA1
		// (set) Token: 0x06001B2C RID: 6956 RVA: 0x00040AA9 File Offset: 0x0003ECA9
		public string Name { get; set; }

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x00040AB2 File Offset: 0x0003ECB2
		// (set) Token: 0x06001B2E RID: 6958 RVA: 0x00040ABA File Offset: 0x0003ECBA
		public ushort Level { get; set; }

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001B2F RID: 6959 RVA: 0x00040AC3 File Offset: 0x0003ECC3
		// (set) Token: 0x06001B30 RID: 6960 RVA: 0x00040ACB File Offset: 0x0003ECCB
		public Origin.Common.CharacterClass CharacterClass { get; set; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x00040AD4 File Offset: 0x0003ECD4
		// (set) Token: 0x06001B32 RID: 6962 RVA: 0x00040ADC File Offset: 0x0003ECDC
		public Option<AxieBodyParts> BodyParts { get; set; }

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x00040AE5 File Offset: 0x0003ECE5
		// (set) Token: 0x06001B34 RID: 6964 RVA: 0x00040AED File Offset: 0x0003ECED
		public string FighterCode { get; set; }

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x00040AF6 File Offset: 0x0003ECF6
		// (set) Token: 0x06001B36 RID: 6966 RVA: 0x00040AFE File Offset: 0x0003ECFE
		public Vector<RuneInfo> Runes { get; set; }

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x00040B07 File Offset: 0x0003ED07
		// (set) Token: 0x06001B38 RID: 6968 RVA: 0x00040B0F File Offset: 0x0003ED0F
		public string Genes { get; set; }

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06001B39 RID: 6969 RVA: 0x00040B18 File Offset: 0x0003ED18
		// (set) Token: 0x06001B3A RID: 6970 RVA: 0x00040B20 File Offset: 0x0003ED20
		public string GenesMetamorph { get; set; }

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06001B3B RID: 6971 RVA: 0x00040B29 File Offset: 0x0003ED29
		// (set) Token: 0x06001B3C RID: 6972 RVA: 0x00040B31 File Offset: 0x0003ED31
		public Option<uint> SummonerIndex { get; set; }

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06001B3D RID: 6973 RVA: 0x00040B3A File Offset: 0x0003ED3A
		// (set) Token: 0x06001B3E RID: 6974 RVA: 0x00040B42 File Offset: 0x0003ED42
		public byte Stage { get; set; }

		// Token: 0x06001B3F RID: 6975 RVA: 0x00040B4C File Offset: 0x0003ED4C
		public FighterInfo(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.CharacterClass = new Origin.Common.CharacterClass(this.Path.GetNested(3U));
			this.BodyParts = new Option<AxieBodyParts>(this.Path.GetNested(4U));
			this.Runes = new Vector<RuneInfo>(this.Path.GetNested(7U), null);
			this.SummonerIndex = new Option<uint>(this.Path.GetNested(10U));
		}

		// Token: 0x14000190 RID: 400
		// (add) Token: 0x06001B40 RID: 6976 RVA: 0x00040BD0 File Offset: 0x0003EDD0
		// (remove) Token: 0x06001B41 RID: 6977 RVA: 0x00040C04 File Offset: 0x0003EE04
		public static event EventHandler<FieldUpdateEventArgs<string, FighterInfo>> OnIdUpdate;

		// Token: 0x14000191 RID: 401
		// (add) Token: 0x06001B42 RID: 6978 RVA: 0x00040C38 File Offset: 0x0003EE38
		// (remove) Token: 0x06001B43 RID: 6979 RVA: 0x00040C6C File Offset: 0x0003EE6C
		public static event EventHandler<FieldUpdateEventArgs<string, FighterInfo>> OnNameUpdate;

		// Token: 0x14000192 RID: 402
		// (add) Token: 0x06001B44 RID: 6980 RVA: 0x00040CA0 File Offset: 0x0003EEA0
		// (remove) Token: 0x06001B45 RID: 6981 RVA: 0x00040CD4 File Offset: 0x0003EED4
		public static event EventHandler<FieldUpdateEventArgs<ushort, FighterInfo>> OnLevelUpdate;

		// Token: 0x14000193 RID: 403
		// (add) Token: 0x06001B46 RID: 6982 RVA: 0x00040D08 File Offset: 0x0003EF08
		// (remove) Token: 0x06001B47 RID: 6983 RVA: 0x00040D3C File Offset: 0x0003EF3C
		public static event EventHandler<FieldUpdateEventArgs<Origin.Common.CharacterClass, FighterInfo>> OnCharacterClassUpdate;

		// Token: 0x14000194 RID: 404
		// (add) Token: 0x06001B48 RID: 6984 RVA: 0x00040D70 File Offset: 0x0003EF70
		// (remove) Token: 0x06001B49 RID: 6985 RVA: 0x00040DA4 File Offset: 0x0003EFA4
		public static event EventHandler<FieldUpdateEventArgs<Option<AxieBodyParts>, FighterInfo>> OnBodyPartsUpdate;

		// Token: 0x14000195 RID: 405
		// (add) Token: 0x06001B4A RID: 6986 RVA: 0x00040DD8 File Offset: 0x0003EFD8
		// (remove) Token: 0x06001B4B RID: 6987 RVA: 0x00040E0C File Offset: 0x0003F00C
		public static event EventHandler<FieldUpdateEventArgs<string, FighterInfo>> OnFighterCodeUpdate;

		// Token: 0x14000196 RID: 406
		// (add) Token: 0x06001B4C RID: 6988 RVA: 0x00040E40 File Offset: 0x0003F040
		// (remove) Token: 0x06001B4D RID: 6989 RVA: 0x00040E74 File Offset: 0x0003F074
		public static event EventHandler<FieldUpdateEventArgs<Vector<RuneInfo>, FighterInfo>> OnRunesUpdate;

		// Token: 0x14000197 RID: 407
		// (add) Token: 0x06001B4E RID: 6990 RVA: 0x00040EA8 File Offset: 0x0003F0A8
		// (remove) Token: 0x06001B4F RID: 6991 RVA: 0x00040EDC File Offset: 0x0003F0DC
		public static event EventHandler<FieldUpdateEventArgs<string, FighterInfo>> OnGenesUpdate;

		// Token: 0x14000198 RID: 408
		// (add) Token: 0x06001B50 RID: 6992 RVA: 0x00040F10 File Offset: 0x0003F110
		// (remove) Token: 0x06001B51 RID: 6993 RVA: 0x00040F44 File Offset: 0x0003F144
		public static event EventHandler<FieldUpdateEventArgs<string, FighterInfo>> OnGenesMetamorphUpdate;

		// Token: 0x14000199 RID: 409
		// (add) Token: 0x06001B52 RID: 6994 RVA: 0x00040F78 File Offset: 0x0003F178
		// (remove) Token: 0x06001B53 RID: 6995 RVA: 0x00040FAC File Offset: 0x0003F1AC
		public static event EventHandler<FieldUpdateEventArgs<Option<uint>, FighterInfo>> OnSummonerIndexUpdate;

		// Token: 0x1400019A RID: 410
		// (add) Token: 0x06001B54 RID: 6996 RVA: 0x00040FE0 File Offset: 0x0003F1E0
		// (remove) Token: 0x06001B55 RID: 6997 RVA: 0x00041014 File Offset: 0x0003F214
		public static event EventHandler<FieldUpdateEventArgs<byte, FighterInfo>> OnStageUpdate;

		// Token: 0x06001B56 RID: 6998 RVA: 0x00041047 File Offset: 0x0003F247
		public static void ClearIdUpdateHandlers()
		{
			FighterInfo.OnIdUpdate = null;
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x0004104F File Offset: 0x0003F24F
		public static void ClearNameUpdateHandlers()
		{
			FighterInfo.OnNameUpdate = null;
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x00041057 File Offset: 0x0003F257
		public static void ClearLevelUpdateHandlers()
		{
			FighterInfo.OnLevelUpdate = null;
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x0004105F File Offset: 0x0003F25F
		public static void ClearCharacterClassUpdateHandlers()
		{
			FighterInfo.OnCharacterClassUpdate = null;
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x00041067 File Offset: 0x0003F267
		public static void ClearBodyPartsUpdateHandlers()
		{
			FighterInfo.OnBodyPartsUpdate = null;
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x0004106F File Offset: 0x0003F26F
		public static void ClearFighterCodeUpdateHandlers()
		{
			FighterInfo.OnFighterCodeUpdate = null;
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x00041077 File Offset: 0x0003F277
		public static void ClearRunesUpdateHandlers()
		{
			FighterInfo.OnRunesUpdate = null;
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x0004107F File Offset: 0x0003F27F
		public static void ClearGenesUpdateHandlers()
		{
			FighterInfo.OnGenesUpdate = null;
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x00041087 File Offset: 0x0003F287
		public static void ClearGenesMetamorphUpdateHandlers()
		{
			FighterInfo.OnGenesMetamorphUpdate = null;
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x0004108F File Offset: 0x0003F28F
		public static void ClearSummonerIndexUpdateHandlers()
		{
			FighterInfo.OnSummonerIndexUpdate = null;
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x00041097 File Offset: 0x0003F297
		public static void ClearStageUpdateHandlers()
		{
			FighterInfo.OnStageUpdate = null;
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x000410A0 File Offset: 0x0003F2A0
		public static void ClearUpdateHandlers()
		{
			FighterInfo.OnIdUpdate = null;
			FighterInfo.OnNameUpdate = null;
			FighterInfo.OnLevelUpdate = null;
			FighterInfo.OnCharacterClassUpdate = null;
			FighterInfo.OnBodyPartsUpdate = null;
			FighterInfo.OnFighterCodeUpdate = null;
			FighterInfo.OnRunesUpdate = null;
			FighterInfo.OnGenesUpdate = null;
			FighterInfo.OnGenesMetamorphUpdate = null;
			FighterInfo.OnSummonerIndexUpdate = null;
			FighterInfo.OnStageUpdate = null;
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x000410EF File Offset: 0x0003F2EF
		public static FighterInfo Deserialize(IReader reader, Path path = null)
		{
			FighterInfo fighterInfo = new FighterInfo(path);
			fighterInfo.Replace(reader, false);
			return fighterInfo;
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x00041100 File Offset: 0x0003F300
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Varint);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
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
				return new WireType?(WireType.Varint);
			case 12U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x000411A0 File Offset: 0x0003F3A0
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 3U:
				return this.CharacterClass;
			case 4U:
				return this.BodyParts;
			case 5U:
			case 6U:
				break;
			case 7U:
				return this.Runes;
			default:
				if (tag == 10U)
				{
					return this.SummonerIndex;
				}
				break;
			}
			return null;
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x000411F0 File Offset: 0x0003F3F0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Id = this.MaybeNotify<string>(0U, reader.ReadString(), this.Id, FighterInfo.OnIdUpdate, shouldNotify);
				return;
			case 1U:
				this.Name = this.MaybeNotify<string>(1U, reader.ReadString(), this.Name, FighterInfo.OnNameUpdate, shouldNotify);
				return;
			case 2U:
				this.Level = this.MaybeNotify<ushort>(2U, reader.ReadUInt16(), this.Level, FighterInfo.OnLevelUpdate, shouldNotify);
				return;
			case 3U:
				this.CharacterClass = this.MaybeNotify<Origin.Common.CharacterClass>(3U, Origin.Common.CharacterClass.Deserialize(reader, this.Path.GetNested(3U)), this.CharacterClass, FighterInfo.OnCharacterClassUpdate, shouldNotify);
				return;
			case 4U:
				this.BodyParts = this.MaybeNotify<Option<AxieBodyParts>>(4U, Option<AxieBodyParts>.Deserialize(reader, this.Path.GetNested(4U)), this.BodyParts, FighterInfo.OnBodyPartsUpdate, shouldNotify);
				return;
			case 7U:
				this.Runes = this.MaybeNotify<Vector<RuneInfo>>(7U, Vector<RuneInfo>.Deserialize(reader, this.Path.GetNested(7U)), this.Runes, FighterInfo.OnRunesUpdate, shouldNotify);
				return;
			case 8U:
				this.Genes = this.MaybeNotify<string>(8U, reader.ReadString(), this.Genes, FighterInfo.OnGenesUpdate, shouldNotify);
				return;
			case 9U:
				this.FighterCode = this.MaybeNotify<string>(9U, reader.ReadString(), this.FighterCode, FighterInfo.OnFighterCodeUpdate, shouldNotify);
				return;
			case 10U:
				this.SummonerIndex = this.MaybeNotify<Option<uint>>(10U, Option<uint>.Deserialize(reader, this.Path.GetNested(10U)), this.SummonerIndex, FighterInfo.OnSummonerIndexUpdate, shouldNotify);
				return;
			case 11U:
				this.Stage = this.MaybeNotify<byte>(11U, reader.ReadByte(), this.Stage, FighterInfo.OnStageUpdate, shouldNotify);
				return;
			case 12U:
				this.GenesMetamorph = this.MaybeNotify<string>(12U, reader.ReadString(), this.GenesMetamorph, FighterInfo.OnGenesMetamorphUpdate, shouldNotify);
				return;
			}
			reader.SkipField(wireType);
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x000413E4 File Offset: 0x0003F5E4
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterInfo>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, FighterInfo> e = new FieldUpdateEventArgs<TValue, FighterInfo>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}

		// Token: 0x04000BCB RID: 3019
		[JsonIgnore]
		private List<Part> _parts;

		// Token: 0x04000BCC RID: 3020
		[JsonIgnore]
		private AxieBodyStructure _bodyStructure;

		// Token: 0x04000BCD RID: 3021
		[JsonIgnore]
		private AxieBodyStructure _morphedBodyStructure;
	}
}
