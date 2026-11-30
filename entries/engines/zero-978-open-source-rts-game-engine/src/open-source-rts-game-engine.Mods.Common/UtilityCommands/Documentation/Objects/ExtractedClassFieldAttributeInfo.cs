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

namespace open-source-rts-game-engine.Mods.Common.UtilityCommands.Documentation.Objects
{
	public class ExtractedClassFieldAttributeInfo
	{
		public string Name { get; set; }

		public IEnumerable<Parameter> Parameters { get; set; }

		public class Parameter
		{
			public string Name { get; set; }

			public string Value { get; set; }
		}
	}
}
