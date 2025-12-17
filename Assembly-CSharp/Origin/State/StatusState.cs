using System;
using Newtonsoft.Json;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020003B2 RID: 946
	public sealed class StatusState : IState
	{
		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06002BC2 RID: 11202 RVA: 0x00055595 File Offset: 0x00053795
		public bool IsActive
		{
			get
			{
				return (!this.Countdown.IsSome || this.Countdown.ValueOrDefault.IsZero) && !this.Duration.IsZero && this.Deactivated == 0U;
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x000555D0 File Offset: 0x000537D0
		public uint Turns
		{
			get
			{
				Duration.Turns turnsVariant = this.Duration.TurnsVariant;
				if (turnsVariant == null)
				{
					return 0U;
				}
				return (uint)turnsVariant.NumTurn;
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06002BC4 RID: 11204 RVA: 0x000555E8 File Offset: 0x000537E8
		public bool ShouldShowTurns
		{
			get
			{
				return this.Info.master != null && !string.IsNullOrEmpty(this.Info.master.image) && this.IsActive && !this.Info.Invisible && this.Info.master.showTurn && this.Turns > 0U;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x00055654 File Offset: 0x00053854
		public bool ShouldShowStacks
		{
			get
			{
				return this.Info.master != null && !string.IsNullOrEmpty(this.Info.master.image) && this.IsActive && !this.Info.Invisible && this.Info.master.showStack && this.Stacks > 0U;
			}
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x000556BF File Offset: 0x000538BF
		public static StatusState Create(uint stacks, uint deactivated, Duration duration, StateList<uint> affectedFighterIndices, StatusInfo info)
		{
			return new StatusState(null)
			{
				Stacks = stacks,
				Deactivated = deactivated,
				Duration = duration,
				AffectedFighterIndices = affectedFighterIndices,
				Info = info
			};
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x000556EB File Offset: 0x000538EB
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06002BC8 RID: 11208 RVA: 0x000556F3 File Offset: 0x000538F3
		// (set) Token: 0x06002BC9 RID: 11209 RVA: 0x000556FB File Offset: 0x000538FB
		public StatusInfo Info { get; set; }

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06002BCA RID: 11210 RVA: 0x00055704 File Offset: 0x00053904
		// (set) Token: 0x06002BCB RID: 11211 RVA: 0x0005570C File Offset: 0x0005390C
		public StateList<uint> AffectedPlayerIndices { get; set; }

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x00055715 File Offset: 0x00053915
		// (set) Token: 0x06002BCD RID: 11213 RVA: 0x0005571D File Offset: 0x0005391D
		public StateList<uint> AffectedFighterIndices { get; set; }

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06002BCE RID: 11214 RVA: 0x00055726 File Offset: 0x00053926
		// (set) Token: 0x06002BCF RID: 11215 RVA: 0x0005572E File Offset: 0x0005392E
		public StateList<uint> AffectedCardIds { get; set; }

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06002BD0 RID: 11216 RVA: 0x00055737 File Offset: 0x00053937
		// (set) Token: 0x06002BD1 RID: 11217 RVA: 0x0005573F File Offset: 0x0005393F
		public Maybe<uint> SecretCardId { get; set; }

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06002BD2 RID: 11218 RVA: 0x00055748 File Offset: 0x00053948
		// (set) Token: 0x06002BD3 RID: 11219 RVA: 0x00055750 File Offset: 0x00053950
		public Maybe<uint> SecretCardPlayId { get; set; }

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06002BD4 RID: 11220 RVA: 0x00055759 File Offset: 0x00053959
		// (set) Token: 0x06002BD5 RID: 11221 RVA: 0x00055761 File Offset: 0x00053961
		public Maybe<Duration> Countdown { get; set; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06002BD6 RID: 11222 RVA: 0x0005576A File Offset: 0x0005396A
		// (set) Token: 0x06002BD7 RID: 11223 RVA: 0x00055772 File Offset: 0x00053972
		public Duration Duration { get; set; }

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06002BD8 RID: 11224 RVA: 0x0005577B File Offset: 0x0005397B
		// (set) Token: 0x06002BD9 RID: 11225 RVA: 0x00055783 File Offset: 0x00053983
		public ushort MaxDuration { get; set; }

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06002BDA RID: 11226 RVA: 0x0005578C File Offset: 0x0005398C
		// (set) Token: 0x06002BDB RID: 11227 RVA: 0x00055794 File Offset: 0x00053994
		public uint Deactivated { get; set; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06002BDC RID: 11228 RVA: 0x0005579D File Offset: 0x0005399D
		// (set) Token: 0x06002BDD RID: 11229 RVA: 0x000557A5 File Offset: 0x000539A5
		public uint Stacks { get; set; }

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06002BDE RID: 11230 RVA: 0x000557AE File Offset: 0x000539AE
		// (set) Token: 0x06002BDF RID: 11231 RVA: 0x000557B6 File Offset: 0x000539B6
		public uint MaxStacks { get; set; }

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06002BE0 RID: 11232 RVA: 0x000557BF File Offset: 0x000539BF
		// (set) Token: 0x06002BE1 RID: 11233 RVA: 0x000557C7 File Offset: 0x000539C7
		public uint Custom1 { get; set; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06002BE2 RID: 11234 RVA: 0x000557D0 File Offset: 0x000539D0
		// (set) Token: 0x06002BE3 RID: 11235 RVA: 0x000557D8 File Offset: 0x000539D8
		public uint Custom2 { get; set; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06002BE4 RID: 11236 RVA: 0x000557E1 File Offset: 0x000539E1
		// (set) Token: 0x06002BE5 RID: 11237 RVA: 0x000557E9 File Offset: 0x000539E9
		public uint Custom3 { get; set; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06002BE6 RID: 11238 RVA: 0x000557F2 File Offset: 0x000539F2
		// (set) Token: 0x06002BE7 RID: 11239 RVA: 0x000557FA File Offset: 0x000539FA
		public uint Layer { get; set; }

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x00055803 File Offset: 0x00053A03
		// (set) Token: 0x06002BE9 RID: 11241 RVA: 0x0005580B File Offset: 0x00053A0B
		public uint Counter { get; set; }

		// Token: 0x06002BEA RID: 11242 RVA: 0x00055814 File Offset: 0x00053A14
		public StatusState(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Info = new StatusInfo(this.Path.GetNested(0U));
			this.AffectedPlayerIndices = new StateList<uint>(this.Path.GetNested(1U), null);
			this.AffectedFighterIndices = new StateList<uint>(this.Path.GetNested(2U), null);
			this.AffectedCardIds = new StateList<uint>(this.Path.GetNested(13U), null);
			this.SecretCardId = new Maybe<uint>(this.Path.GetNested(3U));
			this.SecretCardPlayId = new Maybe<uint>(this.Path.GetNested(4U));
			this.Countdown = new Maybe<Duration>(this.Path.GetNested(5U));
			this.Duration = new Duration(this.Path.GetNested(6U));
		}

		// Token: 0x140001EA RID: 490
		// (add) Token: 0x06002BEB RID: 11243 RVA: 0x000558F4 File Offset: 0x00053AF4
		// (remove) Token: 0x06002BEC RID: 11244 RVA: 0x00055928 File Offset: 0x00053B28
		public static event EventHandler<FieldUpdateEventArgs<StatusInfo, StatusState>> OnInfoUpdate;

		// Token: 0x140001EB RID: 491
		// (add) Token: 0x06002BED RID: 11245 RVA: 0x0005595C File Offset: 0x00053B5C
		// (remove) Token: 0x06002BEE RID: 11246 RVA: 0x00055990 File Offset: 0x00053B90
		public static event EventHandler<FieldUpdateEventArgs<StateList<uint>, StatusState>> OnAffectedPlayerIndicesUpdate;

		// Token: 0x140001EC RID: 492
		// (add) Token: 0x06002BEF RID: 11247 RVA: 0x000559C4 File Offset: 0x00053BC4
		// (remove) Token: 0x06002BF0 RID: 11248 RVA: 0x000559F8 File Offset: 0x00053BF8
		public static event EventHandler<FieldUpdateEventArgs<StateList<uint>, StatusState>> OnAffectedFighterIndicesUpdate;

		// Token: 0x140001ED RID: 493
		// (add) Token: 0x06002BF1 RID: 11249 RVA: 0x00055A2C File Offset: 0x00053C2C
		// (remove) Token: 0x06002BF2 RID: 11250 RVA: 0x00055A60 File Offset: 0x00053C60
		public static event EventHandler<FieldUpdateEventArgs<StateList<uint>, StatusState>> OnAffectedCardIdsUpdate;

		// Token: 0x140001EE RID: 494
		// (add) Token: 0x06002BF3 RID: 11251 RVA: 0x00055A94 File Offset: 0x00053C94
		// (remove) Token: 0x06002BF4 RID: 11252 RVA: 0x00055AC8 File Offset: 0x00053CC8
		public static event EventHandler<FieldUpdateEventArgs<Maybe<uint>, StatusState>> OnSecretCardIdUpdate;

		// Token: 0x140001EF RID: 495
		// (add) Token: 0x06002BF5 RID: 11253 RVA: 0x00055AFC File Offset: 0x00053CFC
		// (remove) Token: 0x06002BF6 RID: 11254 RVA: 0x00055B30 File Offset: 0x00053D30
		public static event EventHandler<FieldUpdateEventArgs<Maybe<uint>, StatusState>> OnSecretCardPlayIdUpdate;

		// Token: 0x140001F0 RID: 496
		// (add) Token: 0x06002BF7 RID: 11255 RVA: 0x00055B64 File Offset: 0x00053D64
		// (remove) Token: 0x06002BF8 RID: 11256 RVA: 0x00055B98 File Offset: 0x00053D98
		public static event EventHandler<FieldUpdateEventArgs<Maybe<Duration>, StatusState>> OnCountdownUpdate;

		// Token: 0x140001F1 RID: 497
		// (add) Token: 0x06002BF9 RID: 11257 RVA: 0x00055BCC File Offset: 0x00053DCC
		// (remove) Token: 0x06002BFA RID: 11258 RVA: 0x00055C00 File Offset: 0x00053E00
		public static event EventHandler<FieldUpdateEventArgs<Duration, StatusState>> OnDurationUpdate;

		// Token: 0x140001F2 RID: 498
		// (add) Token: 0x06002BFB RID: 11259 RVA: 0x00055C34 File Offset: 0x00053E34
		// (remove) Token: 0x06002BFC RID: 11260 RVA: 0x00055C68 File Offset: 0x00053E68
		public static event EventHandler<FieldUpdateEventArgs<ushort, StatusState>> OnMaxDurationUpdate;

		// Token: 0x140001F3 RID: 499
		// (add) Token: 0x06002BFD RID: 11261 RVA: 0x00055C9C File Offset: 0x00053E9C
		// (remove) Token: 0x06002BFE RID: 11262 RVA: 0x00055CD0 File Offset: 0x00053ED0
		public static event EventHandler<FieldUpdateEventArgs<uint, StatusState>> OnDeactivatedUpdate;

		// Token: 0x140001F4 RID: 500
		// (add) Token: 0x06002BFF RID: 11263 RVA: 0x00055D04 File Offset: 0x00053F04
		// (remove) Token: 0x06002C00 RID: 11264 RVA: 0x00055D38 File Offset: 0x00053F38
		public static event EventHandler<FieldUpdateEventArgs<uint, StatusState>> OnStacksUpdate;

		// Token: 0x140001F5 RID: 501
		// (add) Token: 0x06002C01 RID: 11265 RVA: 0x00055D6C File Offset: 0x00053F6C
		// (remove) Token: 0x06002C02 RID: 11266 RVA: 0x00055DA0 File Offset: 0x00053FA0
		public static event EventHandler<FieldUpdateEventArgs<uint, StatusState>> OnMaxStacksUpdate;

		// Token: 0x140001F6 RID: 502
		// (add) Token: 0x06002C03 RID: 11267 RVA: 0x00055DD4 File Offset: 0x00053FD4
		// (remove) Token: 0x06002C04 RID: 11268 RVA: 0x00055E08 File Offset: 0x00054008
		public static event EventHandler<FieldUpdateEventArgs<uint, StatusState>> OnCustom1Update;

		// Token: 0x140001F7 RID: 503
		// (add) Token: 0x06002C05 RID: 11269 RVA: 0x00055E3C File Offset: 0x0005403C
		// (remove) Token: 0x06002C06 RID: 11270 RVA: 0x00055E70 File Offset: 0x00054070
		public static event EventHandler<FieldUpdateEventArgs<uint, StatusState>> OnCustom2Update;

		// Token: 0x140001F8 RID: 504
		// (add) Token: 0x06002C07 RID: 11271 RVA: 0x00055EA4 File Offset: 0x000540A4
		// (remove) Token: 0x06002C08 RID: 11272 RVA: 0x00055ED8 File Offset: 0x000540D8
		public static event EventHandler<FieldUpdateEventArgs<uint, StatusState>> OnCustom3Update;

		// Token: 0x140001F9 RID: 505
		// (add) Token: 0x06002C09 RID: 11273 RVA: 0x00055F0C File Offset: 0x0005410C
		// (remove) Token: 0x06002C0A RID: 11274 RVA: 0x00055F40 File Offset: 0x00054140
		public static event EventHandler<FieldUpdateEventArgs<uint, StatusState>> OnLayerUpdate;

		// Token: 0x140001FA RID: 506
		// (add) Token: 0x06002C0B RID: 11275 RVA: 0x00055F74 File Offset: 0x00054174
		// (remove) Token: 0x06002C0C RID: 11276 RVA: 0x00055FA8 File Offset: 0x000541A8
		public static event EventHandler<FieldUpdateEventArgs<uint, StatusState>> OnCounterUpdate;

		// Token: 0x06002C0D RID: 11277 RVA: 0x00055FDB File Offset: 0x000541DB
		public static void ClearInfoUpdateHandlers()
		{
			StatusState.OnInfoUpdate = null;
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x00055FE3 File Offset: 0x000541E3
		public static void ClearAffectedPlayerIndicesUpdateHandlers()
		{
			StatusState.OnAffectedPlayerIndicesUpdate = null;
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x00055FEB File Offset: 0x000541EB
		public static void ClearAffectedFighterIndicesUpdateHandlers()
		{
			StatusState.OnAffectedFighterIndicesUpdate = null;
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x00055FF3 File Offset: 0x000541F3
		public static void ClearAffectedCardIdsUpdateHandlers()
		{
			StatusState.OnAffectedCardIdsUpdate = null;
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x00055FFB File Offset: 0x000541FB
		public static void ClearSecretCardIdUpdateHandlers()
		{
			StatusState.OnSecretCardIdUpdate = null;
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x00056003 File Offset: 0x00054203
		public static void ClearSecretCardPlayIdUpdateHandlers()
		{
			StatusState.OnSecretCardPlayIdUpdate = null;
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x0005600B File Offset: 0x0005420B
		public static void ClearCountdownUpdateHandlers()
		{
			StatusState.OnCountdownUpdate = null;
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x00056013 File Offset: 0x00054213
		public static void ClearDurationUpdateHandlers()
		{
			StatusState.OnDurationUpdate = null;
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x0005601B File Offset: 0x0005421B
		public static void ClearMaxDurationUpdateHandlers()
		{
			StatusState.OnMaxDurationUpdate = null;
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x00056023 File Offset: 0x00054223
		public static void ClearDeactivatedUpdateHandlers()
		{
			StatusState.OnDeactivatedUpdate = null;
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x0005602B File Offset: 0x0005422B
		public static void ClearStacksUpdateHandlers()
		{
			StatusState.OnStacksUpdate = null;
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x00056033 File Offset: 0x00054233
		public static void ClearMaxStacksUpdateHandlers()
		{
			StatusState.OnMaxStacksUpdate = null;
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x0005603B File Offset: 0x0005423B
		public static void ClearCustom1UpdateHandlers()
		{
			StatusState.OnCustom1Update = null;
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x00056043 File Offset: 0x00054243
		public static void ClearCustom2UpdateHandlers()
		{
			StatusState.OnCustom2Update = null;
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x0005604B File Offset: 0x0005424B
		public static void ClearCustom3UpdateHandlers()
		{
			StatusState.OnCustom3Update = null;
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x00056053 File Offset: 0x00054253
		public static void ClearLayerUpdateHandlers()
		{
			StatusState.OnLayerUpdate = null;
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x0005605B File Offset: 0x0005425B
		public static void ClearCounterUpdateHandlers()
		{
			StatusState.OnCounterUpdate = null;
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x00056064 File Offset: 0x00054264
		public static void ClearUpdateHandlers()
		{
			StatusState.OnInfoUpdate = null;
			StatusState.OnAffectedPlayerIndicesUpdate = null;
			StatusState.OnAffectedFighterIndicesUpdate = null;
			StatusState.OnAffectedCardIdsUpdate = null;
			StatusState.OnSecretCardIdUpdate = null;
			StatusState.OnSecretCardPlayIdUpdate = null;
			StatusState.OnCountdownUpdate = null;
			StatusState.OnDurationUpdate = null;
			StatusState.OnMaxDurationUpdate = null;
			StatusState.OnDeactivatedUpdate = null;
			StatusState.OnStacksUpdate = null;
			StatusState.OnMaxStacksUpdate = null;
			StatusState.OnCustom1Update = null;
			StatusState.OnCustom2Update = null;
			StatusState.OnCustom3Update = null;
			StatusState.OnLayerUpdate = null;
			StatusState.OnCounterUpdate = null;
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x000560D7 File Offset: 0x000542D7
		public static StatusState Deserialize(IReader reader, Path path = null)
		{
			StatusState statusState = new StatusState(path);
			statusState.Replace(reader, false);
			return statusState;
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x000560E8 File Offset: 0x000542E8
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
				return new WireType?(WireType.Varint);
			case 8U:
				return new WireType?(WireType.Varint);
			case 9U:
				return new WireType?(WireType.Varint);
			case 10U:
				return new WireType?(WireType.Varint);
			case 11U:
				return new WireType?(WireType.Varint);
			case 12U:
				return new WireType?(WireType.Varint);
			case 13U:
				return new WireType?(WireType.Sized);
			case 14U:
				return new WireType?(WireType.Varint);
			case 15U:
				return new WireType?(WireType.Varint);
			case 16U:
				return new WireType?(WireType.Varint);
			default:
				return null;
			}
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x000561C4 File Offset: 0x000543C4
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return this.Info;
			case 1U:
				return this.AffectedPlayerIndices;
			case 2U:
				return this.AffectedFighterIndices;
			case 3U:
				return this.SecretCardId;
			case 4U:
				return this.SecretCardPlayId;
			case 5U:
				return this.Countdown;
			case 6U:
				return this.Duration;
			case 13U:
				return this.AffectedCardIds;
			}
			return null;
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x0005624C File Offset: 0x0005444C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Info = this.MaybeNotify<StatusInfo>(0U, StatusInfo.Deserialize(reader, this.Path.GetNested(0U)), this.Info, StatusState.OnInfoUpdate, shouldNotify);
				return;
			case 1U:
				this.AffectedPlayerIndices = this.MaybeNotify<StateList<uint>>(1U, StateList<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.AffectedPlayerIndices, StatusState.OnAffectedPlayerIndicesUpdate, shouldNotify);
				return;
			case 2U:
				this.AffectedFighterIndices = this.MaybeNotify<StateList<uint>>(2U, StateList<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.AffectedFighterIndices, StatusState.OnAffectedFighterIndicesUpdate, shouldNotify);
				return;
			case 3U:
				this.SecretCardId = this.MaybeNotify<Maybe<uint>>(3U, Maybe<uint>.Deserialize(reader, this.Path.GetNested(3U)), this.SecretCardId, StatusState.OnSecretCardIdUpdate, shouldNotify);
				return;
			case 4U:
				this.SecretCardPlayId = this.MaybeNotify<Maybe<uint>>(4U, Maybe<uint>.Deserialize(reader, this.Path.GetNested(4U)), this.SecretCardPlayId, StatusState.OnSecretCardPlayIdUpdate, shouldNotify);
				return;
			case 5U:
				this.Countdown = this.MaybeNotify<Maybe<Duration>>(5U, Maybe<Duration>.Deserialize(reader, this.Path.GetNested(5U)), this.Countdown, StatusState.OnCountdownUpdate, shouldNotify);
				return;
			case 6U:
				this.Duration = this.MaybeNotify<Duration>(6U, Duration.Deserialize(reader, this.Path.GetNested(6U)), this.Duration, StatusState.OnDurationUpdate, shouldNotify);
				return;
			case 7U:
				this.Deactivated = this.MaybeNotify<uint>(7U, reader.ReadUInt32(), this.Deactivated, StatusState.OnDeactivatedUpdate, shouldNotify);
				return;
			case 8U:
				this.Stacks = this.MaybeNotify<uint>(8U, reader.ReadUInt32(), this.Stacks, StatusState.OnStacksUpdate, shouldNotify);
				return;
			case 9U:
				this.Custom1 = this.MaybeNotify<uint>(9U, reader.ReadUInt32(), this.Custom1, StatusState.OnCustom1Update, shouldNotify);
				return;
			case 10U:
				this.Custom2 = this.MaybeNotify<uint>(10U, reader.ReadUInt32(), this.Custom2, StatusState.OnCustom2Update, shouldNotify);
				return;
			case 11U:
				this.Custom3 = this.MaybeNotify<uint>(11U, reader.ReadUInt32(), this.Custom3, StatusState.OnCustom3Update, shouldNotify);
				return;
			case 12U:
				this.Layer = this.MaybeNotify<uint>(12U, reader.ReadUInt32(), this.Layer, StatusState.OnLayerUpdate, shouldNotify);
				return;
			case 13U:
				this.AffectedCardIds = this.MaybeNotify<StateList<uint>>(13U, StateList<uint>.Deserialize(reader, this.Path.GetNested(13U)), this.AffectedCardIds, StatusState.OnAffectedCardIdsUpdate, shouldNotify);
				return;
			case 14U:
				this.Counter = this.MaybeNotify<uint>(14U, reader.ReadUInt32(), this.Counter, StatusState.OnCounterUpdate, shouldNotify);
				return;
			case 15U:
				this.MaxStacks = this.MaybeNotify<uint>(15U, reader.ReadUInt32(), this.MaxStacks, StatusState.OnMaxStacksUpdate, shouldNotify);
				return;
			case 16U:
				this.MaxDuration = this.MaybeNotify<ushort>(16U, reader.ReadUInt16(), this.MaxDuration, StatusState.OnMaxDurationUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x0005654C File Offset: 0x0005474C
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, StatusState>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, StatusState> e = new FieldUpdateEventArgs<TValue, StatusState>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
