using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Server.BLL;
using Server.DAL;
using Server.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;

namespace Server
{
    internal class HttpServer
    {
        private readonly IRouter router;
        private readonly UserService _userService = new UserService();
        private readonly CardService _cardService = new CardService();
        private readonly DeckService _deckService = new DeckService();
        private readonly TradeService _tradeService = new TradeService();
        private readonly PackageService _packageService = new PackageService();
        private readonly UserCardsService _ucardService = new UserCardsService();
        private readonly BattleService _battleService = new BattleService();
        private static Queue<User> _battleQueue = new Queue<User>();
        public HttpServer(IRouter router)
        {
            this.router = router;
            ConfigureRoutes();
        }
        //Configure Router
        /*  
        POST http://localhost:10001/users
        POST http://localhost:10001/sessions
        POST http://localhost:10001/packages
        POST http://localhost:10001/transactions/packages
        GET http://localhost:10001/cards 
        GET http://localhost:10001/deck
        PUT http://localhost:10001/deck
        GET "http://localhost:10001/deck?format=plain" 
        GET http://localhost:10001/users/kienboec 
        PUT http://localhost:10001/users/kienboec 
        GET http://localhost:10001/stats 
        GET http://localhost:10001/scoreboard
        POST http://localhost:10001/battles
        GET http://localhost:10001/tradings
        POST http://localhost:10001/tradings
        DELETE http://localhost:10001/tradings/6cd85277-4590-49d4-b0cf-ba0a921faad0
        POST http://localhost:10001/tradings/6cd85277-4590-49d4-b0cf-ba0a921faad0
        */
        private void ConfigureRoutes()
        {
            router.RegisterRoute("/users", HttpMethodCode.POST, (request) =>
            {
                var userData = JsonConvert.DeserializeObject<User>(request.Body.ToString());

                var token = _userService.Register(userData.Username, userData.Password);

                if (token != null)
                {
                    HttpResponse response = new HttpResponse(HttpStatusCode.Created);
                    response.SetBody("");
                    return Task.FromResult(response);
                }

                return Task.FromResult(new HttpResponse(HttpStatusCode.BadRequest)); 
            });
            router.RegisterRoute("/sessions", HttpMethodCode.POST, (request) =>
            {
                try
                {                
                    var userData = JsonConvert.DeserializeObject<User>(request.Body.ToString());

                    var token = _userService.Login(userData.Username, userData.Password);

                    if (token != null)
                    {
                        HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                        response.SetBody(token);
                        return Task.FromResult(response);
                    }
                    else
                    {
                        throw new Exception("Token is null!");
                    }
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/packages", HttpMethodCode.POST, (request) =>
            {
                try
                {
                    if (request.GetToken() == null)
                        throw new Exception("TOken null HttpServer");
                    var cards = JsonConvert.DeserializeObject<List<Card>>(request.Body.ToString());
                    _packageService.CreatePackage(request.GetToken(),cards);
                    HttpResponse response = new HttpResponse(HttpStatusCode.Created);
                    //response.SetBody(JsonConvert.SerializeObject(cards));
                    return Task.FromResult(response);
                }
                catch (UnauthorizedAccessException ex)
                {
                    return Task.FromResult(new HttpResponse(HttpStatusCode.Unauthorized));
                }
            });
            router.RegisterRoute("/transactions/packages", HttpMethodCode.POST, (request) =>
            {
                try
                {
                    _packageService.BuyPackage(request.GetToken());
                    HttpResponse response = new HttpResponse(HttpStatusCode.Created);
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.BadRequest);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/cards", HttpMethodCode.GET, (request) =>
            {
                try
                {
                    if (request.GetToken() == null)
                        throw new Exception("No Token");
                    var cards = _ucardService.GetUserCards(request.GetToken());
                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    response.SetBody(JsonConvert.SerializeObject(cards));
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/deck", HttpMethodCode.GET, (request) =>
            {
                try
                {
                    var deck = _deckService.GetUserDeck(request.GetToken());

                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    response.SetBody(JsonConvert.SerializeObject(deck));
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/deck", HttpMethodCode.PUT, (request) =>
            {
                try
                {
                    var userData = JsonConvert.DeserializeObject<List<Guid>>(request.Body.ToString());
                    _deckService.SetUserDeck(request.GetToken(), userData);

                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.BadRequest);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/deck?format=plain", HttpMethodCode.GET, (request) =>
            {
                try
                {
                    var deck = _deckService.GetUserDeck(request.GetToken());
                    string plainText = string.Join("\n", deck.Select(c => $"Id:{c.Id} | Name: {c.Name} | Damage: {c.Damage} | ElementType: {c.ElementType} | CardType: {c.CardType} | Rarity: {c.Rarity} | CreatedAt: {c.CreatedAT}"));
                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    response.SetBody(plainText);
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/users/{username}", HttpMethodCode.GET, (request) =>
            {
                
                try
                {
                    string username = request.GetRouteParameter("username");
                    if (username == null)
                        throw new Exception("No Username!");
                    var userdata = _userService.GetUser(username, request.GetToken());

                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    response.SetBody(JsonConvert.SerializeObject(userdata));
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/users/{username}", HttpMethodCode.PUT, (request) =>
            {
                try
                {
                    string username = request.GetRouteParameter("username");
                    if (username == null)
                        throw new Exception("No Username!");
                    var userdata = JsonConvert.DeserializeObject<User>(request.Body.ToString());                    
                    _userService.UpdateUser(userdata, username, request.GetToken());
                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    response.SetBody("");
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/stats", HttpMethodCode.GET, (request) =>
            {
                try
                {
                    var userdata = _userService.GetUserStats(request.GetToken());

                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    response.SetBody(JsonConvert.SerializeObject(userdata));
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/scoreboard", HttpMethodCode.GET, (request) =>
            {
                try
                {

                    var userdata = _userService.GetScoreboard(request.GetToken());
                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    response.SetBody(JsonConvert.SerializeObject(userdata));
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/tradings", HttpMethodCode.GET, (request) =>
            {
                try
                {
                    var tradedata = _tradeService.GetAllTrades(request.GetToken());
                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    response.SetBody(JsonConvert.SerializeObject(tradedata));
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/tradings", HttpMethodCode.POST, (request) =>
            {
                try
                {
                    var trade = JsonConvert.DeserializeObject<TradeRequestToObjekt>(request.Body.ToString());
                    _tradeService.CreateTrade(request.GetToken(), trade);
                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/tradings/{id}", HttpMethodCode.DELETE, (request) =>
            {
                try
                {
                    var id = Guid.Parse(request.GetRouteParameter("id"));
                    _tradeService.DeleteTrade(request.GetToken(), id);
                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/tradings/{id}", HttpMethodCode.POST, (request) =>
            {
                try
                {
                    var id = Guid.Parse(request.GetRouteParameter("id"));
                    var tradecardid = JsonConvert.DeserializeObject<Guid>(request.Body.ToString());
                    _tradeService.AcceptTrade(request.GetToken(), id, tradecardid);
                    HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                    return Task.FromResult(response);
                }
                catch (Exception ex)
                {
                    var response = new HttpResponse(HttpStatusCode.Unauthorized);
                    response.SetBody($"Error: {ex.Message}");
                    return Task.FromResult(response);
                }
            });
            router.RegisterRoute("/battles", HttpMethodCode.POST, async (request) =>
            {
                try
                {
                    var user = _userService.Authenticate(request.GetToken());
                    var result = await RequestBattle(user);
                    if (result != null)
                    {
                        HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                        response.SetBody(JsonConvert.SerializeObject(result));
                        return response;
                    }
                    else
                    {
                        HttpResponse response = new HttpResponse(HttpStatusCode.OK);
                        response.SetBody("Waiting for oponnent...");
                        return response;
                    }
                }
                catch (UnauthorizedAccessException ex)
                {
                    return new HttpResponse(HttpStatusCode.Unauthorized);
                }

            });

        }
        public async Task CreateHttpServerAsync()
        {
            //Router deklarieren + Router configure aufrufen
            IPAddress localIpAddress = IPAddress.Loopback;
            var ipEndPoint = new IPEndPoint(localIpAddress, 10001);
            TcpListener httpServer = new TcpListener(ipEndPoint);

            try
            {
                httpServer.Start();
                Console.WriteLine($"Server listens on: {ipEndPoint.ToString()}");

                while (true)
                {
                    // ----- 0. Accept the TCP-Client and create the reader and writer -----
                    var clientSocket = await httpServer.AcceptTcpClientAsync();
                    //_ = Task.Run ignoriert den Rückgabewert von Task.Run, trashvariable
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            
                            using var writer = new StreamWriter(clientSocket.GetStream()) { AutoFlush = true };
                            StreamTracer twriter = new StreamTracer(writer);
                            using var reader = new StreamReader(clientSocket.GetStream());
                            HttpRequest re = await ReadHttpRequestAsync(reader);
                            var response = await router.RouteRequest(re);
                            await response.SendHttpResponse(twriter);
                        }catch (Exception ex)
                        {
                            Console.WriteLine($"Error processing client: {ex.Message}");
                        }
                        finally
                        {
                            clientSocket.Close();
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        private static async Task<HttpRequest> ReadHttpRequestAsync(StreamReader reader)
        {
            // ----- 1. Read the HTTP-Request -----
            string? line;
            HttpRequest re = new HttpRequest();

            // 1.1 First line in HTTP contains the method, path, and HTTP version
            line = await reader.ReadLineAsync();
            if (line != null)
            {
                Console.WriteLine(line);
                var parts = line.Split(' ');
                if (parts.Length >= 3)
                {
                    re.HttpMethod = HttpMethod.Parse(parts[0].Trim()); // Methode
                    re.Path = parts[1].Trim();  // Pfad
                }
            }
            // 1.2 Read the HTTP-headers (in HTTP, after the first line, until the empty line)
            int content_length = 0; // We need the content_length later to be able to read the HTTP-content
            while ((line = await reader.ReadLineAsync()) != null)
            {
                Console.WriteLine(line);
                if (line == "")
                {
                    break;  // Empty line indicates the end of the HTTP-headers
                }

                // Parse the header
                var parts = line.Split(':');
                if (parts.Length == 2 && parts[0] == "Content-Length")
                {
                    content_length = int.Parse(parts[1].Trim());
                }
                re.Headers.Add(parts[0], parts[1]);
            }

            // 1.3 Read the body if existing
            if (content_length > 0)
            {
                var data = new StringBuilder(200);
                char[] chars = new char[1024];
                int bytesReadTotal = 0;
                while (bytesReadTotal < content_length)
                {
                    var bytesRead = await reader.ReadAsync(chars, 0, chars.Length);
                    bytesReadTotal += bytesRead;
                    if (bytesRead == 0)
                        break;
                    data.Append(chars, 0, bytesRead);
                }
                Console.WriteLine(data.ToString());
                re.Body = data;
            }

            Console.WriteLine("----------------------------------------");
            return re;
        }
        public async Task<BattleResult> RequestBattle(User player)
        {
            lock (_battleQueue) // Verhindert gleichzeitigen Zugriff
            {
                if (_battleQueue.Count > 0) // gibt einen wartenden Gegner
                {
                    var opponent = _battleQueue.Dequeue(); // Ersten wartenden Gegner nehmen
                    BattleResult result = _battleService.StartBattle(player, opponent);
                    return result;
                }
                else
                {
                    _battleQueue.Enqueue(player); // Spieler in die Warteschlange setzen
                    return null;
                }
            }
        }
    }
}
