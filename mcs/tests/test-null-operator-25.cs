using System;

class X
{
	public event EventHandler TestEvent;

	public static EventHandler GetEvent (X x)
	{
		return x?.TestEvent;
	}
}

class App
{
	static bool HandlerCalled = false;

	static void Handler (object sender, EventArgs e)
	{
		HandlerCalled = true;
	}

	static int Main()
	{
		X x = null;

		if (X.GetEvent (x) != null)
			return 1;

		x = new X();

		if (X.GetEvent (x) != null)
			return 2;

		x.TestEvent += Handler;

		X.GetEvent (x) (x, new EventArgs());

		if (!HandlerCalled)
			return 2;

		return 0;
	}
}
