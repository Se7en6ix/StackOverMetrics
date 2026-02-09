using MediatR;
using StackOverMetrics.Shared;

namespace StackOverMetrics.Application.Abstractions.Messaging;

public interface ICommand : IRequest<Result>;
public interface ICommand<TResponse> : IRequest<Result<TResponse>>;

