using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    /// Gera o JWT contendo Id, e-mail e o nome do perfil do usuário como claims.
    (string Token, DateTime ExpiraEm) Gerar(Usuario usuario, string nomePerfil);
}
