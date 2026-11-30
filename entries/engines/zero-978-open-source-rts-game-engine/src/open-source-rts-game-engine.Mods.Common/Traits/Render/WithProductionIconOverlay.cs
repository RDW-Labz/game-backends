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

using System.Collections.Immutable;
using System.Linq;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Traits.Render
{
	[Desc("Displays overlays from `ProductionIconOverlayManager` with matching types when defined prerequisites are granted.")]
	public class WithProductionIconOverlayInfo : TraitInfo<WithProductionIconOverlay>, IRulesetLoaded
	{
		[FieldLoader.Require]
		public readonly ImmutableArray<string> Types = [];

		public readonly ImmutableArray<string> Prerequisites = [];

		public virtual void RulesetLoaded(Ruleset rules, ActorInfo ai)
		{
			foreach (var type in Types)
			{
				if (!rules.Actors[SystemActors.Player].TraitInfos<ProductionIconOverlayManagerInfo>().Any(piom => piom.Type == type))
					throw new YamlException($"A 'ProductionIconOverlayManager' with type '{type}' doesn't exist.");

				if (ai.TraitInfos<WithProductionIconOverlayInfo>().Any(wpio => wpio != this && wpio.Types.Contains(type)))
					throw new YamlException($"Multiple 'WithProductionIconOverlay's with type '{type}' exist on the actor.");
			}
		}
	}

	public class WithProductionIconOverlay { }
}
