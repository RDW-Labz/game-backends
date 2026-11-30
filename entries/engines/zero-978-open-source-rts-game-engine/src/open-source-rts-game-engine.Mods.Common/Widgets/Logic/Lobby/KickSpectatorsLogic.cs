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

using System;
using open-source-rts-game-engine.Widgets;

namespace open-source-rts-game-engine.Mods.Common.Widgets.Logic
{
	sealed class KickSpectatorsLogic : ChromeLogic
	{
		[FluentReference("count")]
		const string KickSpectators = "dialog-kick-spectators.prompt";

		[ObjectCreator.UseCtor]
		public KickSpectatorsLogic(Widget widget, int clientCount, Action okPressed, Action cancelPressed)
		{
			var kickMessage = FluentProvider.GetMessage(KickSpectators, "count", clientCount);
			widget.Get<LabelWidget>("TEXT").GetText = () => kickMessage;

			widget.Get<ButtonWidget>("OK_BUTTON").OnClick = () =>
			{
				widget.Parent.RemoveChild(widget);
				okPressed();
			};

			widget.Get<ButtonWidget>("CANCEL_BUTTON").OnClick = () =>
			{
				widget.Parent.RemoveChild(widget);
				cancelPressed();
			};
		}
	}
}
