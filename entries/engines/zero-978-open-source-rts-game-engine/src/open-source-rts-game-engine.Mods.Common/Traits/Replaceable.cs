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

namespace open-source-rts-game-engine.Mods.Common.Traits
{
	public class ReplaceableInfo : ConditionalTraitInfo
	{
		[FieldLoader.Require]
		[Desc("Replacement types this Replaceable actor accepts.")]
		public readonly FrozenSet<string> Types = [];

		public override object Create(ActorInitializer init) { return new Replaceable(this); }
	}

	public class Replaceable : ConditionalTrait<ReplaceableInfo>
	{
		public Replaceable(ReplaceableInfo info)
			: base(info) { }
	}
}
