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
using open-source-rts-game-engine.Scripting;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Scripting
{
	[ScriptPropertyGroup("General")]
	public class SellableProperties : ScriptActorProperties, Requires<SellableInfo>
	{
		public SellableProperties(ScriptContext context, Actor self)
			: base(context, self) { }

		[Desc("Start selling the actor.")]
		public void Sell()
		{
			// PERF: No trait lookup cache in the constructor to avoid doing it for all buildings except just the ones getting sold.
			Self.Trait<Sellable>().Sell(Self);
		}
	}
}
