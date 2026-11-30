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

namespace open-source-rts-game-engine.Mods.Common
{
	public static class ShroudExts
	{
		public static bool AnyExplored(this Shroud shroud, (CPos Cell, SubCell SubCell)[] cells)
		{
			// PERF: Avoid LINQ.
			foreach (var cell in cells)
				if (shroud.IsExplored(cell.Cell))
					return true;

			return false;
		}

		public static bool AnyExplored(this Shroud shroud, PPos[] puvs)
		{
			// PERF: Avoid LINQ.
			foreach (var puv in puvs)
				if (shroud.IsExplored(puv))
					return true;

			return false;
		}

		public static bool AnyVisible(this Shroud shroud, (CPos Cell, SubCell SubCell)[] cells)
		{
			// PERF: Avoid LINQ.
			foreach (var cell in cells)
				if (shroud.IsVisible(cell.Cell))
					return true;

			return false;
		}
	}
}
