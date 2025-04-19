using EBANX.Application.Contracts;
using EBANX.Application.Enpoints;
using EBANX.Application.Validation;
using EBANX.Data;
using EBANX.Domain;
using EBANX.Domain.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;

namespace EBANX.Tests;
public class DepositEventsTests
{
	[Fact]
	public async Task CreateAccountWithInitialBalance_ReturnsOK()
	{
		var dbContext = new AppDBContext();
		var eventHandlers = new List<IEventHandler> { new DepositEventHandler(dbContext) };
		var dto = new DepositDto { Type = EBANXEventNames.Deposit, Amount = 100, Destination = "12345" };
		var inputValidatorMock = new Mock<IInputValidator>();
		inputValidatorMock.Setup(x => x.Validate(new() { })).Returns(new Dictionary<string, string[]>());
		var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, dto);

		Assert.NotNull(result);
		Assert.IsType<Created<DepositEventResult>>(result);
		var created = (Created<DepositEventResult>)result;
		Assert.Equal(dto.Amount, created.Value?.Destination.Balance);
		Assert.Equal(dto.Destination, created.Value!.Destination.Id);
	}

	[Fact]
	public async Task DepositIntoExistingAccount_ReturnsOK()
	{
		var destination = "12345";
		var dbContext = new AppDBContext();
		var eventHandlers = new List<IEventHandler> { new DepositEventHandler(dbContext) };
		var depositDto1 = new DepositDto { Type = EBANXEventNames.Deposit, Amount = 100, Destination = destination };
		var depositDto2 = new DepositDto { Type = EBANXEventNames.Deposit, Amount = 200, Destination = destination };
		var inputValidatorMock = new Mock<IInputValidator>();
		inputValidatorMock.Setup(x => x.Validate(new() { })).Returns(new Dictionary<string, string[]>());
		await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, depositDto1);
		var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, depositDto2);

		Assert.NotNull(result);
		Assert.IsType<Created<DepositEventResult>>(result);
		var dto = (Created<DepositEventResult>)result;
		Assert.Equal(depositDto1.Amount + depositDto2.Amount, dto.Value?.Destination.Balance);
		Assert.Equal(destination, dto.Value!.Destination.Id);
	}
}