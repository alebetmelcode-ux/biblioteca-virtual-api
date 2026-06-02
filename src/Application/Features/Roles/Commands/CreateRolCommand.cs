using Application.Common.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Roles.Commands;

public sealed record CreateRolCommand(string Nombre) : IRequest<int>;