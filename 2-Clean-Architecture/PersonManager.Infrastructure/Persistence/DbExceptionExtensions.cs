using EntityFramework.Exceptions.Common;
using PersonManager.Application.Common.Exceptions;
using ValidationException = PersonManager.Application.Common.Exceptions.ValidationException;

namespace PersonManager.Infrastructure.Persistence;

internal static class DbExceptionExtensions
{
	extension<T>(Task<T> task)
	{
		/// <summary>
		/// DB 쓰기 작업을 실행하고, UseExceptionProcessor 가 던진 제약 위반 예외를 Application 예외로 변환 (원본은 InnerException 으로 보존)
		/// 원본 메시지에 SQL 정보가 있어 메시지는 고정 문구를 쓴다
		/// </summary>
		public async Task<T> TranslateDbExceptions()
		{
			try
			{
				return await task;
			}
			catch (UniqueConstraintException ex)
			{
				throw new ConflictException("The request conflicts with existing data.", ex);
			}
			catch (ReferenceConstraintException ex)
			{
				throw new ConflictException("The request conflicts with related data.", ex);
			}
			catch (CannotInsertNullException ex)
			{
				throw new ValidationException("request", ["A required value is missing."], ex);
			}
			catch (MaxLengthExceededException ex)
			{
				throw new ValidationException("request", ["A value exceeds the maximum length."], ex);
			}
			catch (NumericOverflowException ex)
			{
				throw new ValidationException("request", ["A numeric value is out of range."], ex);
			}
		}
	}
}
