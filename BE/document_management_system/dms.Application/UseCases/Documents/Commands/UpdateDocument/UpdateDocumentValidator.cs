using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace dms.Application.UseCases.Documents.Commands.UpdateDocument
{
    public class UpdateDocumentValidator : AbstractValidator<UpdateDocumentCommand>
    {
        public UpdateDocumentValidator()
        {
            RuleFor(x => x.DocumentId)
                .NotEmpty()
                .WithMessage("Document ID is required");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required")
                .MaximumLength(70)
                .WithMessage("Title cannot exceed 70 characters");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Description cannot exceed 500 characters")
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.DocumentAccessType)
                .IsInEnum()
                .WithMessage("Invalid document access type");
        }
    }
}
