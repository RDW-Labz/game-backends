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
using open-source-rts-game-engine.Mods.Cnc.Traits;
using open-source-rts-game-engine.Scripting;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Cnc.Scripting
{
	[ScriptPropertyGroup("Support Powers")]
	public class IonCannonProperties : ScriptActorProperties, Requires<IonCannonPowerInfo>
	{
		readonly IonCannonPower icp;

		public IonCannonProperties(ScriptContext context, Actor self)
			: base(context, self)
		{
			icp = self.TraitsImplementing<IonCannonPower>().First();
		}

		[Desc("Activate the actor's IonCannonPower.")]
		public void ActivateIonCannon(CPos target)
		{
			icp.Activate(Self, Target.FromCell(Self.World, target));
		}
	}
}
