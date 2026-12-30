using System.Data;
using System.Linq.Expressions;
using Backend.Domain.Users.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;

namespace Backend.Infrastructure.Persistence;

/// <summary>
/// LINQ 에서 문자열 Value Object 컬럼을 문자열로 다루는 함수 (부분 일치·크기 비교용). SQL 로만 변환되고 직접 호출할 수 없다
/// converter 로 저장하는 속성은 EF Core 가 .Value 를 SQL 로 바꾸지 못해 필요하다
/// 부분 검색이 필요한 Value Object 가 생기면 AsText 와 AddValueObjectDbFunctions 에 한 줄씩 추가한다
/// </summary>
internal static class ValueObjectDbFunctions
{
	public static string AsText(Email value) => throw SqlOnly();

	extension(ModelBuilder modelBuilder)
	{
		public void AddValueObjectDbFunctions()
		{
			modelBuilder.AddAsText(() => AsText(default(Email)!), Email.MaxLength);
		}

		// 컬럼과 같은 타입(nvarchar(maxLength))으로 CAST 하는 함수로 등록
		private void AddAsText(Expression<Func<string>> function, int maxLength)
		{
			string storeType = $"nvarchar({maxLength})";
			StringTypeMapping typeMapping = new(storeType, DbType.String, unicode: true, size: maxLength);

			modelBuilder
				.HasDbFunction(function)
				.HasTranslation(args => new SqlUnaryExpression(
					ExpressionType.Convert,
					args[0],
					typeof(string),
					typeMapping
				))
				.HasStoreType(storeType)
				.HasParameter("value")
				.HasStoreType(storeType);
		}
	}

	private static InvalidOperationException SqlOnly() => new("Only for use in EF Core queries.");
}
