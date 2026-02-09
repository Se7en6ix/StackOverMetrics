
using MediatR;
using StackOverMetrics.Shared;

namespace StackOverMetrics.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;