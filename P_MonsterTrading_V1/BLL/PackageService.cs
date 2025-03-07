using Server.DAL;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal class PackageService : IPackageService
    {
        private readonly IPackageRepository _packageRepository;
        private readonly IUserService _userService;
        private readonly IUserCardsService _ucardService;
        private readonly ICardService _cardService;
        public PackageService()
        {
            _userService = new UserService();
            _ucardService = new UserCardsService();
            _cardService = new CardService();   
            _packageRepository = new PackageRepository(Config.ConnectionString);
        }
        public PackageService(IPackageRepository packageRepository,IUserService userService,IUserCardsService userCardsService,ICardService cardService)
        {
            _packageRepository = packageRepository;
            _userService = userService;
            _ucardService = userCardsService;
            _cardService = cardService;
        }

        public void CreatePackage(string token, List<Card> cards)
        {
            if(token == null) 
                throw new ArgumentNullException("token null createpackage");
            var user = _userService.Authenticate(token);
            if (user == null || user.Username != "admin")
                throw new ArgumentException("No User or Admin");
            if (cards.Count != 5)
                throw new ArgumentException("A package must contain exactly 5 cards.");


            foreach (var card in cards)
            {
                _cardService.AddCard(card);  // Speichert die Karte in cards
            }

            Package package = new Package(null, cards);
            _packageRepository.CreatePackage(package);

        }
        public void BuyPackage(string token)
        {
            var user = _userService.Authenticate(token);
            if (user == null)
                throw new ArgumentException("Authentication failed");
         
            if (user.Coins < 5)
            {
                throw new Exception("Not enough coins to buy a package.");
            }
            List<Guid> ids = _packageRepository.GetPackage();
            if(ids == null)
                throw new InvalidOperationException("No package left!");

            try
            {
                _userService.UpdateUserCoins(user.UserID, user.Coins - 5);

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler hier 2");
            }

            try
            {
                Guid packageid = ids[0];
                List<Guid> cards = ids.Skip(1).ToList();
                // Speichere die Karten in usercards
                _ucardService.AddCardsToUser(user.UserID, cards);
                _packageRepository.DeletePackage(packageid);

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler hier 3");
            }
           
        }
    }
}
