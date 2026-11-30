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

namespace open-source-rts-game-engine.Traits
{
	[TraitLocation(SystemActors.World)]
	[Desc("Checks for pause related desyncs. Attach this to the world actor.")]
	public class DebugPauseStateInfo : TraitInfo
	{
		public override object Create(ActorInitializer init) { return new DebugPauseState(init.World); }
	}

	public class DebugPauseState : ISync
	{
		readonly World world;

		[VerifySync]
		public bool IsWorldPaused => world.Paused;

		public DebugPauseState(World world) { this.world = world; }
	}
}
