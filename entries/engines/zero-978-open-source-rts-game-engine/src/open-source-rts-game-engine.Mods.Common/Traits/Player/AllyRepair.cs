#region Copyright & License Information
/*
 * Copyright (c) The open-source-rts-game-engine Developers and Contributors
 * This file is part of open-source-rts-game-engine, which is free software. It is made
 * available to you under the terms of the GNU General Public License
 * as published by the Free Software Foundation, either version 3 of
 * the License, or (at your option) any later version. For more
 * information, see COPYING.
 */
#endregion

using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Traits
{
	[TraitLocation(SystemActors.Player)]
	[Desc("Attach this to the player actor to allow building repair by team mates.")]
	sealed class AllyRepairInfo : TraitInfo<AllyRepair> { }

	sealed class AllyRepair : IResolveOrder
	{
		public void ResolveOrder(Actor self, Order order)
		{
			if (order.OrderString == "RepairBuilding" && order.Target.Type == TargetType.Actor)
			{
				var building = order.Target.Actor;
				if (!building.AppearsFriendlyTo(self))
					return;

				building.TraitOrDefault<RepairableBuilding>()?.RepairBuilding(building, self.Owner);
			}
		}
	}
}
