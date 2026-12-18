using System.Data;
using System.Linq.Expressions;
using Backend.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;

namespace Backend.Infrastructure.Persistence;

/// <summary>
/// LINQ 에서 Email 컬럼을 문자열로 다루는 함수 (부분 일치·크기 비교용). SQL 로만 변환되고 직접 호출할 수 없다
/// converter 로 저장하는 속성은 EF Core 가 email.Value 를 SQL 로 바꾸지 못해 필요하다
/// </summary>
internal static class EmailDbFunctions
{
	public static string AsText(Email email) => throw new InvalidOperationException("Only for use in EF Core queries.");

	extension(ModelBuilder modelBuilder)
	{
		public void AddEmailDbFunctions()
		{
			string storeType = $"nvarchar({Email.MaxLength})";
			StringTypeMapping typeMapping = new(storeType, DbType.String, unicode: true, size: Email.MaxLength);

			// 컬럼과 같은 타입으로 CAST
			modelBuilder
				.HasDbFunction(() => AsText(default!))
				.HasTranslation(args => new SqlUnaryExpression(
					ExpressionType.Convert,
					args[0],
					typeof(string),
					typeMapping
				))
				.HasParameter("email")
				.HasStoreType(storeType);
		}
	}
}
