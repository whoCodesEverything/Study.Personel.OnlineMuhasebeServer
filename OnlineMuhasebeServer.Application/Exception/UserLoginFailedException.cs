namespace OnlineMuhasebeServer.Application.Exception
{
	public sealed class UserLoginFailedException : IOException
	{
		public UserLoginFailedException(string message = "Login failed: E-posta veya şifre hatalı.") : base(message)
		{
		}
	}
}
