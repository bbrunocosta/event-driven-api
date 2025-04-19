using EBANX.Application.Contracts;
using EBANX.Application.Enpoints;
using EBANX.Application.Validation;
using EBANX.Data;
using EBANX.Domain;
using EBANX.Domain.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;

namespace EBANX.Tests;
public class WithdrawEventsTests
{
	[Fact]
	public async Task WithdrawFromNonExistingAccount_ReturnsNotFound()
	{
		var origin = "12345";
		var dbContext = new AppDBContext();
		var eventHandlers = new List<IEventHandler> { new WithdrawEventHandler(dbContext) };
		var withdrawDto = new WithdrawDto { Type = EBANXEventNames.Withdraw, Amount = 200, Origin = origin };
		var inputValidatorMock = new Mock<IInputValidator>();
		inputValidatorMock.Setup(x => x.Validate(new() { })).Returns(new Dictionary<string, string[]>());
		var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, withdrawDto);

		Assert.NotNull(result);
		Assert.IsType<NotFound<decimal>>(result);
		var notFound = (NotFound<decimal>)result;
		Assert.Equal(0, notFound.Value);
	}


	[Fact]
	public async Task WithdrawFromExistingAccount_ReturnsOk()
	{
		var origin = "12345";
		var dbContext = new AppDBContext();
		var eventHandlers = new List<IEventHandler> { new WithdrawEventHandler(dbContext), new DepositEventHandler(dbContext) };
		var depositDto = new DepositDto { Type = EBANXEventNames.Deposit, Amount = 400, Destination = origin };
		var withdrawDto = new WithdrawDto { Type = EBANXEventNames.Withdraw, Amount = 200, Origin = origin };
		var inputValidatorMock = new Mock<IInputValidator>();
		inputValidatorMock.Setup(x => x.Validate(new() { })).Returns(new Dictionary<string, string[]>());
		await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, depositDto);
		var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, withdrawDto);

		Assert.NotNull(result);
		Assert.IsType<Created<WithdrawEventResult>>(result);
		var dto = (Created<WithdrawEventResult>)result;
		Assert.Equal(depositDto.Amount - withdrawDto.Amount, dto.Value?.Origin.Balance);
		Assert.Equal(origin, dto.Value!.Origin.Id);
	}
}