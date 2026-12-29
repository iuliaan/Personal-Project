using ProjectLogistiXX.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectLogistiXX.Application.Abstraction.Auth
{
    public static class AuthErrors
    {
        public static readonly Error InvalidCredentials = new(
             "InvalidCredentials",
             "The provided credentials are invalid.",
             ErrorType.Unauthorized);
        public static readonly Error InvalidRefreshToken = new(
             "InvalidRefreshToken",
             "The provided refresh token is invalid.",
             ErrorType.Unauthorized);

        public static readonly Error Unauthorized = new(
            "Unauthorized",
            "You are not authorized to perform this action.",
            ErrorType.Unauthorized);
    }
}
