using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece.Shared.CommonResult
{
	public class Result
	{
		private readonly List<Error> _errors = [];
		public bool IsSuccess => _errors.Count == 0;
		public bool IsFailure => !IsSuccess;
		public IReadOnlyList<Error> Errors => _errors;

		protected Result()
		{
			
		}
		protected Result(Error error)
		{
			_errors.Add(error);
		}
		protected Result(List<Error> errors)
		{
			_errors.AddRange(errors);
		}
		public static Result ok() => new Result();
		public static Result Fail(Error error) => new Result(error);
		public static Result Fail(List<Error> errors) => new Result(errors);
	}

	public class Result<Tvalue> : Result
	{
		private readonly Tvalue _value;
		public Tvalue Value => IsSuccess ? _value : throw new InvalidOperationException("Cannot access the value of a failed result.");

		private Result(Tvalue value) : base()
		{
			_value = value;
		}

		private Result(Error error) : base(error)
		{
			_value = default!;
		}
		private Result(List<Error> errors) : base(errors)
		{
			_value = default!;
		}
		public static Result<Tvalue> ok(Tvalue value) => new(value);
		public static new Result<Tvalue> Fail(Error error) => new(error);
		public static new Result<Tvalue> Fail(List<Error> errors) => new(errors);
		public static implicit operator Result<Tvalue>(Tvalue value) => ok(value);
		public static implicit operator Result<Tvalue>(Error error) => Fail(error);
		public static implicit operator Result<Tvalue>(List<Error> errors) => Fail(errors);
	}

	}
