using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Common;

public record Error(string Code, string Description, ErrorType ErrorType)
{
    public static Error Failure(string code = "Failure", string description = "An error occurred.") => new(code, description, ErrorType.Failure);
    public static Error Validation(string code = "Validation", string description = "Validation failed.") => new(code, description, ErrorType.Validation);
    public static Error NotFound(string code = "NotFound", string description = "Resource not found.") => new(code, description, ErrorType.NotFound);
    public static Error Conflict(string code = "Conflict", string description = "A conflict occurred.") => new(code, description, ErrorType.Conflict);
    public static Error Unauthorized(string code = "Unauthorized", string description = "Unauthorized access.") => new(code, description, ErrorType.Unauthorized);
    public static Error Forbidden(string code = "Forbidden", string description = "Access forbidden.") => new(code, description, ErrorType.Forbidden);
    public static Error InvalidCredentials(string code = "InvalidCredentials", string description = "Invalid credentials provided.") => new(code, description, ErrorType.InvalidCredentials);
}
   
public enum ErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Forbidden = 5 ,
    InvalidCredentials = 6,

}
    

    

