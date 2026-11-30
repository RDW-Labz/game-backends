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
using open-source-rts-game-engine.Mods.Common.Traits;
using open-source-rts-game-engine.Scripting;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Scripting
{
	[ScriptPropertyGroup("Resources")]
	public class ResourceProperties : ScriptPlayerProperties, Requires<PlayerResourcesInfo>
	{
		readonly PlayerResources pr;

		public ResourceProperties(ScriptContext context, Player player)
			: base(context, player)
		{
			pr = player.PlayerActor.Trait<PlayerResources>();
		}

		[Desc("The amount of harvestable resources held by the player.")]
		public int Resources
		{
			get => pr.Resources;
			set => pr.Resources = value.Clamp(0, pr.ResourceCapacity);
		}

		[Desc("The maximum resource storage of the player.")]
		public int ResourceCapacity => pr.ResourceCapacity;

		[Desc("The amount of cash held by the player.")]
		public int Cash
		{
			get => pr.Cash;
			set => pr.Cash = Math.Max(0, value);
		}
	}
}
