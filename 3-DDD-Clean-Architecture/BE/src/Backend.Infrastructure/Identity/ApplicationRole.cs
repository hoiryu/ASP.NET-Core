using Microsoft.AspNetCore.Identity;

namespace Backend.Infrastructure.Identity;

/// <summary>
/// 계정(ApplicationUser)의 역할 (ASP.NET Core Identity). asp_net_roles 테이블에 저장된다
/// 추가 속성이 필요할 때를 위해 IdentityRole 을 직접 쓰지 않고 이 타입으로 둔다
/// </summary>
public class ApplicationRole : IdentityRole<Guid> { }
