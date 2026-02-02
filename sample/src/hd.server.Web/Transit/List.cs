using FastEndpoints;
using MediatR;
using hd.server.Core.Services.Interfaces;

namespace hd.server.Web.Transit;

public class New(IHumanService _humanService)
    : Endpoint<ListTransitRequest, ListTransitResponse>
{
    public override void Configure()
    {
        Get(ListTransitRequest.Route);
        AllowAnonymous();
        Summary(s =>
        {
            // XML Docs are used by default but are overridden by these properties:
            //s.Summary = "Create a new Contributor.";
            //s.Description = "Create a new Contributor. A valid name is required.";
            //s.ExampleRequest = new CreateContributorRequest { Name = "Contributor Name" };
        });
    }

    public override async Task HandleAsync(
      ListTransitRequest request,
      CancellationToken cancellationToken)
    {
        await _humanService.ListEnergyTransits(request.BirthPlace, request.BirthDate, request.CurrentPlace,200);

        Response = new ListTransitResponse();
        return;
        // TODO: Handle other cases as necessary
    }
}
