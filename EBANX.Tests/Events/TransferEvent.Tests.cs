using EBANX.Application.Contracts;
using EBANX.Application.Enpoints;
using EBANX.Application.Validation;
using EBANX.Data;
using EBANX.Domain;
using EBANX.Domain.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;

namespace EBANX.Tests;
public class TransferEventsTests
{

	[Fact]
	public async Task TransferToNonExistingAccount_ReturnsNotFound()
	{

		var dbContext = new AppDBContext();
		var originDto = new DepositDto { Type = EBANXEventNames.Deposit, Amount = 400, Destination = "12345" };
		var eventHandlers = new List<IEventHandler> { new TransferEventHandler(dbContext), new DepositEventHandler(dbContext) };
		var transferDto = new TransferDto { Type = EBANXEventNames.Transfer, Amount = 200, Origin = originDto.Destination, Destination = "54321" };
		var inputValidatorMock = new Mock<IInputValidator>();
		inputValidatorMock.Setup(x => x.Validate(new() { })).Returns(new Dictionary<string, string[]>());
		await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, originDto);
		var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, transferDto);

		Assert.NotNull(result);
		Assert.IsType<Created<TransferEventResult>>(result);
		var dto = (Created<TransferEventResult>)result;
		Assert.Equal(originDto.Amount - transferDto.Amount, dto.Value?.Origin.Balance);
		Assert.Equal(transferDto.Amount, dto.Value?.Destination.Balance);
		Assert.Equal(originDto.Destination, dto.Value!.Origin.Id);
		Assert.Equal(transferDto.Destination, dto.Value!.Destination.Id);
	}

	[Fact]
	public async Task TransferFromNonExistingAccount_ReturnsNotFound()
	{

		var dbContext = new AppDBContext();
		var destinationDto = new DepositDto { Type = EBANXEventNames.Deposit, Amount = 400, Destination = "54321" };
		var eventHandlers = new List<IEventHandler> { new TransferEventHandler(dbContext), new DepositEventHandler(dbContext) };
		var transferDto = new TransferDto { Type = EBANXEventNames.Transfer, Amount = 200, Origin = "12345", Destination = destinationDto.Destination };
		var inputValidatorMock = new Mock<IInputValidator>();
		inputValidatorMock.Setup(x => x.Validate(new() { })).Returns(new Dictionary<string, string[]>());
		await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, destinationDto);
		var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, transferDto);

		Assert.NotNull(result);
		Assert.IsType<NotFound<decimal>>(result);
		var notFound = (NotFound<decimal>)result;
		Assert.Equal(0, notFound.Value);
	}


	[Fact]
	public async Task TransferFromExistingAccount_ReturnsOk()
	{
		var originDto = new DepositDto { Type = EBANXEventNames.Deposit, Amount = 400, Destination = "12345" };
		var destinationDto = new DepositDto { Type = EBANXEventNames.Deposit, Amount = 400, Destination = "54321" };
		var dbContext = new AppDBContext();
		var eventHandlers = new List<IEventHandler> { new TransferEventHandler(dbContext), new DepositEventHandler(dbContext) };
		var transferDto = new TransferDto { Type = EBANXEventNames.Transfer, Amount = 200, Origin = originDto.Destination, Destination = destinationDto.Destination };
		var inputValidatorMock = new Mock<IInputValidator>();
		inputValidatorMock.Setup(x => x.Validate(new() { })).Returns(new Dictionary<string, string[]>());

		await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, originDto);
		await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, destinationDto);

		var result = await AppEndPoints.PostEvent(inputValidatorMock.Object, eventHandlers, transferDto);

		Assert.NotNull(result);
		Assert.IsType<Created<TransferEventResult>>(result);
		var dto = (Created<TransferEventResult>)result;
		Assert.Equal(originDto.Amount - transferDto.Amount, dto.Value?.Origin.Balance);
		Assert.Equal(destinationDto.Amount + transferDto.Amount, dto.Value?.Destination.Balance);
		Assert.Equal(originDto.Destination, dto.Value!.Origin.Id);
		Assert.Equal(destinationDto.Destination, dto.Value!.Destination.Id);
	}
}