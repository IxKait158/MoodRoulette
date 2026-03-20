using System.Runtime.InteropServices.JavaScript;
using MediatR;
using MoodRoulette.Application.Interfaces;

namespace MoodRoulette.Application.Queries.UserStats.GetLastActivityDate;

public class GetLastActivityDateQueryHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetLastActivityDateQuery, string>
{
    public async Task<string> Handle(GetLastActivityDateQuery request, CancellationToken cancellationToken)
    {
        string outputString = string.Empty;

        var lastTimeTried =
            await unitOfWork.ActivityFeedbackRepository.GetLastTimeTriedAsync(request.UserId, cancellationToken);

        if (lastTimeTried != DateTime.MinValue)
            outputString = lastTimeTried.ToString("dd.MM.yyyy");

        return outputString;
    }
}