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
using System.Collections.Immutable;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Traits
{
	public class MapEditorDataInfo : TraitInfo<MapEditorData>
	{
		public readonly FrozenSet<string> RequireTilesets = null;
		public readonly FrozenSet<string> ExcludeTilesets = null;
		public readonly ImmutableArray<string> Categories;
	}

	public class MapEditorData { }
}
