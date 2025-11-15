using AutoMapper;
using MediatR;
using Portal.Application.Commands.Content;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.Content
{
    //public class CreateContentCommandHandler : IRequestHandler<CreateContentCommand, Guid>
    //{

    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly IMapper _mapper;

    //    public CreateContentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _mapper = mapper;
    //    }

    //    public async Task<Guid> Handle(CreateContentCommand request, CancellationToken cancellationToken)
    //    {
    //        // 1️⃣ Validate ContentType
    //        var contentType = await _unitOfWork.ContentTypeRepository.GetByIdAsync(request.ContentTypeId, cancellationToken);
    //        if (contentType == null)
    //            throw new Exception("Invalid ContentTypeId.");

    //        // 2️⃣ Validate Categories
    //        var categories = await _unitOfWork.CategoryRepository.FindAsync(
    //            c => request.CategoryIds.Contains(c.Id),
    //            cancellationToken);

    //        if (categories.Count() != request.CategoryIds.Count)
    //            throw new Exception("One or more categories are invalid.");

    //        // 3️⃣ Map DTO → Domain entity
    //        var content = _mapper.Map<Domain.Entities.Content>(request);

    //        // 4️⃣ Add M:N ContentCategory links
    //        foreach (var categoryId in request.CategoryIds)
    //        {
    //            content.ContentCategories.Add(new ContentCategory(content.Id, categoryId));
    //        }

    //        // 5️⃣ Add content to repository
    //        await _unitOfWork.ContentRepository.AddAsync(content, cancellationToken);

    //        // 6️⃣ Commit
    //        await _unitOfWork.SaveChangesAsync(cancellationToken);

    //        return content.Id;
    //    }
    //}
}
