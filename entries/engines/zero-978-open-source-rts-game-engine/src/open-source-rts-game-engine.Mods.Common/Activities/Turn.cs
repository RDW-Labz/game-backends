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

using open-source-rts-game-engine.Activities;
using open-source-rts-game-engine.Mods.Common.Traits;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Activities
{
	public class Turn : Activity
	{
		readonly Mobile mobile;
		readonly IFacing facing;
		readonly WAngle desiredFacing;

		public Turn(Actor self, WAngle desiredFacing)
		{
			mobile = self.TraitOrDefault<Mobile>();
			facing = self.Trait<IFacing>();
			this.desiredFacing = desiredFacing;
		}

		public override bool Tick(Actor self)
		{
			if (IsCanceling)
				return true;

			if (mobile != null && (mobile.IsTraitDisabled || mobile.IsTraitPaused))
				return false;

			if (desiredFacing == facing.Facing)
				return true;

			facing.Facing = Util.TickFacing(facing.Facing, desiredFacing, facing.TurnSpeed);

			return false;
		}
	}
}
