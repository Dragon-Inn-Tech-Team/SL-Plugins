using CustomCommands.Core.Event;
using Interactables.Interobjects.DoorUtils;
using InventorySystem.Items.Firearms.Attachments;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.Scp079Events;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Features.Extensions;
using LabApi.Features.Wrappers;
using MapGeneration;
using MEC;
using PlayerRoles.FirstPersonControl.Spawnpoints;
using PlayerRoles.PlayableScps.Scp049;
using PlayerRoles.PlayableScps.Scp079;
using RedRightHand;
using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;
using Logger = LabApi.Features.Console.Logger;
using PlayerRoles;

namespace CustomCommands.Features.CustomEvents.Events
{
	//Scientists vs 939 in heavy containment with all lights out.
	//They have 8 minutes to enable all 3 generators. They each have a flashlight and 05 keycard.
	//If they fail, all scientists die. If they succeed, all 939s die.
	//If you die, you die and are stuck in spectator.
	public class HideAndSeek : CustomEventRound
	{
		BreakableWindow containmentWindow;

		public override void OnServerRoundStarted()
		{
			containmentWindow = Object.FindAnyObjectByType<Scp079Recontainer>().GetPrivateField<BreakableWindow>("_activatorGlass");

			RoleExtensions.TryGetRoleBase<Scp049Role>(PlayerRoles.RoleTypeId.Scp049, out var role);
			role.SpawnpointHandler.TryGetSpawnpoint(out Vector3 hunterSpawnPos, out float rotation);

			var humanSpawn = Room.Get(RoomName.HczServers).First();
			int scps = Mathf.Clamp((int)Math.Floor((double)(Player.Count / 7)), 1, 10);
			int remainingPlayers = Player.Count - 1;
			var rand = new System.Random();

			foreach (Player plr in Player.GetAll())
			{
				if (plr.IsHost || plr.Role == RoleTypeId.Overwatch)
					continue;

				if ((scps > 0 && rand.Next(0, 2) == 1) || remainingPlayers < scps)
				{
					plr.SendBroadcast("You will spawn in 15 seconds", 15, shouldClearPrevious: true);
					plr.SetRole(RoleTypeId.Tutorial);
					scps--;

					Timing.CallDelayed(15, () =>
					{
						if(Round.IsRoundInProgress)
							SpawnPlayerAsHunter(plr, hunterSpawnPos);
					});
				}
				else
				{
					SpawnPlayerAsHuman(plr);
					plr.Position = humanSpawn.Position + Vector3.up;
					plr.SendBroadcast("The hunters will release in 15 seconds", 15, shouldClearPrevious: true);
				}
				remainingPlayers--;
			}
			Map.TurnOffLights(100000f);
		}

		public void SpawnPlayerAsHunter(Player player, Vector3 spawnPos)
		{
			player.SetRole(RoleTypeId.Scp939, RoleChangeReason.RemoteAdmin, RoleSpawnFlags.None);
			player.Position = spawnPos + Vector3.up;
		}

		public void SpawnPlayerAsHuman(Player player)
		{
			player.SetRole(RoleTypeId.Scientist, RoleChangeReason.RemoteAdmin, RoleSpawnFlags.None);
			player.ClearInventory();
			player.AddItem(ItemType.KeycardO5);
			player.AddItem(ItemType.Flashlight);
		}

		public override bool CheckEndConditions() => containmentWindow.IsBroken || !Player.GetAll().Any(p => p.IsHuman);
		public override RoundSummary.LeadingTeam GetLeadingTeam()
		{
			if (containmentWindow.IsBroken)
				return RoundSummary.LeadingTeam.FacilityForces;
			else if (!Player.GetAll().Any(p => p.IsHuman))
				return RoundSummary.LeadingTeam.Anomalies;
			else
				return RoundSummary.LeadingTeam.Draw;
		}
	}
}
