using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace inovasyapitest.Dtos.Identity
{
    public class UserLoginDto
	{
		[Required]
		public string Username { get; set; } = string.Empty;

		[Required]
		public string Password { get; set; } = string.Empty;
	}

	public class UserLoginValidator : AbstractValidator<UserLoginDto>
	{
		public UserLoginValidator()
		{
			RuleFor(x => x.Username).NotEmpty().WithMessage("Username Tidak Boleh Kosong");
			RuleFor(x => x.Password).NotEmpty().WithMessage("Password Tidak Boleh Kosong");
		}
	}
}