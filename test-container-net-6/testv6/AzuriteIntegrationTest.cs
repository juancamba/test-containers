using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using DotNet.Testcontainers.Builders;
using Testcontainers.Azurite;
using Xunit;

namespace testv6
{
    public class AzuriteIntegrationTest : IAsyncLifetime
    {
        private readonly AzuriteContainer _azurite;
        public AzuriteIntegrationTest()
        {
            _azurite = new AzuriteBuilder()
                //.WithImage("mcr.microsoft.com/azure-storage/azurite:3.23.0")
                .Build();
        }
        public async Task InitializeAsync() => await _azurite.StartAsync();
        public async Task DisposeAsync() => await _azurite.DisposeAsync();

        [Fact]
        public void ShouldCreateAndCheckBlobContainer()
        {
            var blobEndpoint = _azurite.GetBlobEndpoint();

            var connectionString = $"DefaultEndpointsProtocol=http;AccountName=devstoreaccount1;AccountKey=Eby8vdM02xNOcqFlqUwJPLlmEtlCDXJ1OUzFT50uSRZ6IFsuFq2UVErCz4I6tq/K1SZFPTOtr/KBHBeksoGMGw==;BlobEndpoint={blobEndpoint};";

             var options = new BlobClientOptions(BlobClientOptions.ServiceVersion.V2022_11_02);



        var blobServiceClient = new BlobServiceClient(connectionString, options);

            // Crear y verificar contenedor
            var containerName = "test-container";
            blobServiceClient.CreateBlobContainer(containerName);
            Assert.True(blobServiceClient.GetBlobContainerClient(containerName).Exists());
        }
    }


}