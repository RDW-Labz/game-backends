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

using open-source-rts-game-engine.Support;
using Activity = open-source-rts-game-engine.Activities.Activity;

namespace open-source-rts-game-engine.Traits
{
	public static class ActivityUtils
	{
		public static Activity RunActivity(Actor self, Activity act)
		{
			// PERF: This is a hot path and must run with minimal added overhead.
			if (act == null)
				return act;

			var start = PerfTickLogger.GetTimestamp();
			do
			{
				var prev = act;
				act = act.TickOuter(self);
				start = PerfTickLogger.LogLongTick(start, "Activity", prev);
				if (act == prev)
					break;
			}
			while (act != null);

			return act;
		}
	}
}
