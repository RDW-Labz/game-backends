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

using open-source-rts-game-engine.Primitives;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Traits.Radar
{
	public class RadarColorFromTerrainInfo : TraitInfo
	{
		[FieldLoader.Require]
		public readonly string Terrain;

		public Color GetColorFromTerrain(World world)
		{
			var terrainInfo = world.Map.Rules.TerrainInfo;
			return terrainInfo.TerrainTypes[terrainInfo.GetTerrainIndex(Terrain)].Color;
		}

		public override object Create(ActorInitializer init) { return new RadarColorFromTerrain(init.Self, this); }
	}

	public class RadarColorFromTerrain : IRadarColorModifier
	{
		readonly Color c;

		public RadarColorFromTerrain(Actor self, RadarColorFromTerrainInfo info)
		{
			c = info.GetColorFromTerrain(self.World);
		}

		public Color RadarColorOverride(Actor self, Color color) { return c; }
	}
}
