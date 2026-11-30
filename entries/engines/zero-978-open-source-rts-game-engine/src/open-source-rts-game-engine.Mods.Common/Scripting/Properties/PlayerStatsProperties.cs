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
	[ScriptPropertyGroup("Player")]
	public class PlayerStatsProperties : ScriptPlayerProperties, Requires<PlayerStatisticsInfo>
	{
		readonly PlayerStatistics stats;

		public PlayerStatsProperties(ScriptContext context, Player player)
			: base(context, player)
		{
			stats = player.PlayerActor.Trait<PlayerStatistics>();
		}

		[Desc("The combined value of units killed by this player.")]
		public int KillsCost => stats.KillsCost;

		[Desc("The combined value of all units lost by this player.")]
		public int DeathsCost => stats.DeathsCost;

		[Desc("The total number of units killed by this player.")]
		public int UnitsKilled => stats.UnitsKilled;

		[Desc("The total number of units lost by this player.")]
		public int UnitsLost => stats.UnitsDead;

		[Desc("The total number of buildings killed by this player.")]
		public int BuildingsKilled => stats.BuildingsKilled;

		[Desc("The total number of buildings lost by this player.")]
		public int BuildingsLost => stats.BuildingsDead;
	}
}
