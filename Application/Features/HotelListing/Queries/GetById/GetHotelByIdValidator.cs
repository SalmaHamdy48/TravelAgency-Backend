// using FluentValidation;
//
// namespace Application.Features.HotelListing.Queries.GetById;
//
// public class GetHotelByIdValidator : AbstractValidator<GetHotelByIdQuery>
// {
//     public GetHotelByIdValidator()
//     {
//         RuleFor(x => x.Id)
//             .GreaterThan(0)
//             .WithMessage("Hotel ID must be greater than 0.");
//     }
// }