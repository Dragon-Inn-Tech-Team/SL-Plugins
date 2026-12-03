using CustomCommands.Core.Event;
using CustomPlayerEffects;
using InventorySystem.Items;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Features.Console;
using LabApi.Features.Stores;
using LabApi.Features.Wrappers;
using MapGeneration.Distributors;
using MEC;
using PlayerRoles;
using PlayerRoles.FirstPersonControl;
using PlayerRoles.RoleAssign;
using PlayerStatsSystem;
using RedRightHand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace CustomCommands.Features.CustomEvents.Events
{
	public class Murder : CustomEventRound
	{
		public class MurderDataStore : CustomDataStore
		{
			public MurderDataStore(Player owner) : base(owner)
			{
			}

			public string Role { get; set; }
			public int Clues = 0;
		}

		string[] phoneticAlphabet =
		[
			"Alpha",
			"Bravo",
			"Charlie",
			"Delta",
			"Echo",
			"Foxtrot",
			"Golf",
			"Hotel",
			"India",
			"Juliett",
			"Kilo",
			"Lima",
			"Mike",
			"November",
			"Oscar",
			"Papa",
			"Quebec",
			"Romeo",
			"Sierra",
			"Tango",
			"Uniform",
			"Victor",
			"Whiskey",
			"Xray",
			"Yankee",
			"Zulu"
		];

		System.Random rand = new System.Random();

		public override void OnServerRoundStarted()
		{
			base.OnServerRoundStarted();

			int murderers = Mathf.Clamp((int)Math.Floor((double)(Player.Count / 8)), 1, 10);
			int detectives = Mathf.Clamp((int)Math.Floor((double)(Player.Count / 8)), 1, 10);
			int remainingPlayers = Player.Count - 1;
			rand = new System.Random();

			foreach (Player plr in Player.GetAll())
			{
				if (plr.IsHost || plr.Role == RoleTypeId.Overwatch)
					continue;

				plr.SetRole(RoleTypeId.ClassD, flags: RoleSpawnFlags.None);

				if ((murderers > 0 && rand.Next(0, 5) < 3) || remainingPlayers < murderers)
				{
					plr.AddItem(ItemType.SCP1509);

					plr.GetDataStore<MurderDataStore>().Role = "murderer";

					plr.SendHint($"You are a <color=red>murderer</color>\nYou must murder the innocents and detectives", 5);
					murderers--;
				}
				else if ((detectives > 0 && rand.Next(0, 5) < 3) || remainingPlayers < detectives)
				{
					plr.AddFirearmWithAttachments(ItemType.GunRevolver);
					plr.AddAmmo(ItemType.Ammo44cal, 24);
					plr.CustomInfo = $"Detective";

					plr.GetDataStore<MurderDataStore>().Role = "detective";

					plr.SendHint($"You are a <color=blue>Detective</color>\nYou must stop the murderers", 5);
					detectives--;
				}
				else
				{
					plr.GetDataStore<MurderDataStore>().Role = "innocent";

					plr.SendHint($"You are an <color=green>Innocent</color>\nCollect coins to help stop the murderers", 5);
				}
				remainingPlayers--;

				plr.Position = plr.GetSafeSpawn();

				plr.MaxHealth = 10;
				plr.Health = 10;
				plr.DisplayName = $"{phoneticAlphabet[rand.Next(phoneticAlphabet.Length)]} {phoneticAlphabet[rand.Next(phoneticAlphabet.Length)]}";

				(plr.RoleBase as IFpcRole).FpcModule.FallDamageSettings.Enabled = false;
			}
		}

		public IEnumerable<Player> GetPlayers(string role = "murderer")
		{
			return Player.GetAll().Where(p => p.GetDataStore<MurderDataStore>().Role == role);
		}

		public void UpdateClues(Player player)
		{
			var clues = player.GetDataStore<MurderDataStore>().Clues;
			if(clues == 15)
			{
				player.AddFirearmWithAttachments(ItemType.GunRevolver);
				player.AddAmmo(ItemType.Ammo44cal, 24);

				player.SendHint($"You have found a gun");
			}
			else if(clues == 30)
			{
				var murderers = GetPlayers().ToArray();

				var hint = murderers[rand.Next(murderers.Count())].DisplayName.Split(' ')[rand.Next(2)];

				player.SendHint($"You found a clue\nA murderer's name contains \'{hint}\'");
			}
		}

		public override bool CheckEndConditions()
		{
			var m = GetPlayers().Count();
			var d = GetPlayers("detective").Count();
			var i = GetPlayers("innocent").Count();

			return m == 0 || d == 0 && i == 0;
		}

		public override RoundSummary.LeadingTeam GetLeadingTeam()
		{
			var m = GetPlayers().Count();
			var d = GetPlayers("detective").Count();
			var i = GetPlayers("innocent").Count();

			if (m == 0)
				return RoundSummary.LeadingTeam.ChaosInsurgency;
			else if (d == 0 && i == 0)
				return RoundSummary.LeadingTeam.Anomalies;
			else return RoundSummary.LeadingTeam.Draw;
		}

		public override void OnPlayerSearchingPickup(PlayerSearchingPickupEventArgs ev)
		{
			if (ev.Pickup.Type == ItemType.Coin)
			{
				if (ev.Player.GetDataStore<MurderDataStore>().Role != "innocent")
					ev.IsAllowed = false;
			}
		}

		public override void OnPlayerPickingUpItem(PlayerPickingUpItemEventArgs ev)
		{
			if (ev.Pickup.Type == ItemType.Coin)
			{
				ev.IsAllowed = false;

				if (ev.Player.GetDataStore<MurderDataStore>().Role != "innocent")
					return;

				ev.Pickup.Destroy();
				ev.Player.GetDataStore<MurderDataStore>().Clues++;

				ev.Player.SendHint($"You now have {ev.Player.GetDataStore<MurderDataStore>().Clues} clue(s)");

				UpdateClues(ev.Player);
			}
		}

		public override void OnPlayerDying(PlayerDyingEventArgs ev)
		{
			if (ev.DamageHandler is AttackerDamageHandler)
			{
				if(ev.Attacker.GetDataStore<MurderDataStore>().Role == "detective" && ev.Player.GetDataStore<MurderDataStore>().Role == "innocent")
				{
					var item = ev.Attacker.CurrentItem;
					var pickup = ev.Attacker.CurrentItem.DropItem();

					var rigidbody = pickup.GameObject.GetComponent<Rigidbody>();
					rigidbody.linearVelocity = ev.Attacker.Velocity + ev.Attacker.Camera.forward * 15f * Mathf.Clamp01(Mathf.InverseLerp(7f, 0.1f, rigidbody.mass) + 0.3f);
					rigidbody.angularVelocity = Vector3.Lerp(item.Base.ThrowSettings.RandomTorqueA, item.Base.ThrowSettings.RandomTorqueB, UnityEngine.Random.value);

					ev.Attacker.EnableEffect<Slowness>(80, 10);
					ev.Attacker.EnableEffect<Blindness>(80, 10);

					ev.Attacker.SendHint($"You killed an <color=green>Innocent</color>", 5);
				}
			}


			if (ev.Player.GetDataStore<MurderDataStore>().Role == "murderer")
				ev.Player.ClearInventory();

			ev.Player.GetDataStore<MurderDataStore>().Role = "dead";
		}

		public override void OnServerItemSpawned(ItemSpawnedEventArgs ev)
		{
			if (ev.Pickup.Type != ItemType.Coin)
			{
				Pickup.Create(ItemType.Coin, ev.Pickup.Position);
				ev.Pickup.Destroy();
			}
		}

		public override void OnPlayerChangedItem(PlayerChangedItemEventArgs ev)
		{
			
		}

		public override void OnPlayerDroppingItem(PlayerDroppingItemEventArgs ev)
		{
			ev.IsAllowed = false;
		}

		public override void OnPlayerDroppingAmmo(PlayerDroppingAmmoEventArgs ev)
		{
			ev.IsAllowed = false;
		}

		public override void OnPlayerThrowingItem(PlayerThrowingItemEventArgs ev)
		{
			ev.IsAllowed = false;
		}

		public override void OnPlayerCuffing(PlayerCuffingEventArgs ev)
		{
			ev.IsAllowed = false;
		}
	}
}
