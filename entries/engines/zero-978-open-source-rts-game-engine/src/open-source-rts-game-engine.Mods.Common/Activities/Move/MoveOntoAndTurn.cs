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

namespace open-source-rts-game-engine.Mods.Common.Activities
{
	public class MoveOntoAndTurn : MoveOnto
	{
		readonly WAngle? desiredFacing;

		public MoveOntoAndTurn(Actor self, in Target target, in WVec offset, WAngle? desiredFacing, Color? targetLineColor = null)
			: base(self, target, offset, null, targetLineColor)
		{
			this.desiredFacing = desiredFacing;
		}

		public override bool Tick(Actor self)
		{
			if (base.Tick(self))
			{
				if (!IsCanceling && desiredFacing.HasValue && desiredFacing.Value != Mobile.Facing)
				{
					QueueChild(new Turn(self, desiredFacing.Value));
					return false;
				}

				return true;
			}

			return false;
		}
	}
}
