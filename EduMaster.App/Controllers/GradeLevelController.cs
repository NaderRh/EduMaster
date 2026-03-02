using AutoMapper;
using Core.Enteties;
using Core.Repository;
using Core.Specefications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/grade-levels")]
[ApiController]
//[Authorize(Roles = "Teacher")]
public class GradeLevelsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GradeLevelsController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // POST: api/grade-levels
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrUpdateGradeLevelDto dto)
    {
        
        var gradeLevel = new GradeLevel { Name = dto.Name };
        await _unitOfWork.Repository<GradeLevel>().AddAsync(gradeLevel);
        await _unitOfWork.Complete();

        var responseDto = _mapper.Map<GradeLevelDto>(gradeLevel);
        return CreatedAtAction(nameof(GetById), new { id = responseDto.Id }, responseDto);
    }

     
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var spec = new  AllGradeLevelsSpecification();
        var gradeLevels = await _unitOfWork.Repository<GradeLevel>().GetAllWithSpecAsync(spec);
        var responseDto = _mapper.Map<IEnumerable<GradeLevelDto>>(gradeLevels);
        return Ok(responseDto);
    }

     
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var spec = new  AllGradeLevelsSpecification(id);
        var gradeLevel = await _unitOfWork.Repository<GradeLevel>().FristOrDefaultAsync(spec);

        if (gradeLevel == null) return NotFound();

        var responseDto = _mapper.Map<GradeLevelDto>(gradeLevel);
        return Ok(responseDto);
    }

    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateOrUpdateGradeLevelDto dto)
    {
       
        var spec = new  AllGradeLevelsSpecification(id);
        var gradeLevel = await _unitOfWork.Repository<GradeLevel>().GetByIdWithSpecAsync(spec);

        if (gradeLevel == null) return NotFound();

        gradeLevel.Name = dto.Name;
        _unitOfWork.Repository<GradeLevel>().Update(gradeLevel);
        await _unitOfWork.Complete();

        return NoContent();  
    }

 
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
       
        var spec = new AllGradeLevelsSpecification(id);
        var gradeLevel = await _unitOfWork.Repository<GradeLevel>().GetByIdWithSpecAsync(spec);

        if (gradeLevel == null) return NotFound();

        _unitOfWork.Repository<GradeLevel>().Delete(gradeLevel);
        await _unitOfWork.Complete();

        return NoContent();
    }
}