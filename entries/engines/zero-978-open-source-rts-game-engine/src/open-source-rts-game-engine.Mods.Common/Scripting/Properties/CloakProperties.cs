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
	[ScriptPropertyGroup("Cloak")]
	public class CloakProperties : ScriptActorProperties, Requires<CloakInfo>
	{
		readonly Cloak[] cloaks;

		public CloakProperties(ScriptContext context, Actor self)
			: base(context, self)
		{
			cloaks = self.TraitsImplementing<Cloak>().ToArray();
		}

		[Desc("Returns true if the actor is cloaked.")]
		public bool IsCloaked
		{
			get
			{
				return cloaks.Any(c => c.Cloaked);
			}
		}
	}
}
