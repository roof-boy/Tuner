using System;
using System.Collections.Generic;
using System.Text;

namespace Tuner.SharedKernel
{
    public class FieldError
    {
        public string Path { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }

        public FieldError(string path, string code, string message)
        {
            Path = path;
            Code = code;
            Message = message;
        }
    }
}
