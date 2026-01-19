namespace AdoKt05.Api;

public static class ApiMapper
{
	extension(RouteGroupBuilder group)
	{
		public RouteGroupBuilder MapApi()
		{
			// group.MapGroup("/meetings").MapApiMeeting().WithTags("Meetings");
			//
			// var authGroup = group.MapGroup("/auth");
			// authGroup.MapApiAuth().WithTags("Auth");

			return group;
		}
	}
}
