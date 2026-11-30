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
using open-source-rts-game-engine.Mods.Common.Traits;
using open-source-rts-game-engine.Scripting;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Scripting
{
	[ScriptPropertyGroup("Support Powers")]
	public class NukeProperties : ScriptActorProperties, Requires<NukePowerInfo>
	{
		readonly NukePower np;

		public NukeProperties(ScriptContext context, Actor self)
			: base(context, self)
		{
			np = self.TraitsImplementing<NukePower>().First();
		}

		[Desc("Activate the actor's NukePower.")]
		public void ActivateNukePower(CPos target)
		{
			np.Activate(Self, Self.World.Map.CenterOfCell(target));

			foreach (var notify in Self.TraitsImplementing<INotifySupportPower>())
				notify.Activated(Self, np.Info.OrderName);
		}
	}
}
