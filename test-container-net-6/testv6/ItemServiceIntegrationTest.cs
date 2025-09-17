using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using testapi.Data;
using testapi.Repositories;
using testapi.Services;
using Testcontainers.PostgreSql;
using Xunit;

namespace testv6
{
    public class ItemServiceIntegrationTest : IAsyncLifetime
    {
        private readonly PostgreSqlContainer _postgres;
        private AppDbContext _context = null!;
        private IItemRepository _repository = null!;
        private IItemService _service = null!;


        public ItemServiceIntegrationTest()
        {
            _postgres = new PostgreSqlBuilder()
                .WithDatabase("testdb")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .Build();
        }

        public async Task DisposeAsync() => await _postgres.DisposeAsync();
        public async Task InitializeAsync()
        {
            await _postgres.StartAsync();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(_postgres.GetConnectionString())
                .Options;

            _context = new AppDbContext(options);

            // Aseguramos que la DB existe y aplicamos schema
            await _context.Database.EnsureCreatedAsync();

            // Insertamos algunos datos de prueba
            _context.Items.AddRange(
                new Item { Name = "Item 1" },
                new Item { Name = "Item 2" }
            );
            await _context.SaveChangesAsync();

            _repository = new ItemRepository(_context);
            _service = new ItemService(_repository);
        }
        [Fact]
        public async Task GetItemsAsync_ReturnsItemsFromDatabase()
        {
            // Act
            var items = await _service.GetItemsAsync();

            // Assert
            Assert.Equal(2, items.Count);
            Assert.Contains(items, i => i.Name == "Item 1");
            Assert.Contains(items, i => i.Name == "Item 2");
        }
        [Fact]
        public async Task GetItemByIdAsync_ReturnsCorrectItem()
        {
            // Arrange
            var existingItem = await _context.Items.FindAsync(1);


            // Act
            var item = await _service.GetItemByIdAsync(existingItem!.Id);

            // Assert
            Assert.NotNull(item);
            Assert.Equal(existingItem.Name, item!.Name);
        }
        [Fact]
        public async Task GetItemByIdAsync_ReturnsNullForNonExistentItem()
        {
            // Act
            var item = await _service.GetItemByIdAsync(999); 

            // Assert
            Assert.Null(item);
        }
    }
}