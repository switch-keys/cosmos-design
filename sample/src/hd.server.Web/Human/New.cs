using FastEndpoints;
using MediatR;
using hd.server.Core.Services.Interfaces;

namespace hd.server.Web.Human;

public class New(IHumanService _humanService)
    : Endpoint<NewHumanRequest,NewHumanResponse>
{
    public override void Configure()
    {
        Post(NewHumanRequest.Route);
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
      NewHumanRequest request,
      CancellationToken cancellationToken)
    {
        await _humanService.New(request.BirthPlace,request.BirthDate, request.CurrentPlace);

        Response = new NewHumanResponse();
        return;
        // TODO: Handle other cases as necessary
    }
}
