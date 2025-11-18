using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace dms.Application.UseCases.Documents.Commands.CreateDocument
{
    public class CreateDocumentValidator : AbstractValidator<CreateDocumentCommand>
    {
        public CreateDocumentValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                    .WithMessage("Title is required")
                .MaximumLength(70)
                    .WithMessage("Title cannot exceed 70 characters");

            RuleFor(x => x.FileName)
                .NotEmpty()
                    .WithMessage("File name is required")
                .MaximumLength(255)
                    .WithMessage("File name cannot exceed 255 characters");

            RuleFor(x => x.FileSizeBytes)
                .GreaterThan(0)
                    .WithMessage("File size must be greater than 0");

            RuleFor(x => x.ContentType)
                .NotEmpty()
                    .WithMessage("Content type is required");

            RuleFor(x => x.DocumentAccessType)
                .IsInEnum()
                    .WithMessage("Invalid document access type");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                    .WithMessage("Description cannot exceed 500 characters")
                .When(x => !string.IsNullOrEmpty(x.Description));
        }
    }
}
