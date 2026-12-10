using Microsoft.AspNetCore.Identity;
using PersonManager.Application.Common;

namespace PersonManager.Infrastructure.Identity;

public static class IdentityResultExtensions
{
	extension(IdentityResult result)
	{
		public Result ToApplicationResult() =>
			result.Succeeded ? new Succeeded() : new Failed([.. result.Errors.Select(e => e.Description)]);
	}
}
