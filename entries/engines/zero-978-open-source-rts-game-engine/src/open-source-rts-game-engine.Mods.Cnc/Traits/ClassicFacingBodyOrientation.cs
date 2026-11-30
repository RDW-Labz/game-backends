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

namespace open-source-rts-game-engine.Mods.Cnc.Traits
{
	[Desc("Fudge the coordinate system angles like the early games (for sprite sequences that use classic facing fudge).")]
	public class ClassicFacingBodyOrientationInfo : BodyOrientationInfo
	{
		public override WAngle QuantizeFacing(WAngle facing, int facings)
		{
			// Quantization disabled
			if (facings == 0)
				return facing;

			return Util.ClassicQuantizeFacing(facing, facings);
		}

		public override object Create(ActorInitializer init) { return new ClassicFacingBodyOrientation(init, this); }
	}

	public class ClassicFacingBodyOrientation : BodyOrientation
	{
		public ClassicFacingBodyOrientation(ActorInitializer init, ClassicFacingBodyOrientationInfo info)
			: base(init, info) { }
	}
}
