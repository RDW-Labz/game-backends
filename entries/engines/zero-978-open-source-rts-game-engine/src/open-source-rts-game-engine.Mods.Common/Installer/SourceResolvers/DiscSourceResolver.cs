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
using System.Linq;

namespace open-source-rts-game-engine.Mods.Common.Installer
{
	public class DiscSourceResolver : ISourceResolver
	{
		public string FindSourcePath(ModContent.ModSource source)
		{
			var volumes = DriveInfo.GetDrives()
				.Where(d =>
				{
					if (d.DriveType == DriveType.CDRom && d.IsReady)
						return true;

					// HACK: the "TFD" DVD is detected as a fixed udf-formatted drive on OSX
					if (d.DriveType == DriveType.Fixed && d.DriveFormat == "udf")
						return true;

					return false;
				})
				.Select(v => v.RootDirectory.FullName);

			if (Platform.CurrentPlatform == PlatformType.Linux)
			{
				// Outside of Gnome, most mounting tools on Linux don't set DriveType.CDRom
				// so provide a fallback by allowing users to manually mount images on known paths
				volumes = volumes.Concat(
				[
					"/media/open-source-rts-game-engine",
					"/media/" + Environment.UserName + "/open-source-rts-game-engine",
					"/mnt/open-source-rts-game-engine"
				]);
			}

			foreach (var volume in volumes)
				if (InstallerUtils.IsValidSourcePath(volume, source))
					return volume;

			return null;
		}

		public Availability GetAvailability()
		{
			return Availability.GameSource;
		}
	}
}
