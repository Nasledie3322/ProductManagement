using System.Net;
using Dapper;
using WebApi.Data;
using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Services;

public class AttributeService(ApplicationDbContext applicationDbContext) : IAttributeService
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    public async Task<Response<string>> AddAttributeAsync(Attribute attribute)
    {
        using var conn = _dbContext.Connection();
        var query = "insert into attributes(name) values(@name)";
        var res = await conn.ExecuteAsync(query, new { name = attribute.Name });

        return res == 0
            ? new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong!")
            : new Response<string>(HttpStatusCode.OK, "Attribute added successfully!");
    }

    public async Task<List<Attribute>> GetAttributesAsync()
    {
        using var conn = _dbContext.Connection();
        var query = "select * from attributes";
        var res = await conn.QueryAsync<Attribute>(query);
        return res.ToList();
    }

    public async Task<Response<Attribute>> GetAttributeByIdAsync(int attributeId)
    {
        using var conn = _dbContext.Connection();
        var query = "select * from attributes where id=@id";
        var res = await conn.QueryAsync<Attribute>(query, new { id = attributeId });

        return new Response<Attribute>(HttpStatusCode.OK, "The data:", res.ToList());
    }

    public async Task<Response<string>> UpdateAsync(Attribute attribute)
    {
        using var conn = _dbContext.Connection();
        var query = "update attributes set name=@name where id=@id";
        var res = await conn.ExecuteAsync(query, new
        {
            id = attribute.Id,
            name = attribute.Name
        });

        return res == 0
            ? new Response<string>(HttpStatusCode.NotFound, "Attribute not found")
            : new Response<string>(HttpStatusCode.OK, "Attribute updated successfully!");
    }

    public async Task<Response<string>> DeleteAsync(int attributeId)
    {
        using var conn = _dbContext.Connection();
        var query = "delete from attributes where id=@id";
        var res = await conn.ExecuteAsync(query, new { id = attributeId });

        return res == 0
            ? new Response<string>(HttpStatusCode.NotFound, "Attribute not found")
            : new Response<string>(HttpStatusCode.OK, "Attribute deleted successfully!");
    }
}
