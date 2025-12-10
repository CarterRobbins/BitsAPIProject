using System.Linq;
using Microsoft.EntityFrameworkCore;
using BitsEFClasses.Models;

namespace BitsTests.Tests
{
    public class SupplierTests
    {
        private BitsContext _db = null!;

        [SetUp]
        public void Setup()
        {
            _db = new BitsContext();
        }

        [TearDown]
        public void TearDown()
        {
            _db.Dispose();
        }

        [Test]
        public void GetAllSuppliers_ReturnsExpectedCount()
        {
            var suppliers = _db.Suppliers
                               .OrderBy(s => s.Name)
                               .ToList();

            Assert.IsNotNull(suppliers);
            Assert.AreEqual(6, suppliers.Count);
        }

        [Test]
        public void GetSupplierDetails_IncludesAddresses()
        {
            int supplierId = 3;

            var supplier = _db.Suppliers
                .Include(s => s.SupplierAddresses)
                    .ThenInclude(sa => sa.Address)
                .Include(s => s.SupplierAddresses)
                    .ThenInclude(sa => sa.AddressType)
                .SingleOrDefault(s => s.SupplierId == supplierId);

            Assert.IsNotNull(supplier);
            Assert.AreEqual("Country Malt Group", supplier!.Name);
            Assert.Greater(supplier.SupplierAddresses.Count, 0);

            var mailing = supplier.SupplierAddresses
                .FirstOrDefault(sa => sa.AddressType.Name == "mailing");

            Assert.IsNotNull(mailing);
            Assert.AreEqual("Vancouver", mailing!.Address.City);
        }
    }
}

