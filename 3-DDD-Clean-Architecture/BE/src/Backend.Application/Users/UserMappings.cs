using Backend.Application.Users.Commands.UpdateCurrentUser;
using Backend.Application.Users.Commands.UpdateUsers;
using Backend.Application.Users.Queries.GetUsers.Dtos;
using Backend.Domain.Users;

namespace Backend.Application.Users;

/// <summary>
/// User ↔ DTO·Command 변환
/// </summary>
internal static class UserMappings
{
	extension(User user)
	{
		/// <param name="now">나이 계산 기준 시각</param>
		/// <param name="roles">로그인 계정의 역할</param>
		public UserResponseDto ToDto(DateTime now, IReadOnlyList<string> roles) =>
			new()
			{
				Id = user.Id.Value,
				Name = user.Name,
				Email = user.Email.Value,
				DateOfBirth = user.DateOfBirth,
				Gender = user.Gender,
				Address = user.Address,
				ReceiveNewsLetters = user.ReceiveNewsLetters,
				Age = user.GetAge(now),
				Roles = roles,
			};
	}

	extension(UpdateUsersCommand command)
	{
		/// <summary>
		/// 요청의 null 이 아닌 값만 Entity 메서드로 변경 (null 은 "변경하지 않음")
		/// </summary>
		public void ApplyTo(User user)
		{
			if (command.Name is not null)
				user.Rename(command.Name);
			if (command.Email is not null)
				user.ChangeEmail(Email.Create(command.Email));
			if (command.DateOfBirth is not null)
				user.ChangeDateOfBirth(command.DateOfBirth);
			if (command.Gender is not null)
				user.ChangeGender(command.Gender);
			if (command.Address is not null)
				user.ChangeAddress(command.Address);
			if (command.ReceiveNewsLetters is bool receiveNewsLetters)
				user.ChangeNewsLetterSubscription(receiveNewsLetters);
		}
	}

	extension(UpdateCurrentUserCommand command)
	{
		/// <summary>
		/// 요청의 null 이 아닌 값만 Entity 메서드로 변경
		/// </summary>
		public void ApplyTo(User user)
		{
			if (command.Name is not null)
				user.Rename(command.Name);
			if (command.DateOfBirth is not null)
				user.ChangeDateOfBirth(command.DateOfBirth);
			if (command.Gender is not null)
				user.ChangeGender(command.Gender);
			if (command.Address is not null)
				user.ChangeAddress(command.Address);
			if (command.ReceiveNewsLetters is bool receiveNewsLetters)
				user.ChangeNewsLetterSubscription(receiveNewsLetters);
		}
	}

	extension(TimeProvider timeProvider)
	{
		// 나이 계산 기준 시각 (로컬 시각)
		public DateTime LocalNow() => timeProvider.GetLocalNow().DateTime;
	}
}
