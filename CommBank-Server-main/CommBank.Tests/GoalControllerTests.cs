using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;

namespace CommBank.Tests;

public class GoalControllerTests
{
    private readonly FakeCollections collections;

    // Constructor to initialize fake collections
    public GoalControllerTests()
    {
        collections = new();
    }

    [Fact]
    public async void GetAll()
    {
        // Arrange: Set up fake data and services
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act: Call the Get method
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get();

        // Assert: Verify that the returned goals match the expected data
        var index = 0;
        foreach (Goal goal in result)
        {
            Assert.IsAssignableFrom<Goal>(goal);
            Assert.Equal(goals[index].Id, goal.Id);
            Assert.Equal(goals[index].Name, goal.Name);
            index++;
        }
    }

    [Fact]
    public async void Get()
    {
        // Arrange: Set up fake data and services
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act: Call the Get method with a specific goal ID
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get(goals[0].Id!);

        // Assert: Verify that the returned goal matches the expected data
        Assert.IsAssignableFrom<Goal>(result.Value);
        Assert.Equal(goals[0], result.Value);
        Assert.NotEqual(goals[1], result.Value);
    }

    [Fact]
    public async void GetForUser()
    {
        // Arrange: Placeholder for setting up fake data and services
        
        // Act: Placeholder for calling the GetForUser method
        
        // Assert: Placeholder for verifying the results
    }

    [Fact]
    public async Task GetGoalsForUser_ReturnsGoalsForSpecificUser()
    {
        // Arrange: Set up fake data and services
        var goals = collections.GetGoals(); // Retrieve fake goal data
        var users = collections.GetUsers(); // Retrieve fake user data
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]); // Use fake GoalsService
        IUsersService usersService = new FakeUsersService(users, users[0]); // Use fake UsersService
        GoalController controller = new(goalsService, usersService); // Initialize the controller

        // Act: Call the GetForUser method
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext; // Set HTTP context
        var result = await controller.GetForUser(goals[0].UserId!); // Call GetForUser with a specific user ID

        // Assert: Verify that the returned goals match the expected data
        Assert.NotNull(result); // Ensure the result is not null

        foreach (var goal in result!)
        {
            Assert.IsType<Goal>(goal); // Ensure each result is of type Goal
            Assert.Equal(goals[0].UserId, goal.UserId); // Ensure the UserId matches
        }
    }
}