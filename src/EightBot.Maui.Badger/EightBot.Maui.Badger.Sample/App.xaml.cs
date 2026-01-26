﻿﻿using EightBot.Maui.Badger.Sample.Pages;

namespace EightBot.Maui.Badger.Sample;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new BadgeDemoTabbedPage());
	}
}
