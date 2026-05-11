using PersonalFinanceCli.Application.Repositories;

namespace PersonalFinanceCli.Infrastructure.Persistence;

public sealed class JsonOnboardingStateRepository : IOnboardingStateRepository
{
    private readonly JsonDataStore _store;

    public JsonOnboardingStateRepository(JsonDataStore store)
    {
        _store = store;
    }

    public DateOnly? GetLastCushionDeclinedDate()
    {
        return _store.Load().LastCushionDeclinedDate;
    }

    public void SetLastCushionDeclinedDate(DateOnly? date)
    {
        _store.Update(data => data.LastCushionDeclinedDate = date);
    }

    public bool GetHasSeenOnboarding()
    {
        return _store.Load().HasSeenOnboarding;
    }

    public void SetHasSeenOnboarding(bool value)
    {
        _store.Update(data => data.HasSeenOnboarding = value);
    }
}
