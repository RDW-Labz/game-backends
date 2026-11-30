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
using open-source-rts-game-engine.Graphics;
using open-source-rts-game-engine.Mods.Common.Widgets;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Traits
{
	[TraitLocation(SystemActors.EditorWorld)]
	[Desc("Required for the map editor to work. Attach this to the world actor.")]
	public class EditorCursorLayerInfo : TraitInfo<EditorCursorLayer>, Requires<EditorActorLayerInfo>, Requires<ITiledTerrainRendererInfo> { }

	public class EditorCursorLayer : ITickRender, IRenderAboveShroud, IRenderAnnotations
	{
		IEditorBrush brush;

		static readonly IEnumerable<IRenderable> NoRenderables = [];

		public void SetBrush(IEditorBrush brush)
		{
			this.brush = brush;
		}

		void ITickRender.TickRender(WorldRenderer wr, Actor self)
		{
			brush?.TickRender(wr, self);
		}

		IEnumerable<IRenderable> IRenderAboveShroud.RenderAboveShroud(Actor self, WorldRenderer wr)
		{
			return brush?.RenderAboveShroud(self, wr) ?? NoRenderables;
		}

		bool IRenderAboveShroud.SpatiallyPartitionable => false;

		public IEnumerable<IRenderable> RenderAnnotations(Actor self, WorldRenderer wr)
		{
			return brush?.RenderAnnotations(self, wr) ?? NoRenderables;
		}

		bool IRenderAnnotations.SpatiallyPartitionable => false;
	}
}
