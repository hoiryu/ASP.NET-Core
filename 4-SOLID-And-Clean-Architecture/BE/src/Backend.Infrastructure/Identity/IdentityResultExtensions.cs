using Backend.Application.Contracts.Identity;
using Microsoft.AspNetCore.Identity;

namespace Backend.Infrastructure.Identity;

public static class IdentityResultExtensions
{
	extension(IdentityResult result)
	{
		public Result ToApplicationResult() =>
			result.Succeeded ? new Succeeded() : new Failed([.. result.Errors.Select(e => e.Description)]);
	}
}
