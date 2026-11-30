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

using open-source-rts-game-engine.Widgets;

namespace open-source-rts-game-engine.Mods.Common.Widgets
{
	public class WorldLabelWithTooltipWidget : LabelWithTooltipWidget
	{
		readonly World world;

		[ObjectCreator.UseCtor]
		public WorldLabelWithTooltipWidget(ModData modData, World world)
			: base(modData)
		{
			this.world = world;
		}

		protected WorldLabelWithTooltipWidget(WorldLabelWithTooltipWidget other)
			: base(other)
		{
			world = other.world;
		}

		public override WorldLabelWithTooltipWidget Clone() { return new WorldLabelWithTooltipWidget(this); }

		public override void MouseEntered()
		{
			if (TooltipContainer == null)
				return;

			if (GetTooltipText != null)
				tooltipContainer.Value.SetTooltip(TooltipTemplate, new WidgetArgs() { { "getText", GetTooltipText }, { "world", world } });
		}
	}
}
