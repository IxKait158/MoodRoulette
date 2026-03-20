using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using MoodRoulette.Application.Queries.Moods.GetAllMoods;
using MoodRoulette.Application.Queries.UserStats.GetActivitiesLiked;
using MoodRoulette.Application.Queries.UserStats.GetActivitiesTried;
using MoodRoulette.Application.Queries.UserStats.GetLastActivityDate;
using MoodRoulette.Models.Home;

namespace MoodRoulette.Controllers;

public class HomeController(IMediator mediator) : Controller
{
    public async Task<IActionResult> Index()
    {
        var moods = await mediator.Send(new GetAllMoodsQuery());

        var viewModel = new IndexViewModel
        {
            Moods = moods
        };

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var username = User.FindFirstValue(ClaimTypes.Name);

            viewModel.WelcomeMessage = $"Welcome back, {username}! How are you feeling today?";

            viewModel.UserStats = new UserStatsViewModel
            {
                TotalActivitiesTried = await mediator.Send(new GetActivitiesTriedQuery(userId)),
                ActivitiesLiked = await mediator.Send(new GetActivitiesLikedQuery(userId)),
                LastActivityDate = await mediator.Send(new GetLastActivityDateQuery(userId))
            };
        }
        else
        {
            viewModel.WelcomeMessage = "Discover activities that match your mood";
        }

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }
}