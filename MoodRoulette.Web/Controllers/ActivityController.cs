using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoodRoulette.Application.Commands.Feedbacks.ClearAllDislikes;
using MoodRoulette.Application.Commands.Feedbacks.GiveFeedback;
using MoodRoulette.Application.Commands.Feedbacks.RemoveFeedback;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.Queries.Activities.GetActivityHistory;
using MoodRoulette.Application.Queries.Activities.GetRandomActivity;
using MoodRoulette.Application.Queries.Moods.GetAllMoods;
using MoodRoulette.Domain.Enums;
using MoodRoulette.Models.Activity;

namespace MoodRoulette.Controllers;

[Authorize]
public class ActivityController(IMediator mediator) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Random(Guid? moodId)
    {
        var moods = await mediator.Send(new GetAllMoodsQuery());

        if (!moodId.HasValue)
        {
            var viewModel = new RandomActivityViewModel
            {
                AvailableMoods = moods
            };

            return View(viewModel);
        }

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        try
        {
            var activity = await mediator.Send(new GetRandomActivityQuery(userId, moodId.Value));

            var model = new RandomActivityViewModel
            {
                Activity = activity,
                AvailableMoods = moods,
                SelectedMoodId = moodId.Value,
                SelectedMoodName = moods.FirstOrDefault(m => m.Id == moodId.Value)?.Name
            };

            return View(model);
        }
        catch (Exception ex)
        {
            var model = new RandomActivityViewModel
            {
                AvailableMoods = moods,
                SelectedMoodId = moodId.Value,
                SelectedMoodName = moods.FirstOrDefault(m => m.Id == moodId.Value)?.Name,
                NoActivitiesMessage = ex.Message
            };

            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Feedback(Guid activityId, FeedbackReaction reaction, Guid? moodId)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        try
        {
            await mediator.Send(new GiveFeedbackCommand(userId, activityId, reaction));

            TempData["SuccessMessage"] = reaction == FeedbackReaction.Like
                ? "Great choice! Activity saved to your liked list."
                : "Got it! We'll avoid suggesting this activity in the future.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        if (moodId.HasValue)
            return RedirectToAction(nameof(Random), new { moodId = moodId.Value });

        return RedirectToAction(nameof(Random));
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var historyDto = await mediator.Send(new GetActivityHistoryQuery(userId));

        var viewModel = new ActivityHistoryViewModel
        {
            LikedActivities = historyDto.LikedActivities.Select(a => new ActivityFeedbackItemViewModel
            {
                ActivityId = a.ActivityId,
                Title = a.Title,
                Description = a.Description,
                Category = a.Category.ToString(),
                DurationMinutes = a.DurationMinutes,
                Reaction = a.Reaction,
                FeedbackDate = a.FeedbackDate
            }).ToList(),

            DislikedActivities = historyDto.DislikedActivities.Select(a => new ActivityFeedbackItemViewModel
            {
                ActivityId = a.ActivityId,
                Title = a.Title,
                Description = a.Description,
                Category = a.Category.ToString(),
                DurationMinutes = a.DurationMinutes,
                Reaction = a.Reaction,
                FeedbackDate = a.FeedbackDate
            }).ToList(),

            TotalActivitiesTried = historyDto.TotalActivitiesTried,
            FavoriteCategory = historyDto.FavoriteCategory
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFeedback(Guid activityId)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        try
        {
            await mediator.Send(new RemoveFeedbackCommand(userId, activityId));

            TempData["SuccessMessage"] = "Feedback removed successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(History));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearAllDislikes()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        try
        {
            await mediator.Send(new ClearAllDislikesCommand(userId));

            TempData["SuccessMessage"] = "All dislikes cleared successfully. These activities will appear in suggestions again.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(History));
    }
}