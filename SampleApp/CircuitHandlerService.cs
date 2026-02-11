using Microsoft.AspNetCore.Components.Server.Circuits;

namespace SampleApp
{
    public class CircuitHandlerService : CircuitHandler
    {
        private ConcurrentUsersService _concurrentUsersService;

        public CircuitHandlerService(ConcurrentUsersService concurrentUsersService)
        {
            _concurrentUsersService = concurrentUsersService;
        }

        public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            _concurrentUsersService.Users += 1;
            return base.OnCircuitOpenedAsync(circuit, cancellationToken);
        }

        public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            _concurrentUsersService.Users -= 1;
            return base.OnCircuitClosedAsync(circuit, cancellationToken);
        }
    }
}
