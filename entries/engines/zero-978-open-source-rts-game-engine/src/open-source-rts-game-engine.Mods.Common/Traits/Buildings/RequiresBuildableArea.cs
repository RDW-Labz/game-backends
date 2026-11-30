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

using System.Collections.Frozen;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Traits
{
	[Desc("This actor requires another actor with 'GivesBuildableArea' trait around to be placed.")]
	public class RequiresBuildableAreaInfo : TraitInfo<RequiresBuildableArea>, Requires<BuildingInfo>
	{
		[FieldLoader.Require]
		[Desc("Types of buildable are this actor requires.")]
		public readonly FrozenSet<string> AreaTypes = [];

		[Desc("Maximum range from the actor with 'GivesBuildableArea' this can be placed at.")]
		public readonly int Adjacent = 2;
	}

	public class RequiresBuildableArea { }
}
