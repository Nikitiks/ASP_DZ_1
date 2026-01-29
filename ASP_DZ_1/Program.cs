namespace ASP_DZ_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            // Задание 1

            //app.Run(async context =>
            //{
            //    const int secretNumber = 7;
            //    var request = context.Request;
            //    var response = context.Response;

            //    const string secretKey = "letmein";

            //    if(request.Path != "/guess")
            //    {
            //        response.StatusCode = 404;
            //        Console.WriteLine("Не коректный путь");
            //        return;
            //    }

            //    if (!request.Headers.TryGetValue("X-Secret-Key",out var key) || key.ToString() != secretKey)
            //    {
            //        response.StatusCode = 401;
            //        Console.WriteLine("Не коректный заголовок");
            //        return;
            //    }

            //    if(!request.Query.TryGetValue("guess", out var guessValue))
            //    {
            //        response.StatusCode = 400;
            //        Console.WriteLine("Нет параметра");
            //        return;
            //    }

            //    if(!int.TryParse(guessValue, out var guessedNumber))
            //    {
            //        response.StatusCode = 400;
            //        Console.WriteLine("Введено не число");
            //        return;
            //    }

            //    if (guessedNumber == secretNumber)
            //    {
            //        response.StatusCode = 200;
            //        Console.WriteLine("Число угадоно");
            //    }
            //    else
            //    {
            //        response.StatusCode = 400;
            //        Console.WriteLine("Число не угадоно");
            //    }
            //    return;
            //});

            // Задание 2

            //app.Run(async context =>
            //{
            //    var response = context.Response;
            //    var request = context.Request;
            //    var path = request.Path;

            //    if (path == "/error")
            //    {
            //        response.StatusCode = 500;
            //        return;
            //    }
            //    else
            //    {
            //        response.StatusCode = 200;
            //        response.WriteAsJsonAsync(new { path = path, query = request.Query, request.Headers });
            //        return;
            //    }

            //});

            // Задание 3

            User userInput = null;

            app.Run(async context =>
            {
                var response = context.Response;
                var request = context.Request;
                var path = request.Path;

                if(path == "/")
                {
                    response.ContentType = "text/html; charset=utf-8";
                    await response.SendFileAsync("html/wellcomePage.html");

                }
                else if (path == "/html/formPage.html")
                {
                    response.ContentType = "text/html; charset=utf-8";
                    await response.SendFileAsync("html/formPage.html");

                }
                else if(path == "/api/user" && request.Method == "POST")
                {
                    await CreateUser(response,request);

                }else if(path == "/html/tanksPage.html")
                {
                    response.ContentType = "text/html; charset=utf-8";
                    await response.SendFileAsync("html/tanksPage.html");
                }
            });

            app.Run();

            async Task CreateUser(HttpResponse response, HttpRequest request)
            {
                try
                {
                    var user = await request.ReadFromJsonAsync<User>();
                    if(user != null)
                    {
                        userInput = user;
                        await response.WriteAsJsonAsync(user);
                    }
                    else
                    {
                        throw new Exception("Invalid data");
                    }
                }
                catch (Exception)
                {
                    response.StatusCode = 400;
                    await response.WriteAsJsonAsync(new { message = "Invalid data" });
                }
            }
        }
        
    }
    class User
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public int Phone { get; set; }
    }
}
