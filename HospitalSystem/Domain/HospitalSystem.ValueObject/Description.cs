// Description.cs — валидатор вынесен
using Hospital.Domain.ValueObjects.Base;
using Hospital.Domain.ValueObjects.Validators;

namespace Hospital.Domain.ValueObjects;

public class Description(string? value) : ValueObject<string?>(new DescriptionValidator(), value);