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

using NUnit.Framework;
using open-source-rts-game-engine.Widgets;

namespace open-source-rts-game-engine.Test
{
	[TestFixture]
	sealed class MediatorTest
	{
		[TestCase(TestName = "Mediator test")]
		public void Test()
		{
			var mediator = new Mediator();
			var testHandler = new TestHandler();
			mediator.Subscribe(testHandler);

			mediator.Send(new TestNotificaton());

			Assert.That(testHandler.WasNotified, Is.True);
		}
	}

	sealed class TestHandler : INotificationHandler<TestNotificaton>
	{
		public bool WasNotified { get; set; }

		public void Handle(TestNotificaton notification)
		{
			WasNotified = true;
		}
	}

	sealed class TestNotificaton { }
}
