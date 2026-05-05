using APBD_TEST.DTOs;
using APBD_TEST.Exceptions;
using Microsoft.Data.SqlClient;
namespace APBD_TEST.Repositories;

public class VendorRepository : IVendorRepository
{
    private readonly string _connectionString;

    public VendorRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing 'Default' connection string");
    }

    public async Task<VendorResponse?> GetVendorAsync(string code)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        string vendorName;

        await using (var vendorCommand = new SqlCommand(
            "SELECT Name FROM Vendors WHERE Code = @code;",
            connection))
        {
            vendorCommand.Parameters.AddWithValue("@code", code);

            await using var vendorReader = await vendorCommand.ExecuteReaderAsync();
            if (!await vendorReader.ReadAsync())
            {
                return null;
            }

            vendorName = vendorReader.GetString(0);
        }

        var products = new List<VendorProductResponse>();

        await using (var productsCommand = new SqlCommand(@"
            SELECT  p.Id,
                    p.Name,
                    p.Description,
                    p.StickerPrice,
                    pt.Id       AS ProductTypeId,
                    pt.Name     AS ProductTypeName,
                    m.Id        AS MakerId,
                    m.Name      AS MakerName,
                    vp.Amount,
                    vp.PricePerUnit
            FROM    VendorProducts  vp
            JOIN    Products        p   ON p.Id          = vp.ProductId
            JOIN    ProductTypes    pt  ON pt.Id         = p.ProductTypeId
            JOIN    Makers          m   ON m.Id          = p.MakerId
            WHERE   vp.VendorCode = @code;", connection))
        {
            productsCommand.Parameters.AddWithValue("@code", code);

            await using var reader = await productsCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                products.Add(new VendorProductResponse
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                    StickerPrice = reader.GetDecimal(3),
                    ProductType = new VendorProductTypeResponse
                    {
                        Id = reader.GetInt32(4),
                        Name = reader.GetString(5)
                    },
                    Maker = new VendorMakerResponse
                    {
                        Id = reader.GetInt32(6),
                        Name = reader.GetString(7)
                    },
                    VendorOffer = new VendorOfferResponse
                    {
                        Amount = reader.GetInt32(8),
                        PricePerUnit = reader.GetDecimal(9)
                    }
                });
            }
        }
        return new VendorResponse
        {
            Code = code,
            Name = vendorName,
            Products = products
        };
    }
    public async Task CreateVendorAsync(CreateVendorRequest request)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        try
        {
            await using (var vendorExistsCommand = new SqlCommand(
                "SELECT 1 FROM Vendors WHERE Code = @code;",
                connection, transaction))
            {
                vendorExistsCommand.Parameters.AddWithValue("@code", request.Code);
                var exists = await vendorExistsCommand.ExecuteScalarAsync();
                if (exists is not null)
                {
                    throw new NotFoundException($"Vendor with code '{request.Code}' already exists.");
                }
            }
            await using (var insertVendorCommand = new SqlCommand(
                "INSERT INTO Vendors (Code, Name) VALUES (@code, @name);",
                connection, transaction))
            {
                insertVendorCommand.Parameters.AddWithValue("@code", request.Code);
                insertVendorCommand.Parameters.AddWithValue("@name", request.Name);
                await insertVendorCommand.ExecuteNonQueryAsync();
            }

            foreach (var product in request.Products)
            {
                await using var productCheckCommand = new SqlCommand(
                    "SELECT 1 FROM Products WHERE Id = @id;",
                    connection, transaction);
                productCheckCommand.Parameters.AddWithValue("@id", product.Id);
                var productExists = await productCheckCommand.ExecuteScalarAsync();
                if (productExists is null)
                {
                    throw new NotFoundException($"Product with id {product.Id} was not found,");
                }
                await using var insertProductCommand = new SqlCommand(
                    @"INSERT INTO VendorProducts (ProductId, VendorCode, Amount, PricePerUnit)
                    VALUES (@productId, @vendorCode, @amount, @pricePerUnit);",
                    connection, transaction);
                insertProductCommand.Parameters.AddWithValue("@productId", product.Id);
                insertProductCommand.Parameters.AddWithValue("@vendorCode", request.Code);
                insertProductCommand.Parameters.AddWithValue("@amount", product.Amount);
                insertProductCommand.Parameters.AddWithValue("@pricePerUnit", product.PricePerUnit);
                await insertProductCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}