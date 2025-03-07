using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.DAL
{
    internal interface IPackageRepository
    {
        public void CreatePackage(Package package);
        public List<Guid> GetPackage();
        public void DeletePackage(Guid packageId);
    }
}
