using System.Reflection;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using UniversityManagement.Api.Authorization;

namespace UniversityManagement.Api.Tests.Access;

public class ResourcePermissionsConventionTests
{
    [Fact]
    public void An_action_that_does_not_say_who_may_call_it_stops_the_start()
    {
        var controller = new ControllerModel(typeof(Forgotten).GetTypeInfo(), []);
        controller.Actions.Add(new ActionModel(typeof(Forgotten).GetMethod(nameof(Forgotten.Get))!, []));
        var application = new ApplicationModel();
        application.Controllers.Add(controller);

        var error = Assert.Throws<InvalidOperationException>(
            () => new ResourcePermissionsConvention().Apply(application));

        Assert.Contains("Forgotten.Get", error.Message);
    }

    private class Forgotten
    {
        public int Get() => 0;
    }
}
