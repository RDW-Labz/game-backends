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

using open-source-rts-game-engine.Mods.Common.Traits;
using open-source-rts-game-engine.Scripting;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Scripting
{
	[ScriptPropertyGroup("General")]
	public class RepairableBuildingProperties : ScriptActorProperties, Requires<RepairableBuildingInfo>
	{
		readonly RepairableBuilding rb;

		public RepairableBuildingProperties(ScriptContext context, Actor self)
			: base(context, self)
		{
			rb = self.Trait<RepairableBuilding>();
		}

		[Desc("Start repairs on this building. `repairer` can be an allied player.")]
		public void StartBuildingRepairs(Player repairer = null)
		{
			repairer ??= Self.Owner;

			if (!rb.Repairers.Contains(repairer))
				rb.RepairBuilding(Self, repairer);
		}

		[Desc("Stop repairs on this building. `repairer` can be an allied player.")]
		public void StopBuildingRepairs(Player repairer = null)
		{
			repairer ??= Self.Owner;

			if (rb.RepairActive && rb.Repairers.Contains(repairer))
				rb.RepairBuilding(Self, repairer);
		}
	}
}
