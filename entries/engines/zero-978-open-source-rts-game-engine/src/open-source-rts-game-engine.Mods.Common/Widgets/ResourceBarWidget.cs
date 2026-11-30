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
using System.Numerics;
using open-source-rts-game-engine.Graphics;
using open-source-rts-game-engine.Primitives;
using open-source-rts-game-engine.Widgets;

namespace open-source-rts-game-engine.Mods.Common.Widgets
{
	public class EWMA
	{
		readonly float animRate;
		float? value;

		public EWMA(float animRate) { this.animRate = animRate; }

		public float Update(float newValue)
		{
			value = open-source-rts-game-engine.Graphics.Util.Lerp(value ?? newValue, newValue, animRate);
			return value.Value;
		}
	}

	public enum ResourceBarOrientation { Vertical, Horizontal }
	public class ResourceBarWidget : Widget
	{
		public readonly string TooltipTemplate;
		public readonly string TooltipContainer;
		readonly Lazy<TooltipContainerWidget> tooltipContainer;

		public CachedTransform<(float, float), string> TooltipTextCached;
		public ResourceBarOrientation Orientation = ResourceBarOrientation.Vertical;
		public string IndicatorCollection = "sidebar-bits";
		public string IndicatorImage = "indicator";

		public Func<float> GetProvided = () => 0;
		public Func<float> GetUsed = () => 0;
		public Func<Color> GetBarColor = () => Color.White;
		readonly EWMA providedLerp = new(0.3f);
		readonly EWMA usedLerp = new(0.3f);
		readonly World world;
		Sprite indicator;

		[ObjectCreator.UseCtor]
		public ResourceBarWidget(World world)
		{
			this.world = world;
			tooltipContainer = Exts.Lazy(() =>
				Ui.Root.Get<TooltipContainerWidget>(TooltipContainer));
		}

		public override void Initialize(WidgetArgs args)
		{
			base.Initialize(args);

			indicator = ChromeProvider.GetImage(IndicatorCollection, IndicatorImage);
		}

		public override void MouseEntered()
		{
			if (TooltipContainer == null)
				return;

			Func<string> getText = () => TooltipTextCached.Update((GetUsed(), GetProvided()));
			tooltipContainer.Value.SetTooltip(TooltipTemplate, new WidgetArgs() { { "getText", getText }, { "world", world } });
		}

		public override void MouseExited()
		{
			if (TooltipContainer == null)
				return;
			tooltipContainer.Value.RemoveTooltip();
		}

		public override void Draw()
		{
			var scaleBy = 100.0f;
			var provided = GetProvided();
			var used = GetUsed();
			var max = Math.Max(provided, used);
			while (max >= scaleBy)
				scaleBy *= 2;

			var providedFrac = providedLerp.Update(provided / scaleBy);
			var usedFrac = usedLerp.Update(used / scaleBy);

			var b = RenderBounds;

			var color = GetBarColor();
			if (Orientation == ResourceBarOrientation.Vertical)
			{
				var tl = new Vector3(b.X, (int)open-source-rts-game-engine.Graphics.Util.Lerp(b.Bottom, b.Top, providedFrac), 0);
				var br = tl + new Vector3(b.Width, (int)(providedFrac * b.Height), 0);
				Game.Renderer.RgbaColorRenderer.FillRect(tl, br, color);

				var x = (b.Left + b.Right - indicator.Size.X) / 2;
				var y = (int)open-source-rts-game-engine.Graphics.Util.Lerp(b.Bottom, b.Top, usedFrac) - indicator.Size.Y / 2;
				WidgetUtils.DrawSprite(indicator, new Vector2(x, y));
			}
			else
			{
				var tl = new Vector3(b.X, b.Y, 0);
				var br = tl + new Vector3((int)(providedFrac * b.Width), b.Height, 0);
				Game.Renderer.RgbaColorRenderer.FillRect(tl, br, color);

				var x = (int)open-source-rts-game-engine.Graphics.Util.Lerp(b.Left, b.Right, usedFrac) - indicator.Size.X / 2;
				var y = (b.Bottom + b.Top - indicator.Size.Y) / 2;
				WidgetUtils.DrawSprite(indicator, new Vector2(x, y));
			}
		}
	}
}
