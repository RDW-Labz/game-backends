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

using open-source-rts-game-engine.Graphics;
using open-source-rts-game-engine.Mods.Common.Traits;
using open-source-rts-game-engine.Primitives;
using open-source-rts-game-engine.Widgets;

namespace open-source-rts-game-engine.Mods.Common.Widgets.Logic.Ingame
{
	public class DebugLogic : ChromeLogic
	{
		[ObjectCreator.UseCtor]
		public DebugLogic(Widget widget, World world, WorldRenderer worldRenderer)
		{
			var geometryOverlay = world.WorldActor.TraitOrDefault<TerrainGeometryOverlay>();
			if (geometryOverlay != null)
			{
				var labelWidget = widget.Get<LabelWidget>("DEBUG_TEXT");

				var cellPosText = new CachedTransform<int2, string>(t =>
				{
					var cell = worldRenderer.Viewport.ViewToWorld(Viewport.LastMousePos);
					var map = worldRenderer.World.Map;
					var wpos = map.CenterOfCell(cell);
					return map.Height.Contains(cell) ? $"({cell},{map.Height[cell]}) ({wpos})" : "";
				});

				labelWidget.GetText = () => cellPosText.Update(Viewport.LastMousePos);

				labelWidget.IsVisible = () => geometryOverlay.Enabled;
			}
		}
	}
}
