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

using System.Collections.Frozen;
using System.Linq;
using open-source-rts-game-engine.Graphics;
using open-source-rts-game-engine.Mods.Common.Traits;
using open-source-rts-game-engine.Scripting;
using open-source-rts-game-engine.Traits;

namespace open-source-rts-game-engine.Mods.Common.Scripting
{
	[TraitLocation(SystemActors.World)]
	[Desc("Part of the new Lua API.")]
	public class LuaScriptInfo : TraitInfo, Requires<SpawnMapActorsInfo>, NotBefore<SpawnStartingUnitsInfo>
	{
		[Desc("File names with location relative to the map.")]
		public readonly FrozenSet<string> Scripts = [];

		public override object Create(ActorInitializer init) { return new LuaScript(this); }
	}

	public class LuaScript : ITick, IWorldLoaded, INotifyActorDisposing
	{
		readonly LuaScriptInfo info;
		public ScriptContext Context;
		bool disposed;

		public LuaScript(LuaScriptInfo info)
		{
			this.info = info;
		}

		void IWorldLoaded.WorldLoaded(World world, WorldRenderer worldRenderer)
		{
			var scripts = info.Scripts ?? Enumerable.Empty<string>();
			Context = new ScriptContext(world, worldRenderer, scripts);
			Context.WorldLoaded();
		}

		void ITick.Tick(Actor self)
		{
			Context.Tick();
		}

		void INotifyActorDisposing.Disposing(Actor self)
		{
			if (disposed)
				return;

			Context?.Dispose();

			disposed = true;
		}

		public bool FatalErrorOccurred => Context.FatalErrorOccurred;
	}
}
