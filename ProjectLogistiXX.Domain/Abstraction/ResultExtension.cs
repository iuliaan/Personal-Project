using ProjectLogistiXX.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectLogistiXX.Domain.Abstraction
{
    public static class ResultExtension
    {

        public static Result<T> ToProblem<T>(this T value, Func<T, bool> predicate, Error error)
        {
           return predicate(value) ? error : value;
        }
        public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> mapFunc)
        {
            if (result.IsSuccess)
            {
                return mapFunc(result.Value);
            }

            return Result<TOut>.Failure(result.Errors);
        }

        public static Result<TOut> Bind<TIn, TOut>(this Result<TIn> result, Func<TIn, Result<TOut>> bindFunc)
        {
            if (result.IsSuccess)
            {
                return bindFunc(result.Value);
            }

            return Result<TOut>.Failure(result.Errors);
        }

        public static Result Bind<TIn>(this Result<TIn> result, Func<TIn, Result> bindFunc)
        {
            if (result.IsSuccess)
            {
                return bindFunc(result.Value);
            }

            return Result.Failure(result.Errors);
        }

        public static Result<TIn> Ensure<TIn>(this Result<TIn> result, Func<TIn, Result> validate)
        {
            if (result.IsFailure)
            {
                return Result<TIn>.Failure(result.Errors);
            }

            var validationResult = validate(result.Value);

            return validationResult.IsSuccess
                ? result
                : Result<TIn>.Failure(validationResult.Errors);
        }

        public static async Task<Result<TOut>> MapAsync<TIn, TOut>(this Result<TIn> result, Func<TIn, Task<TOut>> mapFunc)
        {
  
            if (result.IsFailure)
            {
                return Result<TOut>.Failure(result.Errors);
            }

            return await mapFunc(result.Value);
        }

        public static async Task<Result<TOut>> BindAsync<TIn, TOut>(this Result<TIn> result, Func<TIn, Task<Result<TOut>>> bindFunc)
        {
            if (result.IsFailure)
            {
                return Result<TOut>.Failure(result.Errors);
            }

            return await bindFunc(result.Value);
        }

        public static async Task<Result> BindAsync<TIn>(this Result<TIn> result, Func<TIn, Task<Result>> bindFunc)
        {
            if (result.IsFailure)
            {
                return Result.Failure(result.Errors);
            }

            return await bindFunc(result.Value);
        }

        public static async Task<Result> BindAsync<TIn>(this Task<Result<TIn>> resultTask, Func<TIn, Task<Result>> bindFunc)
        {
            var result = await resultTask;

            if (result.IsFailure)
            {
                return Result.Failure(result.Errors);
            }

            return await bindFunc(result.Value);
        }

        public static async Task<Result<TOut>> Bind<TIn, TOut>(
            this Task<Result<TIn>> resultTask,
            Func<TIn, Result<TOut>> bindFunc)
        {
            var result = await resultTask;

            if (result.IsFailure)
            {
                return Result<TOut>.Failure(result.Errors);
            }
            
            return bindFunc(result.Value);
        }

        public static async Task<Result<TOut>> BindAsync<TIn, TOut>(
            this Task<Result<TIn>> resultTask,
            Func<TIn, Task<Result<TOut>>> bindFunc)
        {
            var result = await resultTask;

            if (result.IsFailure)
            {
                return Result<TOut>.Failure(result.Errors);
            }

            return await bindFunc(result.Value);
        }


    }
}
