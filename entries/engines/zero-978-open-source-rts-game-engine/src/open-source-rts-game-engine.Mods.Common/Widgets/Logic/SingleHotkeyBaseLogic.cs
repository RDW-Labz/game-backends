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
using open-source-rts-game-engine.Widgets;

namespace open-source-rts-game-engine.Mods.Common.Widgets.Logic
{
	public abstract class SingleHotkeyBaseLogic : ChromeLogic
	{
		protected SingleHotkeyBaseLogic(Widget widget, ModData modData, string argName, string parentName, Dictionary<string, MiniYaml> logicArgs)
		{
			var namedKey = new HotkeyReference();
			if (logicArgs.TryGetValue(argName, out var yaml))
				namedKey = modData.Hotkeys[yaml.Value];

			var keyhandler = widget.Get<LogicKeyListenerWidget>(parentName);
			keyhandler.AddHandler(e =>
			{
				if (e.Event == KeyInputEvent.Down && namedKey.IsActivatedBy(e))
					return OnHotkeyActivated(e);

				return false;
			});
		}

		protected abstract bool OnHotkeyActivated(KeyInput e);
	}
}
