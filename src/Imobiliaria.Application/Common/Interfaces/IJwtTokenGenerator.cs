using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    /// <summary>Gera o JWT contendo Id, e-mail e o nome do perfil do usuário como claims.</summary>
    (string Token, DateTime ExpiraEm) Gerar(Usuario usuario, string nomePerfil);
}
