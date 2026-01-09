using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttributesController(IAttributeService attributeService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Attribute>> GetAsync()
    {
        return await attributeService.GetAttributesAsync();
    }

    [HttpGet("{attributeId}")]
    public async Task<Response<Attribute>> GetByIdAsync(int attributeId)
    {
        return await attributeService.GetAttributeByIdAsync(attributeId);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(Attribute attribute)
    {
        return await attributeService.AddAttributeAsync(attribute);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(Attribute attribute)
    {
        return await attributeService.UpdateAsync(attribute);
    }

    [HttpDelete("{attributeId}")]
    public async Task<Response<string>> DeleteAsync(int attributeId)
    {
        return await attributeService.DeleteAsync(attributeId);
    }
}
