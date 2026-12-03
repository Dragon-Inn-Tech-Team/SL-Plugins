using CustomCommands.Core;
using CustomCommands.Core.Event;
using CustomCommands.Features.CustomEvents.Events;
using LabApi.Events.Arguments.ObjectiveEvents;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.Scp0492Events;
using LabApi.Events.Arguments.Scp049Events;
using LabApi.Events.Arguments.Scp079Events;
using LabApi.Events.Arguments.Scp096Events;
using LabApi.Events.Arguments.Scp106Events;
using LabApi.Events.Arguments.Scp127Events;
using LabApi.Events.Arguments.Scp173Events;
using LabApi.Events.Arguments.Scp3114Events;
using LabApi.Events.Arguments.Scp914Events;
using LabApi.Events.Arguments.Scp939Events;
using LabApi.Events.Arguments.ScpEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Arguments.WarheadEvents;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using MapGeneration;
using System.Collections.Generic;
using System.Linq;

namespace CustomCommands.Features.CustomEvents
{
	public class EventManager : CustomFeatureBase
	{
		private static Dictionary<string, CustomEventRound> EventHandlers = new Dictionary<string, CustomEventRound>()
		{
			{ "none", null },
			{ "hideandseek", new HideAndSeek() },
			{ "oitc", new OneInTheChamber() },
			{ "infection", new SCPInfection() },
			{ "tdm", new TeamDeathMatch() },
			{ "potato", new HotPotato() },
			{ "murder", new Murder() }
		};

		private static KeyValuePair<string, CustomEventRound> QueuedEvent = new KeyValuePair<string, CustomEventRound>("none", null);
		public static bool EventInProgress => CurrentEvent.Value == null && Round.IsRoundInProgress;
		private static KeyValuePair<string, CustomEventRound> CurrentEvent;
		private static string CurrentEventName;

		public EventManager(bool configSetting) : base(configSetting)
		{
		}

		public static bool QueueEvent(string type)
		{
			if (EventHandlers.ContainsKey(type))
			{
				QueuedEvent = new KeyValuePair<string, CustomEventRound>(type, EventHandlers[type]);

				return true;
			}
			return false;
		}

		public static void StartEvent()
		{
			if (QueuedEvent.Value != null)
			{
				//Server.SendBroadcast($"The {QueuedEvent.Value.Key} event will run this round", 5);

				//Round.IsLobbyLocked = true;
				CurrentEvent = QueuedEvent;

				//MEC.Timing.CallDelayed(15f, () =>
				//{
				//	Round.IsLobbyLocked = false;
				//});

				QueuedEvent = EventHandlers.First();
			}
			else
				CurrentEvent = EventHandlers.First();
		}

		public override void OnServerMapGenerating(MapGeneratingEventArgs ev)
		{
			StartEvent();

			CurrentEvent.Value?.OnServerMapGenerating(ev);
		}
		

		public static Room GetRandomRoom(params RoomName[] rooms)
		{
			var roomIndex = 0;
			if (rooms.Length > 1)
				roomIndex = new System.Random().Next(rooms.Length);

			return Room.Get(rooms[roomIndex]).First();
		}

		public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
		{
			if(!Round.IsRoundStarted && CurrentEvent.Value != null)
				ev.Player.SendBroadcast($"The {CurrentEvent.Key} event is running this round", 5);

			CurrentEvent.Value?.OnPlayerJoined(ev);
		}

		public override void OnServerWaitingForPlayers() => CurrentEvent.Value?.OnServerWaitingForPlayers();
		public override void OnObjectiveCompleting(ObjectiveCompletingBaseEventArgs ev) => CurrentEvent.Value?.OnObjectiveCompleting(ev);
		public override void OnObjectiveCompleted(ObjectiveCompletedBaseEventArgs ev) => CurrentEvent.Value?.OnObjectiveCompleted(ev);
		public override void OnObjectiveKillingEnemyCompleting(EnemyKillingObjectiveEventArgs ev) => CurrentEvent.Value?.OnObjectiveKillingEnemyCompleting(ev);
		public override void OnObjectiveKilledEnemyCompleted(EnemyKilledObjectiveEventArgs ev) => CurrentEvent.Value?.OnObjectiveKilledEnemyCompleted(ev);
		public override void OnObjectiveEscapingCompleting(EscapingObjectiveEventArgs ev) => CurrentEvent.Value?.OnObjectiveEscapingCompleting(ev);
		public override void OnObjectiveEscapedCompleted(EscapedObjectiveEventArgs ev) => CurrentEvent.Value?.OnObjectiveEscapedCompleted(ev);
		public override void OnObjectiveActivatingGeneratorCompleting(GeneratorActivatingObjectiveEventArgs ev) => CurrentEvent.Value?.OnObjectiveActivatingGeneratorCompleting(ev);
		public override void OnObjectiveActivatedGeneratorCompleted(GeneratorActivatedObjectiveEventArgs ev) => CurrentEvent.Value?.OnObjectiveActivatedGeneratorCompleted(ev);
		public override void OnObjectiveDamagingScpCompleting(ScpDamagingObjectiveEventArgs ev) => CurrentEvent.Value?.OnObjectiveDamagingScpCompleting(ev);
		public override void OnObjectiveDamagedScpCompleted(ScpDamagedObjectiveEventArgs ev) => CurrentEvent.Value?.OnObjectiveDamagedScpCompleted(ev);
		public override void OnObjectivePickingScpItemCompleting(ScpItemPickingObjectiveEventArgs ev) => CurrentEvent.Value?.OnObjectivePickingScpItemCompleting(ev);
		public override void OnObjectivePickedScpItemCompleted(ScpItemPickedObjectiveEventArgs ev) => CurrentEvent.Value?.OnObjectivePickedScpItemCompleted(ev);
		public override void OnPlayerLeft(PlayerLeftEventArgs ev) => CurrentEvent.Value?.OnPlayerLeft(ev);
		public override void OnPlayerReceivingVoiceMessage(PlayerReceivingVoiceMessageEventArgs ev) => CurrentEvent.Value?.OnPlayerReceivingVoiceMessage(ev);
		public override void OnPlayerSendingVoiceMessage(PlayerSendingVoiceMessageEventArgs ev) => CurrentEvent.Value?.OnPlayerSendingVoiceMessage(ev);
		public override void OnPlayerPreAuthenticating(PlayerPreAuthenticatingEventArgs ev) => CurrentEvent.Value?.OnPlayerPreAuthenticating(ev);
		public override void OnPlayerPreAuthenticated(PlayerPreAuthenticatedEventArgs ev) => CurrentEvent.Value?.OnPlayerPreAuthenticated(ev);
		public override void OnPlayerUsingIntercom(PlayerUsingIntercomEventArgs ev) => CurrentEvent.Value?.OnPlayerUsingIntercom(ev);
		public override void OnPlayerUsedIntercom(PlayerUsedIntercomEventArgs ev) => CurrentEvent.Value?.OnPlayerUsedIntercom(ev);
		public override void OnPlayerBanning(PlayerBanningEventArgs ev) => CurrentEvent.Value?.OnPlayerBanning(ev);
		public override void OnPlayerBanned(PlayerBannedEventArgs ev) => CurrentEvent.Value?.OnPlayerBanned(ev);
		public override void OnPlayerKicking(PlayerKickingEventArgs ev) => CurrentEvent.Value?.OnPlayerKicking(ev);
		public override void OnPlayerKicked(PlayerKickedEventArgs ev) => CurrentEvent.Value?.OnPlayerKicked(ev);
		public override void OnPlayerMuting(PlayerMutingEventArgs ev) => CurrentEvent.Value?.OnPlayerMuting(ev);
		public override void OnPlayerMuted(PlayerMutedEventArgs ev) => CurrentEvent.Value?.OnPlayerMuted(ev);
		public override void OnPlayerUnmuting(PlayerUnmutingEventArgs ev) => CurrentEvent.Value?.OnPlayerUnmuting(ev);
		public override void OnPlayerUnmuted(PlayerUnmutedEventArgs ev) => CurrentEvent.Value?.OnPlayerUnmuted(ev);
		public override void OnPlayerReportingCheater(PlayerReportingCheaterEventArgs ev) => CurrentEvent.Value?.OnPlayerReportingCheater(ev);
		public override void OnPlayerReportedCheater(PlayerReportedCheaterEventArgs ev) => CurrentEvent.Value?.OnPlayerReportedCheater(ev);
		public override void OnPlayerReportingPlayer(PlayerReportingPlayerEventArgs ev) => CurrentEvent.Value?.OnPlayerReportingPlayer(ev);
		public override void OnPlayerReportedPlayer(PlayerReportedPlayerEventArgs ev) => CurrentEvent.Value?.OnPlayerReportedPlayer(ev);
		public override void OnPlayerTogglingNoclip(PlayerTogglingNoclipEventArgs ev) => CurrentEvent.Value?.OnPlayerTogglingNoclip(ev);
		public override void OnPlayerToggledNoclip(PlayerToggledNoclipEventArgs ev) => CurrentEvent.Value?.OnPlayerToggledNoclip(ev);
		public override void OnPlayerRequestingRaPlayerList(PlayerRequestingRaPlayerListEventArgs ev) => CurrentEvent.Value?.OnPlayerRequestingRaPlayerList(ev);
		public override void OnPlayerRequestedRaPlayerList(PlayerRequestedRaPlayerListEventArgs ev) => CurrentEvent.Value?.OnPlayerRequestedRaPlayerList(ev);
		public override void OnPlayerRaPlayerListAddingPlayer(PlayerRaPlayerListAddingPlayerEventArgs ev) => CurrentEvent.Value?.OnPlayerRaPlayerListAddingPlayer(ev);
		public override void OnPlayerRaPlayerListAddedPlayer(PlayerRaPlayerListAddedPlayerEventArgs ev) => CurrentEvent.Value?.OnPlayerRaPlayerListAddedPlayer(ev);
		public override void OnPlayerRequestedCustomRaInfo(PlayerRequestedCustomRaInfoEventArgs ev) => CurrentEvent.Value?.OnPlayerRequestedCustomRaInfo(ev);
		public override void OnPlayerRequestingRaPlayersInfo(PlayerRequestingRaPlayersInfoEventArgs ev) => CurrentEvent.Value?.OnPlayerRequestingRaPlayersInfo(ev);
		public override void OnPlayerRequestedRaPlayersInfo(PlayerRequestedRaPlayersInfoEventArgs ev) => CurrentEvent.Value?.OnPlayerRequestedRaPlayersInfo(ev);
		public override void OnPlayerRequestingRaPlayerInfo(PlayerRequestingRaPlayerInfoEventArgs ev) => CurrentEvent.Value?.OnPlayerRequestingRaPlayerInfo(ev);
		public override void OnPlayerRequestedRaPlayerInfo(PlayerRequestedRaPlayerInfoEventArgs ev) => CurrentEvent.Value?.OnPlayerRequestedRaPlayerInfo(ev);
		public override void OnPlayerChangingBadgeVisibility(PlayerChangingBadgeVisibilityEventArgs ev) => CurrentEvent.Value?.OnPlayerChangingBadgeVisibility(ev);
		public override void OnPlayerChangedBadgeVisibility(PlayerChangedBadgeVisibilityEventArgs ev) => CurrentEvent.Value?.OnPlayerChangedBadgeVisibility(ev);
		public override void OnPlayerChangingNickname(PlayerChangingNicknameEventArgs ev) => CurrentEvent.Value?.OnPlayerChangingNickname(ev);
		public override void OnPlayerChangedNickname(PlayerChangedNicknameEventArgs ev) => CurrentEvent.Value?.OnPlayerChangedNickname(ev);
		public override void OnPlayerGroupChanging(PlayerGroupChangingEventArgs ev) => CurrentEvent.Value?.OnPlayerGroupChanging(ev);
		public override void OnPlayerGroupChanged(PlayerGroupChangedEventArgs ev) => CurrentEvent.Value?.OnPlayerGroupChanged(ev);
		public override void OnPlayerUpdatingEffect(PlayerEffectUpdatingEventArgs ev) => CurrentEvent.Value?.OnPlayerUpdatingEffect(ev);
		public override void OnPlayerUpdatedEffect(PlayerEffectUpdatedEventArgs ev) => CurrentEvent.Value?.OnPlayerUpdatedEffect(ev);
		public override void OnPlayerDying(PlayerDyingEventArgs ev) => CurrentEvent.Value?.OnPlayerDying(ev);
		public override void OnPlayerDeath(PlayerDeathEventArgs ev) => CurrentEvent.Value?.OnPlayerDeath(ev);
		public override void OnPlayerHurting(PlayerHurtingEventArgs ev) => CurrentEvent.Value?.OnPlayerHurting(ev);
		public override void OnPlayerHurt(PlayerHurtEventArgs ev) => CurrentEvent.Value?.OnPlayerHurt(ev);
		public override void OnPlayerChangingRole(PlayerChangingRoleEventArgs ev) => CurrentEvent.Value?.OnPlayerChangingRole(ev);
		public override void OnPlayerChangedRole(PlayerChangedRoleEventArgs ev) => CurrentEvent.Value?.OnPlayerChangedRole(ev);
		public override void OnPlayerCuffing(PlayerCuffingEventArgs ev) => CurrentEvent.Value?.OnPlayerCuffing(ev);
		public override void OnPlayerCuffed(PlayerCuffedEventArgs ev) => CurrentEvent.Value?.OnPlayerCuffed(ev);
		public override void OnPlayerUncuffing(PlayerUncuffingEventArgs ev) => CurrentEvent.Value?.OnPlayerUncuffing(ev);
		public override void OnPlayerUncuffed(PlayerUncuffedEventArgs ev) => CurrentEvent.Value?.OnPlayerUncuffed(ev);
		public override void OnPlayerReceivingLoadout(PlayerReceivingLoadoutEventArgs ev) => CurrentEvent.Value?.OnPlayerReceivingLoadout(ev);
		public override void OnPlayerReceivedLoadout(PlayerReceivedLoadoutEventArgs ev) => CurrentEvent.Value?.OnPlayerReceivedLoadout(ev);
		public override void OnPlayerSpawning(PlayerSpawningEventArgs ev) => CurrentEvent.Value?.OnPlayerSpawning(ev);
		public override void OnPlayerSpawned(PlayerSpawnedEventArgs ev) => CurrentEvent.Value?.OnPlayerSpawned(ev);
		public override void OnPlayerChangingItem(PlayerChangingItemEventArgs ev) => CurrentEvent.Value?.OnPlayerChangingItem(ev);
		public override void OnPlayerChangedItem(PlayerChangedItemEventArgs ev) => CurrentEvent.Value?.OnPlayerChangedItem(ev);
		public override void OnPlayerDroppingAmmo(PlayerDroppingAmmoEventArgs ev) => CurrentEvent.Value?.OnPlayerDroppingAmmo(ev);
		public override void OnPlayerDroppedAmmo(PlayerDroppedAmmoEventArgs ev) => CurrentEvent.Value?.OnPlayerDroppedAmmo(ev);
		public override void OnPlayerDroppingItem(PlayerDroppingItemEventArgs ev) => CurrentEvent.Value?.OnPlayerDroppingItem(ev);
		public override void OnPlayerDroppedItem(PlayerDroppedItemEventArgs ev) => CurrentEvent.Value?.OnPlayerDroppedItem(ev);
		public override void OnPlayerPickingUpAmmo(PlayerPickingUpAmmoEventArgs ev) => CurrentEvent.Value?.OnPlayerPickingUpAmmo(ev);
		public override void OnPlayerPickedUpAmmo(PlayerPickedUpAmmoEventArgs ev) => CurrentEvent.Value?.OnPlayerPickedUpAmmo(ev);
		public override void OnPlayerPickingUpArmor(PlayerPickingUpArmorEventArgs ev) => CurrentEvent.Value?.OnPlayerPickingUpArmor(ev);
		public override void OnPlayerPickedUpArmor(PlayerPickedUpArmorEventArgs ev) => CurrentEvent.Value?.OnPlayerPickedUpArmor(ev);
		public override void OnPlayerPickingUpItem(PlayerPickingUpItemEventArgs ev) => CurrentEvent.Value?.OnPlayerPickingUpItem(ev);
		public override void OnPlayerPickedUpItem(PlayerPickedUpItemEventArgs ev) => CurrentEvent.Value?.OnPlayerPickedUpItem(ev);
		public override void OnPlayerPickingUpScp330(PlayerPickingUpScp330EventArgs ev) => CurrentEvent.Value?.OnPlayerPickingUpScp330(ev);
		public override void OnPlayerPickedUpScp330(PlayerPickedUpScp330EventArgs ev) => CurrentEvent.Value?.OnPlayerPickedUpScp330(ev);
		public override void OnPlayerSearchedAmmo(PlayerSearchedAmmoEventArgs ev) => CurrentEvent.Value?.OnPlayerSearchedAmmo(ev);
		public override void OnPlayerSearchingArmor(PlayerSearchingArmorEventArgs ev) => CurrentEvent.Value?.OnPlayerSearchingArmor(ev);
		public override void OnPlayerSearchedArmor(PlayerSearchedArmorEventArgs ev) => CurrentEvent.Value?.OnPlayerSearchedArmor(ev);
		public override void OnPlayerSearchingPickup(PlayerSearchingPickupEventArgs ev) => CurrentEvent.Value?.OnPlayerSearchingPickup(ev);
		public override void OnPlayerInteractedToy(PlayerInteractedToyEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractedToy(ev);
		public override void OnPlayerSearchedPickup(PlayerSearchedPickupEventArgs ev) => CurrentEvent.Value?.OnPlayerSearchedPickup(ev);
		public override void OnPlayerSearchingAmmo(PlayerSearchingAmmoEventArgs ev) => CurrentEvent.Value?.OnPlayerSearchingAmmo(ev);
		public override void OnPlayerThrowingItem(PlayerThrowingItemEventArgs ev) => CurrentEvent.Value?.OnPlayerThrowingItem(ev);
		public override void OnPlayerThrewItem(PlayerThrewItemEventArgs ev) => CurrentEvent.Value?.OnPlayerThrewItem(ev);
		public override void OnPlayerThrowingProjectile(PlayerThrowingProjectileEventArgs ev) => CurrentEvent.Value?.OnPlayerThrowingProjectile(ev);
		public override void OnPlayerThrewProjectile(PlayerThrewProjectileEventArgs ev) => CurrentEvent.Value?.OnPlayerThrewProjectile(ev);
		public override void OnPlayerInspectingKeycard(PlayerInspectingKeycardEventArgs ev) => CurrentEvent.Value?.OnPlayerInspectingKeycard(ev);
		public override void OnPlayerInspectedKeycard(PlayerInspectedKeycardEventArgs ev) => CurrentEvent.Value?.OnPlayerInspectedKeycard(ev);
		public override void OnPlayerSpinningRevolver(PlayerSpinningRevolverEventArgs ev) => CurrentEvent.Value?.OnPlayerSpinningRevolver(ev);
		public override void OnPlayerSpinnedRevolver(PlayerSpinnedRevolverEventArgs ev) => CurrentEvent.Value?.OnPlayerSpinnedRevolver(ev);
		public override void OnPlayerToggledDisruptorFiringMode(PlayerToggledDisruptorFiringModeEventArgs ev) => CurrentEvent.Value?.OnPlayerToggledDisruptorFiringMode(ev);
		public override void OnPlayerInspectingItem(PlayerInspectingItemEventArgs ev) => CurrentEvent.Value?.OnPlayerInspectingItem(ev);
		public override void OnPlayerInspectedItem(PlayerInspectedItemEventArgs ev) => CurrentEvent.Value?.OnPlayerInspectedItem(ev);
		public override void OnPlayerUsingItem(PlayerUsingItemEventArgs ev) => CurrentEvent.Value?.OnPlayerUsingItem(ev);
		public override void OnPlayerUsedItem(PlayerUsedItemEventArgs ev) => CurrentEvent.Value?.OnPlayerUsedItem(ev);
		public override void OnPlayerItemUsageEffectsApplying(PlayerItemUsageEffectsApplyingEventArgs ev) => CurrentEvent.Value?.OnPlayerItemUsageEffectsApplying(ev);
		public override void OnPlayerUsingRadio(PlayerUsingRadioEventArgs ev) => CurrentEvent.Value?.OnPlayerUsingRadio(ev);
		public override void OnPlayerUsedRadio(PlayerUsedRadioEventArgs ev) => CurrentEvent.Value?.OnPlayerUsedRadio(ev);
		public override void OnPlayerAimedWeapon(PlayerAimedWeaponEventArgs ev) => CurrentEvent.Value?.OnPlayerAimedWeapon(ev);
		public override void OnPlayerDryFiringWeapon(PlayerDryFiringWeaponEventArgs ev) => CurrentEvent.Value?.OnPlayerDryFiringWeapon(ev);
		public override void OnPlayerDryFiredWeapon(PlayerDryFiredWeaponEventArgs ev) => CurrentEvent.Value?.OnPlayerDryFiredWeapon(ev);
		public override void OnPlayerUnloadingWeapon(PlayerUnloadingWeaponEventArgs ev) => CurrentEvent.Value?.OnPlayerUnloadingWeapon(ev);
		public override void OnPlayerUnloadedWeapon(PlayerUnloadedWeaponEventArgs ev) => CurrentEvent.Value?.OnPlayerUnloadedWeapon(ev);
		public override void OnPlayerReloadingWeapon(PlayerReloadingWeaponEventArgs ev) => CurrentEvent.Value?.OnPlayerReloadingWeapon(ev);
		public override void OnPlayerReloadedWeapon(PlayerReloadedWeaponEventArgs ev) => CurrentEvent.Value?.OnPlayerReloadedWeapon(ev);
		public override void OnPlayerShootingWeapon(PlayerShootingWeaponEventArgs ev) => CurrentEvent.Value?.OnPlayerShootingWeapon(ev);
		public override void OnPlayerShotWeapon(PlayerShotWeaponEventArgs ev) => CurrentEvent.Value?.OnPlayerShotWeapon(ev);
		public override void OnPlayerChangingAttachments(PlayerChangingAttachmentsEventArgs ev) => CurrentEvent.Value?.OnPlayerChangingAttachments(ev);
		public override void OnPlayerChangedAttachments(PlayerChangedAttachmentsEventArgs ev) => CurrentEvent.Value?.OnPlayerChangedAttachments(ev);
		public override void OnPlayerSendingAttachmentsPrefs(PlayerSendingAttachmentsPrefsEventArgs ev) => CurrentEvent.Value?.OnPlayerSendingAttachmentsPrefs(ev);
		public override void OnPlayerSentAttachmentsPrefs(PlayerSentAttachmentsPrefsEventArgs ev) => CurrentEvent.Value?.OnPlayerSentAttachmentsPrefs(ev);
		public override void OnPlayerCancellingUsingItem(PlayerCancellingUsingItemEventArgs ev) => CurrentEvent.Value?.OnPlayerCancellingUsingItem(ev);
		public override void OnPlayerCancelledUsingItem(PlayerCancelledUsingItemEventArgs ev) => CurrentEvent.Value?.OnPlayerCancelledUsingItem(ev);
		public override void OnPlayerChangingRadioRange(PlayerChangingRadioRangeEventArgs ev) => CurrentEvent.Value?.OnPlayerChangingRadioRange(ev);
		public override void OnPlayerChangedRadioRange(PlayerChangedRadioRangeEventArgs ev) => CurrentEvent.Value?.OnPlayerChangedRadioRange(ev);
		public override void OnPlayerProcessingJailbirdMessage(PlayerProcessingJailbirdMessageEventArgs ev) => CurrentEvent.Value?.OnPlayerProcessingJailbirdMessage(ev);
		public override void OnPlayerProcessedJailbirdMessage(PlayerProcessedJailbirdMessageEventArgs ev) => CurrentEvent.Value?.OnPlayerProcessedJailbirdMessage(ev);
		public override void OnPlayerTogglingFlashlight(PlayerTogglingFlashlightEventArgs ev) => CurrentEvent.Value?.OnPlayerTogglingFlashlight(ev);
		public override void OnPlayerToggledFlashlight(PlayerToggledFlashlightEventArgs ev) => CurrentEvent.Value?.OnPlayerToggledFlashlight(ev);
		public override void OnPlayerTogglingWeaponFlashlight(PlayerTogglingWeaponFlashlightEventArgs ev) => CurrentEvent.Value?.OnPlayerTogglingWeaponFlashlight(ev);
		public override void OnPlayerToggledWeaponFlashlight(PlayerToggledWeaponFlashlightEventArgs ev) => CurrentEvent.Value?.OnPlayerToggledWeaponFlashlight(ev);
		public override void OnPlayerTogglingRadio(PlayerTogglingRadioEventArgs ev) => CurrentEvent.Value?.OnPlayerTogglingRadio(ev);
		public override void OnPlayerToggledRadio(PlayerToggledRadioEventArgs ev) => CurrentEvent.Value?.OnPlayerToggledRadio(ev);
		public override void OnPlayerJumped(PlayerJumpedEventArgs ev) => CurrentEvent.Value?.OnPlayerJumped(ev);
		public override void OnPlayerMovementStateChanged(PlayerMovementStateChangedEventArgs ev) => CurrentEvent.Value?.OnPlayerMovementStateChanged(ev);
		public override void OnPlayerProcessingScp1509Message(PlayerProcessingScp1509MessageEventArgs ev) => CurrentEvent.Value?.OnPlayerProcessingScp1509Message(ev);
		public override void OnPlayerProcessedScp1509Message(PlayerProcessedScp1509MessageEventArgs ev) => CurrentEvent.Value?.OnPlayerProcessedScp1509Message(ev);
		public override void OnPlayerScp1509Resurrecting(PlayerScp1509ResurrectingEventArgs ev) => CurrentEvent.Value?.OnPlayerScp1509Resurrecting(ev);
		public override void OnPlayerScp1509Resurrected(PlayerScp1509ResurrectedEventArgs ev) => CurrentEvent.Value?.OnPlayerScp1509Resurrected(ev);
		public override void OnPlayerDamagingShootingTarget(PlayerDamagingShootingTargetEventArgs ev) => CurrentEvent.Value?.OnPlayerDamagingShootingTarget(ev);
		public override void OnPlayerDamagedShootingTarget(PlayerDamagedShootingTargetEventArgs ev) => CurrentEvent.Value?.OnPlayerDamagedShootingTarget(ev);
		public override void OnPlayerDamagingWindow(PlayerDamagingWindowEventArgs ev) => CurrentEvent.Value?.OnPlayerDamagingWindow(ev);
		public override void OnPlayerDamagedWindow(PlayerDamagedWindowEventArgs ev) => CurrentEvent.Value?.OnPlayerDamagedWindow(ev);
		public override void OnPlayerEnteringPocketDimension(PlayerEnteringPocketDimensionEventArgs ev) => CurrentEvent.Value?.OnPlayerEnteringPocketDimension(ev);
		public override void OnPlayerEnteredPocketDimension(PlayerEnteredPocketDimensionEventArgs ev) => CurrentEvent.Value?.OnPlayerEnteredPocketDimension(ev);
		public override void OnPlayerLeavingPocketDimension(PlayerLeavingPocketDimensionEventArgs ev) => CurrentEvent.Value?.OnPlayerLeavingPocketDimension(ev);
		public override void OnPlayerLeftPocketDimension(PlayerLeftPocketDimensionEventArgs ev) => CurrentEvent.Value?.OnPlayerLeftPocketDimension(ev);
		public override void OnPlayerTriggeringTesla(PlayerTriggeringTeslaEventArgs ev) => CurrentEvent.Value?.OnPlayerTriggeringTesla(ev);
		public override void OnPlayerTriggeredTesla(PlayerTriggeredTeslaEventArgs ev) => CurrentEvent.Value?.OnPlayerTriggeredTesla(ev);
		public override void OnPlayerEscaping(PlayerEscapingEventArgs ev) => CurrentEvent.Value?.OnPlayerEscaping(ev);
		public override void OnPlayerEscaped(PlayerEscapedEventArgs ev) => CurrentEvent.Value?.OnPlayerEscaped(ev);
		public override void OnPlayerFlippingCoin(PlayerFlippingCoinEventArgs ev) => CurrentEvent.Value?.OnPlayerFlippingCoin(ev);
		public override void OnPlayerFlippedCoin(PlayerFlippedCoinEventArgs ev) => CurrentEvent.Value?.OnPlayerFlippedCoin(ev);
		public override void OnPlayerSearchingToy(PlayerSearchingToyEventArgs ev) => CurrentEvent.Value?.OnPlayerSearchingToy(ev);
		public override void OnPlayerSearchedToy(PlayerSearchedToyEventArgs ev) => CurrentEvent.Value?.OnPlayerSearchedToy(ev);
		public override void OnPlayerSearchToyAborted(PlayerSearchToyAbortedEventArgs ev) => CurrentEvent.Value?.OnPlayerSearchToyAborted(ev);
		public override void OnPlayerIdlingTesla(PlayerIdlingTeslaEventArgs ev) => CurrentEvent.Value?.OnPlayerIdlingTesla(ev);
		public override void OnPlayerIdledTesla(PlayerIdledTeslaEventArgs ev) => CurrentEvent.Value?.OnPlayerIdledTesla(ev);
		public override void OnPlayerInteractingDoor(PlayerInteractingDoorEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractingDoor(ev);
		public override void OnPlayerInteractedDoor(PlayerInteractedDoorEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractedDoor(ev);
		public override void OnPlayerInteractingElevator(PlayerInteractingElevatorEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractingElevator(ev);
		public override void OnPlayerInteractedElevator(PlayerInteractedElevatorEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractedElevator(ev);
		public override void OnPlayerInteractingGenerator(PlayerInteractingGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractingGenerator(ev);
		public override void OnPlayerInteractedGenerator(PlayerInteractedGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractedGenerator(ev);
		public override void OnPlayerOpeningGenerator(PlayerOpeningGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerOpeningGenerator(ev);
		public override void OnPlayerOpenedGenerator(PlayerOpenedGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerOpenedGenerator(ev);
		public override void OnPlayerActivatingGenerator(PlayerActivatingGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerActivatingGenerator(ev);
		public override void OnPlayerActivatedGenerator(PlayerActivatedGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerActivatedGenerator(ev);
		public override void OnPlayerDeactivatingGenerator(PlayerDeactivatingGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerDeactivatingGenerator(ev);
		public override void OnPlayerDeactivatedGenerator(PlayerDeactivatedGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerDeactivatedGenerator(ev);
		public override void OnPlayerUnlockingGenerator(PlayerUnlockingGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerUnlockingGenerator(ev);
		public override void OnPlayerUnlockedGenerator(PlayerUnlockedGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerUnlockedGenerator(ev);
		public override void OnPlayerClosingGenerator(PlayerClosingGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerClosingGenerator(ev);
		public override void OnPlayerClosedGenerator(PlayerClosedGeneratorEventArgs ev) => CurrentEvent.Value?.OnPlayerClosedGenerator(ev);
		public override void OnPlayerInteractingLocker(PlayerInteractingLockerEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractingLocker(ev);
		public override void OnPlayerInteractedLocker(PlayerInteractedLockerEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractedLocker(ev);
		public override void OnPlayerInteractingScp330(PlayerInteractingScp330EventArgs ev) => CurrentEvent.Value?.OnPlayerInteractingScp330(ev);
		public override void OnPlayerInteractedScp330(PlayerInteractedScp330EventArgs ev) => CurrentEvent.Value?.OnPlayerInteractedScp330(ev);
		public override void OnPlayerInteractingShootingTarget(PlayerInteractingShootingTargetEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractingShootingTarget(ev);
		public override void OnPlayerInteractedShootingTarget(PlayerInteractedShootingTargetEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractedShootingTarget(ev);
		public override void OnPlayerPlacingBlood(PlayerPlacingBloodEventArgs ev) => CurrentEvent.Value?.OnPlayerPlacingBlood(ev);
		public override void OnPlayerPlacedBlood(PlayerPlacedBloodEventArgs ev) => CurrentEvent.Value?.OnPlayerPlacedBlood(ev);
		public override void OnPlayerPlacingBulletHole(PlayerPlacingBulletHoleEventArgs ev) => CurrentEvent.Value?.OnPlayerPlacingBulletHole(ev);
		public override void OnPlayerPlacedBulletHole(PlayerPlacedBulletHoleEventArgs ev) => CurrentEvent.Value?.OnPlayerPlacedBulletHole(ev);
		public override void OnPlayerSpawningRagdoll(PlayerSpawningRagdollEventArgs ev) => CurrentEvent.Value?.OnPlayerSpawningRagdoll(ev);
		public override void OnPlayerSpawnedRagdoll(PlayerSpawnedRagdollEventArgs ev) => CurrentEvent.Value?.OnPlayerSpawnedRagdoll(ev);
		public override void OnPlayerUnlockingWarheadButton(PlayerUnlockingWarheadButtonEventArgs ev) => CurrentEvent.Value?.OnPlayerUnlockingWarheadButton(ev);
		public override void OnPlayerUnlockedWarheadButton(PlayerUnlockedWarheadButtonEventArgs ev) => CurrentEvent.Value?.OnPlayerUnlockedWarheadButton(ev);
		public override void OnPlayerReceivedAchievement(PlayerReceivedAchievementEventArgs ev) => CurrentEvent.Value?.OnPlayerReceivedAchievement(ev);
		public override void OnPlayerRoomChanged(PlayerRoomChangedEventArgs ev) => CurrentEvent.Value?.OnPlayerRoomChanged(ev);
		public override void OnPlayerZoneChanged(PlayerZoneChangedEventArgs ev) => CurrentEvent.Value?.OnPlayerZoneChanged(ev);
		public override void OnPlayerInteractingWarheadLever(PlayerInteractingWarheadLeverEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractingWarheadLever(ev);
		public override void OnPlayerInteractedWarheadLever(PlayerInteractedWarheadLeverEventArgs ev) => CurrentEvent.Value?.OnPlayerInteractedWarheadLever(ev);
		public override void OnPlayerSendingHitmarker(PlayerSendingHitmarkerEventArgs ev) => CurrentEvent.Value?.OnPlayerSendingHitmarker(ev);
		public override void OnPlayerSentHitmarker(PlayerSentHitmarkerEventArgs ev) => CurrentEvent.Value?.OnPlayerSentHitmarker(ev);
		public override void OnPlayerCheckedHitmarker(PlayerCheckedHitmarkerEventArgs ev) => CurrentEvent.Value?.OnPlayerCheckedHitmarker(ev);
		public override void OnPlayerChangedSpectator(PlayerChangedSpectatorEventArgs ev) => CurrentEvent.Value?.OnPlayerChangedSpectator(ev);
		public override void OnPlayerEnteringHazard(PlayerEnteringHazardEventArgs ev) => CurrentEvent.Value?.OnPlayerEnteringHazard(ev);
		public override void OnPlayerEnteredHazard(PlayerEnteredHazardEventArgs ev) => CurrentEvent.Value?.OnPlayerEnteredHazard(ev);
		public override void OnPlayerStayingInHazard(PlayersStayingInHazardEventArgs ev) => CurrentEvent.Value?.OnPlayerStayingInHazard(ev);
		public override void OnPlayerLeavingHazard(PlayerLeavingHazardEventArgs ev) => CurrentEvent.Value?.OnPlayerLeavingHazard(ev);
		public override void OnPlayerLeftHazard(PlayerLeftHazardEventArgs ev) => CurrentEvent.Value?.OnPlayerLeftHazard(ev);
		public override void OnPlayerValidatedVisibility(PlayerValidatedVisibilityEventArgs ev) => CurrentEvent.Value?.OnPlayerValidatedVisibility(ev);
		public override void OnPlayerDetectedByScp1344(PlayerDetectedByScp1344EventArgs ev) => CurrentEvent.Value?.OnPlayerDetectedByScp1344(ev);
		public override void OnScp0492StartingConsumingCorpse(Scp0492StartingConsumingCorpseEventArgs ev) => CurrentEvent.Value?.OnScp0492StartingConsumingCorpse(ev);
		public override void OnScp0492StartedConsumingCorpse(Scp0492StartedConsumingCorpseEventArgs ev) => CurrentEvent.Value?.OnScp0492StartedConsumingCorpse(ev);
		public override void OnScp0492ConsumingCorpse(Scp0492ConsumingCorpseEventArgs ev) => CurrentEvent.Value?.OnScp0492ConsumingCorpse(ev);
		public override void OnScp0492ConsumedCorpse(Scp0492ConsumedCorpseEventArgs ev) => CurrentEvent.Value?.OnScp0492ConsumedCorpse(ev);
		public override void OnScp049StartingResurrection(Scp049StartingResurrectionEventArgs ev) => CurrentEvent.Value?.OnScp049StartingResurrection(ev);
		public override void OnScp049ResurrectingBody(Scp049ResurrectingBodyEventArgs ev) => CurrentEvent.Value?.OnScp049ResurrectingBody(ev);
		public override void OnScp049ResurrectedBody(Scp049ResurrectedBodyEventArgs ev) => CurrentEvent.Value?.OnScp049ResurrectedBody(ev);
		public override void OnScp049UsingDoctorsCall(Scp049UsingDoctorsCallEventArgs ev) => CurrentEvent.Value?.OnScp049UsingDoctorsCall(ev);
		public override void OnScp049UsedDoctorsCall(Scp049UsedDoctorsCallEventArgs ev) => CurrentEvent.Value?.OnScp049UsedDoctorsCall(ev);
		public override void OnScp049UsingSense(Scp049UsingSenseEventArgs ev) => CurrentEvent.Value?.OnScp049UsingSense(ev);
		public override void OnScp049UsedSense(Scp049UsedSenseEventArgs ev) => CurrentEvent.Value?.OnScp049UsedSense(ev);
		public override void OnScp049Attacking(Scp049AttackingEventArgs ev) => CurrentEvent.Value?.OnScp049Attacking(ev);
		public override void OnScp049Attacked(Scp049AttackedEventArgs ev) => CurrentEvent.Value?.OnScp049Attacked(ev);
		public override void OnScp049SenseLostTarget(Scp049SenseLostTargetEventArgs ev) => CurrentEvent.Value?.OnScp049SenseLostTarget(ev);
		public override void OnScp049SenseKilledTarget(Scp049SenseKilledTargetEventArgs ev) => CurrentEvent.Value?.OnScp049SenseKilledTarget(ev);
		public override void OnScp079BlackingOutRoom(Scp079BlackingOutRoomEventsArgs ev) => CurrentEvent.Value?.OnScp079BlackingOutRoom(ev);
		public override void OnScp079BlackedOutRoom(Scp079BlackedOutRoomEventArgs ev) => CurrentEvent.Value?.OnScp079BlackedOutRoom(ev);
		public override void OnScp079BlackingOutZone(Scp079BlackingOutZoneEventArgs ev) => CurrentEvent.Value?.OnScp079BlackingOutZone(ev);
		public override void OnScp079BlackedOutZone(Scp079BlackedOutZoneEventArgs ev) => CurrentEvent.Value?.OnScp079BlackedOutZone(ev);
		public override void OnScp079ChangingCamera(Scp079ChangingCameraEventArgs ev) => CurrentEvent.Value?.OnScp079ChangingCamera(ev);
		public override void OnScp079ChangedCamera(Scp079ChangedCameraEventArgs ev) => CurrentEvent.Value?.OnScp079ChangedCamera(ev);
		public override void OnScp079CancellingRoomLockdown(Scp079CancellingRoomLockdownEventArgs ev) => CurrentEvent.Value?.OnScp079CancellingRoomLockdown(ev);
		public override void OnScp079CancelledRoomLockdown(Scp079CancelledRoomLockdownEventArgs ev) => CurrentEvent.Value?.OnScp079CancelledRoomLockdown(ev);
		public override void OnScp079GainingExperience(Scp079GainingExperienceEventArgs ev) => CurrentEvent.Value?.OnScp079GainingExperience(ev);
		public override void OnScp079GainedExperience(Scp079GainedExperienceEventArgs ev) => CurrentEvent.Value?.OnScp079GainedExperience(ev);
		public override void OnScp079LevelingUp(Scp079LevelingUpEventArgs ev) => CurrentEvent.Value?.OnScp079LevelingUp(ev);
		public override void OnScp079LeveledUp(Scp079LeveledUpEventArgs ev) => CurrentEvent.Value?.OnScp079LeveledUp(ev);
		public override void OnScp079LockingDoor(Scp079LockingDoorEventArgs ev) => CurrentEvent.Value?.OnScp079LockingDoor(ev);
		public override void OnScp079LockedDoor(Scp079LockedDoorEventArgs ev) => CurrentEvent.Value?.OnScp079LockedDoor(ev);
		public override void OnScp079LockingDownRoom(Scp079LockingDownRoomEventArgs ev) => CurrentEvent.Value?.OnScp079LockingDownRoom(ev);
		public override void OnScp079LockedDownRoom(Scp079LockedDownRoomEventArgs ev) => CurrentEvent.Value?.OnScp079LockedDownRoom(ev);
		public override void OnScp079Recontaining(Scp079RecontainingEventArgs ev) => CurrentEvent.Value?.OnScp079Recontaining(ev);
		public override void OnScp079Recontained(Scp079RecontainedEventArgs ev) => CurrentEvent.Value?.OnScp079Recontained(ev);
		public override void OnScp079UnlockingDoor(Scp079UnlockingDoorEventArgs ev) => CurrentEvent.Value?.OnScp079UnlockingDoor(ev);
		public override void OnScp079UnlockedDoor(Scp079UnlockedDoorEventArgs ev) => CurrentEvent.Value?.OnScp079UnlockedDoor(ev);
		public override void OnScp079UsingTesla(Scp079UsingTeslaEventArgs ev) => CurrentEvent.Value?.OnScp079UsingTesla(ev);
		public override void OnScp079UsedTesla(Scp079UsedTeslaEventArgs ev) => CurrentEvent.Value?.OnScp079UsedTesla(ev);
		public override void OnScp079Pinging(Scp079PingingEventArgs ev) => CurrentEvent.Value?.OnScp079Pinging(ev);
		public override void OnScp079Pinged(Scp079PingedEventArgs ev) => CurrentEvent.Value?.OnScp079Pinged(ev);
		public override void OnScp096AddingTarget(Scp096AddingTargetEventArgs ev) => CurrentEvent.Value?.OnScp096AddingTarget(ev);
		public override void OnScp096AddedTarget(Scp096AddedTargetEventArgs ev) => CurrentEvent.Value?.OnScp096AddedTarget(ev);
		public override void OnScp096ChangingState(Scp096ChangingStateEventArgs ev) => CurrentEvent.Value?.OnScp096ChangingState(ev);
		public override void OnScp096ChangedState(Scp096ChangedStateEventArgs ev) => CurrentEvent.Value?.OnScp096ChangedState(ev);
		public override void OnScp096Charging(Scp096ChargingEventArgs ev) => CurrentEvent.Value?.OnScp096Charging(ev);
		public override void OnScp096Charged(Scp096ChargedEventArgs ev) => CurrentEvent.Value?.OnScp096Charged(ev);
		public override void OnScp096Enraging(Scp096EnragingEventArgs ev) => CurrentEvent.Value?.OnScp096Enraging(ev);
		public override void OnScp096Enraged(Scp096EnragedEventArgs ev) => CurrentEvent.Value?.OnScp096Enraged(ev);
		public override void OnScp096PryingGate(Scp096PryingGateEventArgs ev) => CurrentEvent.Value?.OnScp096PryingGate(ev);
		public override void OnScp096PriedGate(Scp096PriedGateEventArgs ev) => CurrentEvent.Value?.OnScp096PriedGate(ev);
		public override void OnScp096StartCrying(Scp096StartCryingEventArgs ev) => CurrentEvent.Value?.OnScp096StartCrying(ev);
		public override void OnScp096StartedCrying(Scp096StartedCryingEventArgs ev) => CurrentEvent.Value?.OnScp096StartedCrying(ev);
		public override void OnScp096TryingNotToCry(Scp096TryingNotToCryEventArgs ev) => CurrentEvent.Value?.OnScp096TryingNotToCry(ev);
		public override void OnScp096TriedNotToCry(Scp096TriedNotToCryEventArgs ev) => CurrentEvent.Value?.OnScp096TriedNotToCry(ev);
		public override void OnScp106ChangingStalkMode(Scp106ChangingStalkModeEventArgs ev) => CurrentEvent.Value?.OnScp106ChangingStalkMode(ev);
		public override void OnScp106ChangedStalkMode(Scp106ChangedStalkModeEventArgs ev) => CurrentEvent.Value?.OnScp106ChangedStalkMode(ev);
		public override void OnScp106ChangingVigor(Scp106ChangingVigorEventArgs ev) => CurrentEvent.Value?.OnScp106ChangingVigor(ev);
		public override void OnScp106ChangedVigor(Scp106ChangedVigorEventArgs ev) => CurrentEvent.Value?.OnScp106ChangedVigor(ev);
		public override void OnScp106UsedHunterAtlas(Scp106UsedHunterAtlasEventArgs ev) => CurrentEvent.Value?.OnScp106UsedHunterAtlas(ev);
		public override void OnScp106UsingHunterAtlas(Scp106UsingHunterAtlasEventArgs ev) => CurrentEvent.Value?.OnScp106UsingHunterAtlas(ev);
		public override void OnScp106ChangingSubmersionStatus(Scp106ChangingSubmersionStatusEventArgs ev) => CurrentEvent.Value?.OnScp106ChangingSubmersionStatus(ev);
		public override void OnScp106ChangedSubmersionStatus(Scp106ChangedSubmersionStatusEventArgs ev) => CurrentEvent.Value?.OnScp106ChangedSubmersionStatus(ev);
		public override void OnScp106TeleportingPlayer(Scp106TeleportingPlayerEvent ev) => CurrentEvent.Value?.OnScp106TeleportingPlayer(ev);
		public override void OnScp106TeleportedPlayer(Scp106TeleportedPlayerEvent ev) => CurrentEvent.Value?.OnScp106TeleportedPlayer(ev);
		public override void OnScp127GainingExperience(Scp127GainingExperienceEventArgs ev) => CurrentEvent.Value?.OnScp127GainingExperience(ev);
		public override void OnScp127GainExperience(Scp127GainExperienceEventArgs ev) => CurrentEvent.Value?.OnScp127GainExperience(ev);
		public override void OnScp127LevellingUp(Scp127LevellingUpEventArgs ev) => CurrentEvent.Value?.OnScp127LevellingUp(ev);
		public override void OnScp127LevelUp(Scp127LevelUpEventArgs ev) => CurrentEvent.Value?.OnScp127LevelUp(ev);
		public override void OnScp127Talking(Scp127TalkingEventArgs ev) => CurrentEvent.Value?.OnScp127Talking(ev);
		public override void OnScp127Talked(Scp127TalkedEventArgs ev) => CurrentEvent.Value?.OnScp127Talked(ev);
		public override void OnScp173BreakneckSpeedChanging(Scp173BreakneckSpeedChangingEventArgs ev) => CurrentEvent.Value?.OnScp173BreakneckSpeedChanging(ev);
		public override void OnScp173BreakneckSpeedChanged(Scp173BreakneckSpeedChangedEventArgs ev) => CurrentEvent.Value?.OnScp173BreakneckSpeedChanged(ev);
		public override void OnScp173AddingObserver(Scp173AddingObserverEventArgs ev) => CurrentEvent.Value?.OnScp173AddingObserver(ev);
		public override void OnScp173AddedObserver(Scp173AddedObserverEventArgs ev) => CurrentEvent.Value?.OnScp173AddedObserver(ev);
		public override void OnScp173RemovingObserver(Scp173RemovingObserverEventArgs ev) => CurrentEvent.Value?.OnScp173RemovingObserver(ev);
		public override void OnScp173RemovedObserver(Scp173RemovedObserverEventArgs ev) => CurrentEvent.Value?.OnScp173RemovedObserver(ev);
		public override void OnScp173CreatingTantrum(Scp173CreatingTantrumEventArgs ev) => CurrentEvent.Value?.OnScp173CreatingTantrum(ev);
		public override void OnScp173CreatedTantrum(Scp173CreatedTantrumEventArgs ev) => CurrentEvent.Value?.OnScp173CreatedTantrum(ev);
		public override void OnScp173PlayingSound(Scp173PlayingSoundEventArgs ev) => CurrentEvent.Value?.OnScp173PlayingSound(ev);
		public override void OnScp173PlayedSound(Scp173PlayedSoundEventArgs ev) => CurrentEvent.Value?.OnScp173PlayedSound(ev);
		public override void OnScp173Teleporting(Scp173TeleportingEventArgs ev) => CurrentEvent.Value?.OnScp173Teleporting(ev);
		public override void OnScp173Teleported(Scp173TeleportedEventArgs ev) => CurrentEvent.Value?.OnScp173Teleported(ev);
		public override void OnScp173Snapping(Scp173SnappingEventArgs ev) => CurrentEvent.Value?.OnScp173Snapping(ev);
		public override void OnScp173Snapped(Scp173SnappedEventArgs ev) => CurrentEvent.Value?.OnScp173Snapped(ev);
		public override void OnScp3114Disguising(Scp3114DisguisingEventArgs ev) => CurrentEvent.Value?.OnScp3114Disguising(ev);
		public override void OnScp3114Disguised(Scp3114DisguisedEventArgs ev) => CurrentEvent.Value?.OnScp3114Disguised(ev);
		public override void OnScp3114Revealing(Scp3114RevealingEventArgs ev) => CurrentEvent.Value?.OnScp3114Revealing(ev);
		public override void OnScp3114Revealed(Scp3114RevealedEventArgs ev) => CurrentEvent.Value?.OnScp3114Revealed(ev);
		public override void OnScp3114StrangleStarting(Scp3114StrangleStartingEventArgs ev) => CurrentEvent.Value?.OnScp3114StrangleStarting(ev);
		public override void OnScp3114StrangleStarted(Scp3114StrangleStartedEventArgs ev) => CurrentEvent.Value?.OnScp3114StrangleStarted(ev);
		public override void OnScp3114Dance(Scp3114StartedDanceEventArgs ev) => CurrentEvent.Value?.OnScp3114Dance(ev);
		public override void OnScp3114StartDancing(Scp3114StartingDanceEventArgs ev) => CurrentEvent.Value?.OnScp3114StartDancing(ev);
		public override void OnScp3114StrangleAborting(Scp3114StrangleAbortingEventArgs ev) => CurrentEvent.Value?.OnScp3114StrangleAborting(ev);
		public override void OnScp3114StrangleAborted(Scp3114StrangleAbortedEventArgs ev) => CurrentEvent.Value?.OnScp3114StrangleAborted(ev);
		public override void OnScp914Activating(Scp914ActivatingEventArgs ev) => CurrentEvent.Value?.OnScp914Activating(ev);
		public override void OnScp914Activated(Scp914ActivatedEventArgs ev) => CurrentEvent.Value?.OnScp914Activated(ev);
		public override void OnScp914KnobChanging(Scp914KnobChangingEventArgs ev) => CurrentEvent.Value?.OnScp914KnobChanging(ev);
		public override void OnScp914KnobChanged(Scp914KnobChangedEventArgs ev) => CurrentEvent.Value?.OnScp914KnobChanged(ev);
		public override void OnScp914ProcessingPickup(Scp914ProcessingPickupEventArgs ev) => CurrentEvent.Value?.OnScp914ProcessingPickup(ev);
		public override void OnScp914ProcessedPickup(Scp914ProcessedPickupEventArgs ev) => CurrentEvent.Value?.OnScp914ProcessedPickup(ev);
		public override void OnScp914ProcessingPlayer(Scp914ProcessingPlayerEventArgs ev) => CurrentEvent.Value?.OnScp914ProcessingPlayer(ev);
		public override void OnScp914ProcessedPlayer(Scp914ProcessedPlayerEventArgs ev) => CurrentEvent.Value?.OnScp914ProcessedPlayer(ev);
		public override void OnScp914ProcessingInventoryItem(Scp914ProcessingInventoryItemEventArgs ev) => CurrentEvent.Value?.OnScp914ProcessingInventoryItem(ev);
		public override void OnScp914ProcessedInventoryItem(Scp914ProcessedInventoryItemEventArgs ev) => CurrentEvent.Value?.OnScp914ProcessedInventoryItem(ev);
		public override void OnScp939Attacking(Scp939AttackingEventArgs ev) => CurrentEvent.Value?.OnScp939Attacking(ev);
		public override void OnScp939Attacked(Scp939AttackedEventArgs ev) => CurrentEvent.Value?.OnScp939Attacked(ev);
		public override void OnScp939CreatingAmnesticCloud(Scp939CreatingAmnesticCloudEventArgs ev) => CurrentEvent.Value?.OnScp939CreatingAmnesticCloud(ev);
		public override void OnScp939CreatedAmnesticCloud(Scp939CreatedAmnesticCloudEventArgs ev) => CurrentEvent.Value?.OnScp939CreatedAmnesticCloud(ev);
		public override void OnScp939Lunging(Scp939LungingEventArgs ev) => CurrentEvent.Value?.OnScp939Lunging(ev);
		public override void OnScp939Lunged(Scp939LungedEventArgs ev) => CurrentEvent.Value?.OnScp939Lunged(ev);
		public override void OnScp939Focused(Scp939FocusedEventArgs ev) => CurrentEvent.Value?.OnScp939Focused(ev);
		public override void OnScp939MimickingEnvironment(Scp939MimickingEnvironmentEventArgs ev) => CurrentEvent.Value?.OnScp939MimickingEnvironment(ev);
		public override void OnScp939MimickedEnvironment(Scp939MimickedEnvironmentEventArgs ev) => CurrentEvent.Value?.OnScp939MimickedEnvironment(ev);
		public override void OnScpHumeShieldBroken(ScpHumeShieldBrokenEventArgs ev) => CurrentEvent.Value?.OnScpHumeShieldBroken(ev);
		public override void OnServerRoundRestarted() => CurrentEvent.Value?.OnServerRoundRestarted();
		public override void OnServerShutdown() => CurrentEvent.Value?.OnServerShutdown();
		public override void OnServerDeadmanSequenceActivated() => CurrentEvent.Value?.OnServerDeadmanSequenceActivated();
		public override void OnServerDeadmanSequenceActivating(DeadmanSequenceActivatingEventArgs ev) => CurrentEvent.Value?.OnServerDeadmanSequenceActivating(ev);
		public override void OnServerRoundEndingConditionsCheck(RoundEndingConditionsCheckEventArgs ev) => CurrentEvent.Value?.OnServerRoundEndingConditionsCheck(ev);
		public override void OnServerRoundEnding(RoundEndingEventArgs ev) => CurrentEvent.Value?.OnServerRoundEnding(ev);
		public override void OnServerRoundEnded(RoundEndedEventArgs ev) => CurrentEvent.Value?.OnServerRoundEnded(ev);
		public override void OnServerRoundStarting(RoundStartingEventArgs ev) => CurrentEvent.Value?.OnServerRoundStarting(ev);
		public override void OnServerRoundStarted() => CurrentEvent.Value?.OnServerRoundStarted();
		public override void OnServerBanIssuing(BanIssuingEventArgs ev) => CurrentEvent.Value?.OnServerBanIssuing(ev);
		public override void OnServerBanIssued(BanIssuedEventArgs ev) => CurrentEvent.Value?.OnServerBanIssued(ev);
		public override void OnServerBanRevoking(BanRevokingEventArgs ev) => CurrentEvent.Value?.OnServerBanRevoking(ev);
		public override void OnServerBanRevoked(BanRevokedEventArgs ev) => CurrentEvent.Value?.OnServerBanRevoked(ev);
		public override void OnServerBanUpdating(BanUpdatingEventArgs ev) => CurrentEvent.Value?.OnServerBanUpdating(ev);
		public override void OnServerBanUpdated(BanUpdatedEventArgs ev) => CurrentEvent.Value?.OnServerBanUpdated(ev);
		public override void OnServerCommandExecuting(CommandExecutingEventArgs ev) => CurrentEvent.Value?.OnServerCommandExecuting(ev);
		public override void OnServerCommandExecuted(CommandExecutedEventArgs ev) => CurrentEvent.Value?.OnServerCommandExecuted(ev);
		public override void OnServerCassieQueuingScpTermination(CassieQueuingScpTerminationEventArgs ev) => CurrentEvent.Value?.OnServerCassieQueuingScpTermination(ev);
		public override void OnServerCassieQueuedScpTermination(CassieQueuedScpTerminationEventArgs ev) => CurrentEvent.Value?.OnServerCassieQueuedScpTermination(ev);
		public override void OnServerWaveRespawning(WaveRespawningEventArgs ev) => CurrentEvent.Value?.OnServerWaveRespawning(ev);
		public override void OnServerWaveRespawned(WaveRespawnedEventArgs ev) => CurrentEvent.Value?.OnServerWaveRespawned(ev);
		public override void OnServerWaveTeamSelecting(WaveTeamSelectingEventArgs ev) => CurrentEvent.Value?.OnServerWaveTeamSelecting(ev);
		public override void OnServerWaveTeamSelected(WaveTeamSelectedEventArgs ev) => CurrentEvent.Value?.OnServerWaveTeamSelected(ev);
		public override void OnServerLczDecontaminationAnnounced(LczDecontaminationAnnouncedEventArgs ev) => CurrentEvent.Value?.OnServerLczDecontaminationAnnounced(ev);
		public override void OnServerLczDecontaminationStarting(LczDecontaminationStartingEventArgs ev) => CurrentEvent.Value?.OnServerLczDecontaminationStarting(ev);
		public override void OnServerLczDecontaminationStarted() => CurrentEvent.Value?.OnServerLczDecontaminationStarted();
		public override void OnServerMapGenerated(MapGeneratedEventArgs ev) => CurrentEvent.Value?.OnServerMapGenerated(ev);
		public override void OnServerPickupCreated(PickupCreatedEventArgs ev) => CurrentEvent.Value?.OnServerPickupCreated(ev);
		public override void OnServerPickupDestroyed(PickupDestroyedEventArgs ev) => CurrentEvent.Value?.OnServerPickupDestroyed(ev);
		public override void OnServerSendingAdminChat(SendingAdminChatEventArgs ev) => CurrentEvent.Value?.OnServerSendingAdminChat(ev);
		public override void OnServerSentAdminChat(SentAdminChatEventArgs ev) => CurrentEvent.Value?.OnServerSentAdminChat(ev);
		public override void OnServerItemSpawning(ItemSpawningEventArgs ev) => CurrentEvent.Value?.OnServerItemSpawning(ev);
		public override void OnServerItemSpawned(ItemSpawnedEventArgs ev) => CurrentEvent.Value?.OnServerItemSpawned(ev);
		public override void OnServerCassieAnnouncing(CassieAnnouncingEventArgs ev) => CurrentEvent.Value?.OnServerCassieAnnouncing(ev);
		public override void OnServerCassieAnnounced(CassieAnnouncedEventArgs ev) => CurrentEvent.Value?.OnServerCassieAnnounced(ev);
		public override void OnServerProjectileExploding(ProjectileExplodingEventArgs ev) => CurrentEvent.Value?.OnServerProjectileExploding(ev);
		public override void OnServerProjectileExploded(ProjectileExplodedEventArgs ev) => CurrentEvent.Value?.OnServerProjectileExploded(ev);
		public override void OnServerExplosionSpawning(ExplosionSpawningEventArgs ev) => CurrentEvent.Value?.OnServerExplosionSpawning(ev);
		public override void OnServerExplosionSpawned(ExplosionSpawnedEventArgs ev) => CurrentEvent.Value?.OnServerExplosionSpawned(ev);
		public override void OnServerGeneratorActivating(GeneratorActivatingEventArgs ev) => CurrentEvent.Value?.OnServerGeneratorActivating(ev);
		public override void OnServerGeneratorActivated(GeneratorActivatedEventArgs ev) => CurrentEvent.Value?.OnServerGeneratorActivated(ev);
		public override void OnServerElevatorSequenceChanged(ElevatorSequenceChangedEventArgs ev) => CurrentEvent.Value?.OnServerElevatorSequenceChanged(ev);
		public override void OnServerModifyingFactionInfluence(ModifyingFactionInfluenceEventArgs ev) => CurrentEvent.Value?.OnServerModifyingFactionInfluence(ev);
		public override void OnServerModifiedFactionInfluence(ModifiedFactionInfluenceEventArgs ev) => CurrentEvent.Value?.OnServerModifiedFactionInfluence(ev);
		public override void OnServerAchievingMilestone(AchievingMilestoneEventArgs ev) => CurrentEvent.Value?.OnServerAchievingMilestone(ev);
		public override void OnServerAchievedMilestone(AchievedMilestoneEventArgs ev) => CurrentEvent.Value?.OnServerAchievedMilestone(ev);
		public override void OnServerBlastDoorChanging(BlastDoorChangingEventArgs ev) => CurrentEvent.Value?.OnServerBlastDoorChanging(ev);
		public override void OnServerBlastDoorChanged(BlastDoorChangedEventArgs ev) => CurrentEvent.Value?.OnServerBlastDoorChanged(ev);
		public override void OnServerRoomLightChanged(RoomLightChangedEventArgs ev) => CurrentEvent.Value?.OnServerRoomLightChanged(ev);
		public override void OnServerRoomColorChanged(RoomColorChangedEventArgs ev) => CurrentEvent.Value?.OnServerRoomColorChanged(ev);
		public override void OnServerDoorLockChanged(DoorLockChangedEventArgs ev) => CurrentEvent.Value?.OnServerDoorLockChanged(ev);
		public override void OnServerDoorRepairing(DoorRepairingEventArgs ev) => CurrentEvent.Value?.OnServerDoorRepairing(ev);
		public override void OnServerDoorRepaired(DoorRepairedEventArgs ev) => CurrentEvent.Value?.OnServerDoorRepaired(ev);
		public override void OnServerDoorDamaging(DoorDamagingEventArgs ev) => CurrentEvent.Value?.OnServerDoorDamaging(ev);
		public override void OnServerDoorDamaged(DoorDamagedEventArgs ev) => CurrentEvent.Value?.OnServerDoorDamaged(ev);
		public override void OnServerCheckpointDoorSequenceChanging(CheckpointDoorSequenceChangingEventArgs ev) => CurrentEvent.Value?.OnServerCheckpointDoorSequenceChanging(ev);
		public override void OnServerCheckpointDoorSequenceChanged(CheckpointDoorSequenceChangedEventArgs ev) => CurrentEvent.Value?.OnServerCheckpointDoorSequenceChanged(ev);
		public override void OnServerPluginsEnabled() => CurrentEvent.Value?.OnServerPluginsEnabled();
		public override void OnWarheadStarting(WarheadStartingEventArgs ev) => CurrentEvent.Value?.OnWarheadStarting(ev);
		public override void OnWarheadStarted(WarheadStartedEventArgs ev) => CurrentEvent.Value?.OnWarheadStarted(ev);
		public override void OnWarheadStopping(WarheadStoppingEventArgs ev) => CurrentEvent.Value?.OnWarheadStopping(ev);
		public override void OnWarheadStopped(WarheadStoppedEventArgs ev) => CurrentEvent.Value?.OnWarheadStopped(ev);
		public override void OnWarheadDetonating(WarheadDetonatingEventArgs ev) => CurrentEvent.Value?.OnWarheadDetonating(ev);
		public override void OnWarheadDetonated(WarheadDetonatedEventArgs ev) => CurrentEvent.Value?.OnWarheadDetonated(ev);
	}
}
