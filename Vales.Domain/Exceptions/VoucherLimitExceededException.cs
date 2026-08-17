namespace Vales.Domain.Exceptions;

public class VoucherLimitExceededException : DomainException
{
    public decimal AttemptedAmount { get; }
    public decimal CurrentBalance { get; }
    public decimal MaxLimit { get; }
    public decimal AvailableBalance => MaxLimit - CurrentBalance;

    public VoucherLimitExceededException(decimal attemptedAmount, decimal currentBalance, decimal maxLimit)
        : base($"Limite do vale insuficiente. Limite: R$ {maxLimit:N2}, Utilizado: R$ {currentBalance:N2}, Disponível: R$ {maxLimit - currentBalance:N2}, Tentativa: R$ {attemptedAmount:N2}.")
    {
        AttemptedAmount = attemptedAmount;
        CurrentBalance = currentBalance;
        MaxLimit = maxLimit;
    }
}
