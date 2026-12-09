using CampusEvents.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace CampusEvents.Tests;

public class HomeControllerTests
{
	[Fact]
	public void Index_ReturnsView()
	{
		var controller = new HomeController();

		var result = controller.Index();

		Assert.IsType<ViewResult>(result);
	}

	[Fact]
	public void Privacy_ReturnsView()
	{
		var controller = new HomeController();

		var result = controller.Privacy();

		Assert.IsType<ViewResult>(result);
	}
}
