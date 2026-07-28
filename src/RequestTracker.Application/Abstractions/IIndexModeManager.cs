namespace RequestTracker.Application.Abstractions;

public enum IndexMode { None, Basic, Covering }

public interface IIndexModeManager
{
    Task ApplyAsync(IndexMode mode, CancellationToken ct = default);
}