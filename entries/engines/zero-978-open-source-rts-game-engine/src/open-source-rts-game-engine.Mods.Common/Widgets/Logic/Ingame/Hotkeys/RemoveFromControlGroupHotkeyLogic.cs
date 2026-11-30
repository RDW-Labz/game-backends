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
using System.Linq;
using open-source-rts-game-engine.Mods.Common.Lint;
using open-source-rts-game-engine.Traits;
using open-source-rts-game-engine.Widgets;

namespace open-source-rts-game-engine.Mods.Common.Widgets.Logic.Ingame
{
	[ChromeLogicArgsHotkeys("RemoveFromControlGroupKey")]
	public class RemoveFromControlGroupHotkeyLogic : SingleHotkeyBaseLogic
	{
		readonly ISelection selection;
		readonly World world;

		[ObjectCreator.UseCtor]
		public RemoveFromControlGroupHotkeyLogic(Widget widget, ModData modData, World world, Dictionary<string, MiniYaml> logicArgs)
			: base(widget, modData, "RemoveFromControlGroupKey", "PLAYER_KEYHANDLER", logicArgs)
		{
			selection = world.Selection;
			this.world = world;
		}

		protected override bool OnHotkeyActivated(KeyInput e)
		{
			var selectedActors = selection.Actors
				.Where(a => a.Owner == world.LocalPlayer && a.IsInWorld && !a.IsDead)
				.ToArray();

			foreach (var a in selectedActors)
				world.ControlGroups.RemoveFromControlGroup(a);

			return true;
		}
	}
}
