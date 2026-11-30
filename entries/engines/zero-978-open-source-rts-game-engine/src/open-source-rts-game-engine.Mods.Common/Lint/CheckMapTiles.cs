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

using System;

namespace open-source-rts-game-engine.Mods.Common.Lint
{
	public class CheckMapTiles : ILintMapPass
	{
		public void Run(Action<string> emitError, Action<string> emitWarning, ModData modData, Map map)
		{
			foreach (var kv in map.ReplacedInvalidTerrainTiles)
				emitError($"Cell `{kv.Key}` references invalid terrain tile `{kv.Value}`.");
		}
	}
}
