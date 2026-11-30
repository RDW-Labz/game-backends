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

using System.Linq;
using Eluant;
using open-source-rts-game-engine.Mods.Cnc.Activities;
using open-source-rts-game-engine.Mods.Cnc.Traits;
using open-source-rts-game-engine.Scripting;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Cnc.Scripting
{
	[ScriptPropertyGroup("Ability")]
	public class InfiltrateProperties : ScriptActorProperties, Requires<InfiltratesInfo>
	{
		readonly Infiltrates[] infiltratesTraits;

		public InfiltrateProperties(ScriptContext context, Actor self)
			: base(context, self)
		{
			infiltratesTraits = Self.TraitsImplementing<Infiltrates>().ToArray();
		}

		[Desc("Infiltrate the target actor.")]
		public void Infiltrate(Actor target)
		{
			var infiltrates = infiltratesTraits.FirstOrDefault(x => !x.IsTraitDisabled && x.Info.Types.Overlaps(target.GetEnabledTargetTypes()));

			if (infiltrates == null)
				throw new LuaException($"{Self} tried to infiltrate invalid target {target}!");

			// NB: Scripted actions get no visible targetlines.
			Self.QueueActivity(new Infiltrate(Self, Target.FromActor(target), infiltrates, null));
		}
	}
}
