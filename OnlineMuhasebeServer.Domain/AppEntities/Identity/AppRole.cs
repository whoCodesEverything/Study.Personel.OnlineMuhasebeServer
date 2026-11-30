using Microsoft.AspNetCore.Identity;

namespace OnlineMuhasebeServer.Domain.AppEntities.Identity
{
	public sealed class AppRole:IdentityRole<string>
	{

		public AppRole()
		{
			
		}

		public AppRole(string code,string title,string name)
		{
			Id=Guid.NewGuid().ToString();
			Code = Code;
			Title = title;
			Name = name;
		}
		public string Code { get; set; }
		public string Title { get; set; }
	}
}
