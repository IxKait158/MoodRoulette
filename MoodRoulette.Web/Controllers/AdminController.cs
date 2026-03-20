using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoodRoulette.Application.Commands.Activities.CreateActivity;
using MoodRoulette.Application.Commands.Activities.DeleteActivity;
using MoodRoulette.Application.Commands.Activities.EditActivity;
using MoodRoulette.Application.Queries.Activities.GetActivityById;
using MoodRoulette.Application.Queries.Activities.GetAllActivities;
using MoodRoulette.Application.Queries.Moods.GetAllMoods;
using MoodRoulette.Domain.Enums;
using MoodRoulette.Models.Admin;

namespace MoodRoulette.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(IMediator mediator) : Controller
{
    public async Task<IActionResult> ManageActivities(string? search, string? category, Guid? moodId)
    {
        var activities = await mediator.Send(new GetAllActivitiesQuery());
        var moods = await mediator.Send(new GetAllMoodsQuery());

        var filtered = activities.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            filtered = filtered.Where(a =>
                a.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                a.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            filtered = filtered.Where(a => a.Category.ToString() == category);
        }

        if (moodId.HasValue)
        {
            filtered = filtered.Where(a => a.MoodIds.Contains(moodId.Value));
        }

        var filteredList = filtered.ToList();

        var stats = new
        {
            Total = activities.Count(),
            Physical = activities.Count(a => a.Category == ActivityCategory.Physical),
            Creative = activities.Count(a => a.Category == ActivityCategory.Creative),
            Mindful = activities.Count(a => a.Category == ActivityCategory.Mindful),
            Social = activities.Count(a => a.Category == ActivityCategory.Social)
        };

        var viewModel = new ManageActivitiesViewModel
        {
            Activities = filteredList.Select(a => new ActivityListItemViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                Category = a.Category.ToString(),
                DurationMinutes = a.DurationMinutes,
                MoodNames = a.MoodNames,
                LikesCount = a.LikesCount,
                DislikesCount = a.DislikesCount
            }).ToList(),

            AvailableMoods = moods,
            SearchQuery = search,
            SelectedCategory = category,
            SelectedMoodId = moodId,
            TotalActivities = stats.Total,
            PhysicalActivities = stats.Physical,
            CreativeActivities = stats.Creative,
            MindfulActivities = stats.Mindful,
            SocialActivities = stats.Social
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var moods = await mediator.Send(new GetAllMoodsQuery());

        var viewModel = new CreateActivityViewModel
        {
            AvailableMoods = moods
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateActivityViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableMoods = await mediator.Send(new GetAllMoodsQuery());
            return View(model);
        }

        try
        {
            if (!Enum.TryParse<ActivityCategory>(model.Category, out var category))
            {
                ModelState.AddModelError("Category", "Invalid category");
                model.AvailableMoods = await mediator.Send(new GetAllMoodsQuery());
                return View(model);
            }

            var command = new CreateActivityCommand(
                model.Title,
                model.Description,
                category,
                model.DurationMinutes,
                model.SelectedMoodIds);

            var activityId = await mediator.Send(command);

            TempData["SuccessMessage"] = $"Activity {activityId} created successfully!";
            return RedirectToAction(nameof(ManageActivities));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            model.AvailableMoods = await mediator.Send(new GetAllMoodsQuery());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var activity = await mediator.Send(new GetActivityByIdQuery(id));
            var moods = await mediator.Send(new GetAllMoodsQuery());

            var viewModel = new EditActivityViewModel
            {
                Id = activity.Id,
                Title = activity.Title,
                Description = activity.Description,
                Category = activity.Category.ToString(),
                DurationMinutes = activity.DurationMinutes,
                SelectedMoodIds = activity.MoodIds,
                AvailableMoods = moods,
                LikesCount = activity.LikesCount,
                DislikesCount = activity.DislikesCount
            };

            return View(viewModel);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(ManageActivities));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditActivityViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableMoods = await mediator.Send(new GetAllMoodsQuery());
            return View(model);
        }

        try
        {
            if (!Enum.TryParse<ActivityCategory>(model.Category, out var category))
            {
                ModelState.AddModelError("Category", "Invalid category");
                model.AvailableMoods = await mediator.Send(new GetAllMoodsQuery());
                return View(model);
            }

            var command = new EditActivityCommand(
                model.Id,
                model.Title,
                model.Description,
                category,
                model.DurationMinutes,
                model.SelectedMoodIds);

            await mediator.Send(command);

            TempData["SuccessMessage"] = "Activity edited successfully!";
            return RedirectToAction(nameof(ManageActivities));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            model.AvailableMoods = await mediator.Send(new GetAllMoodsQuery());
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await mediator.Send(new DeleteActivityCommand(id));

            TempData["SuccessMessage"] = "Activity deleted successfully!";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(ManageActivities));
    }
}