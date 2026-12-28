using Sinalo.Application.LouvorJa;

namespace Sinalo.Application.Liturgy;

public static class LiturgyFluteOutputGuard
{
    public static string? Check(LouvorJaState? state, Func<bool>? confirmForThisAction = null)
    {
        if (state is not null)
            return state.Type == "idle" ? null : "Encerre a apresentação no Flute antes de usar a saída do Sinalo.";
        return confirmForThisAction?.Invoke() == true
            ? null
            : "Não foi possível verificar a saída do Flute. Confirme que ele não está apresentando antes de continuar.";
    }
}
