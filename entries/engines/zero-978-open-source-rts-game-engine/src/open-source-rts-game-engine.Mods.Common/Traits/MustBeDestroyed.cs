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

namespace open-source-rts-game-engine.Mods.Common.Traits
{
	[Desc("Actors with this trait must be destroyed for a game to end.")]
	public class MustBeDestroyedInfo : TraitInfo
	{
		[Desc("In a short game only actors that have this value set to true need to be destroyed.")]
		public readonly bool RequiredForShortGame = false;

		public override object Create(ActorInitializer init) { return new MustBeDestroyed(this); }
	}

	public class MustBeDestroyed
	{
		public readonly MustBeDestroyedInfo Info;

		public MustBeDestroyed(MustBeDestroyedInfo info)
		{
			Info = info;
		}
	}
}
