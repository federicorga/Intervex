namespace InterLogis.Domain.Exceptions
{
    public class ExceptionInterLogis : Exception
    {
        private readonly long _Code;

        public long Code { get {  return _Code; } }

        public ExceptionInterLogis(string msg, Exception e, long code = 500) : base(msg, e)
        {
            this._Code = code;
        }
        public ExceptionInterLogis(string msg, long code = 500) : base(msg)
        {
            this._Code = code;
        }
    }

    public class ExceptionAutoComplete : Exception
    {
        private readonly long _Code;

        public long Code { get { return _Code; } }

        public ExceptionAutoComplete(string msg, Exception e, long code = 500) : base(msg, e)
        {
            this._Code = code;
        }
        public ExceptionAutoComplete(string msg, long code = 500) : base(msg)
        {
            this._Code = code;
        }
    }
}
