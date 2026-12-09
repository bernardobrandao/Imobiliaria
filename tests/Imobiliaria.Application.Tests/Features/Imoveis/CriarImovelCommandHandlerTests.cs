using FluentAssertions;
using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Imoveis.Commands.CriarImovel;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using Moq;
using Xunit;

namespace Imobiliaria.Application.Tests.Features.Imoveis;

public class CriarImovelCommandHandlerTests
{
    private readonly Mock<IImovelRepository> _imovelRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly CriarImovelCommandHandler _handler;

    public CriarImovelCommandHandlerTests()
    {
        _handler = new CriarImovelCommandHandler(_imovelRepositoryMock.Object, _unitOfWorkMock.Object);
    }

    private static CriarImovelCommand ComandoValido() => new()
    {
        Tipo = "Apartamento",
        Finalidade = "Aluguel",
        Metragem = 75,
        Logradouro = "Rua das Flores",
        Numero = "123",
        Bairro = "Centro",
        Cidade = "Rio de Janeiro",
        Uf = "RJ",
        Cep = "20000-000",
        ValorAluguel = 2500
    };

    [Fact]
    public async Task Handle_ComDadosValidos_DeveCriarImovelEPersistir()
    {
        var command = ComandoValido();

        var resultado = await _handler.Handle(command, CancellationToken.None);

        resultado.Should().NotBeNull();
        resultado.Tipo.Should().Be("Apartamento");
        resultado.Status.Should().Be("Disponivel");
        resultado.ValorAluguel.Should().Be(2500);

        _imovelRepositoryMock.Verify(r => r.AdicionarAsync(It.IsAny<Imovel>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SalvarAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveVincularProprietariosInformados()
    {
        var proprietarioId = Guid.NewGuid();
        var command = ComandoValido();
        command.ProprietarioIds.Add(proprietarioId);

        Imovel? imovelCriado = null;
        _imovelRepositoryMock
            .Setup(r => r.AdicionarAsync(It.IsAny<Imovel>(), It.IsAny<CancellationToken>()))
            .Callback<Imovel, CancellationToken>((imovel, _) => imovelCriado = imovel)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        imovelCriado.Should().NotBeNull();
        imovelCriado!.ProprietarioIds.Should().Contain(proprietarioId);
    }
}
