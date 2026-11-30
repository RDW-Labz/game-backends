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
using System.IO;
using open-source-rts-game-engine.FileSystem;

namespace open-source-rts-game-engine.Mods.D2k.UtilityCommands
{
	sealed class ImportD2kMapCommand : IUtilityCommand
	{
		string IUtilityCommand.Name => "--import-d2k-map";

		bool IUtilityCommand.ValidateArguments(string[] args)
		{
			return args.Length >= 3;
		}

		[Desc("FILENAME", "TILESET", "Convert a legacy Dune 2000 MAP file to the open-source-rts-game-engine format.")]
		void IUtilityCommand.Run(Utility utility, string[] args)
		{
			// HACK: The engine code assumes that Game.modData is set.
			Game.ModData = utility.ModData;

			var rules = Ruleset.LoadDefaultsForTileSet(utility.ModData, "ARRAKIS");
			var map = D2kMapImporter.Import(args[1], utility.ModData.Manifest.Id, args[2], rules);

			if (map == null)
				return;

			var dest = Path.GetFileNameWithoutExtension(args[1]) + ".oramap";
			map.Save(ZipFileLoader.Create(dest));
			Console.WriteLine(dest + " saved.");
		}
	}
}
