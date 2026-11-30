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

using System.Collections.Generic;

namespace open-source-rts-game-engine.Mods.Common.UpdateRules.Rules
{
	public class RemoveAlwaysVisible : UpdateRule
	{
		public override string Name => "Remove AlwaysVisible";
		public override string Description => "AlwaysVisible trait was removed and now is the default behavior.";

		public override IEnumerable<string> UpdateActorNode(ModData modData, MiniYamlNodeBuilder actorNode)
		{
			actorNode.RemoveNodes("AlwaysVisible");
			yield break;
		}
	}
}
