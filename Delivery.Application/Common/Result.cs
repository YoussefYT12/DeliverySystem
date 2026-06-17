using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public string Error { get; set; }


        protected Result(bool isSuccess, string error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }


        public static Result Success() => new(true, string.Empty);
        public static Result Failure(string erro) => new(false, erro);
        
    }

    public class Result<T> : Result
    {
        public T Value { get;  }



        private Result(T value) : base(true, string.Empty)
        {
            Value = value;
        }


        private Result(string error) : base(false, error) 
        {

        }


        public static Result<T> Success(T value) => new(value);
        public static Result<T> Failure(string error) => new(error);
    }

    
}
