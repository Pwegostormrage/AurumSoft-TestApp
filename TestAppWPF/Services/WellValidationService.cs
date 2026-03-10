using WellImport.Domain.Models;

namespace WellImport.Application.Services;

public sealed class WellValidationService
{
    public IReadOnlyList<ValidationError> Validate(IReadOnlyList<RawIntervalRow> rows)
    {
        var errors = new List<ValidationError>();

        foreach (var row in rows)
        {
            if (string.IsNullOrWhiteSpace(row.WellId))
            {
                errors.Add(new ValidationError
                {
                    LineNumber = row.LineNumber,
                    WellId = row.WellId,
                    Message = "WellId must not be empty."
                });
            }

            if (row.DepthFrom < 0)
            {
                errors.Add(new ValidationError
                {
                    LineNumber = row.LineNumber,
                    WellId = row.WellId,
                    Message = "DepthFrom must be greater than or equal to 0."
                });
            }

            if (row.DepthFrom >= row.DepthTo)
            {
                errors.Add(new ValidationError
                {
                    LineNumber = row.LineNumber,
                    WellId = row.WellId,
                    Message = "DepthFrom must be less than DepthTo."
                });
            }

            if (row.Porosity < 0 || row.Porosity > 1)
            {
                errors.Add(new ValidationError
                {
                    LineNumber = row.LineNumber,
                    WellId = row.WellId,
                    Message = "Porosity must be in range [0..1]."
                });
            }

            if (string.IsNullOrWhiteSpace(row.Rock))
            {
                errors.Add(new ValidationError
                {
                    LineNumber = row.LineNumber,
                    WellId = row.WellId,
                    Message = "Rock must not be empty."
                });
            }
        }

        foreach (var group in rows.GroupBy(x => x.WellId))
        {
            var ordered = group.OrderBy(x => x.DepthFrom).ToList();

            if (ordered.Count == 0)
                continue;

            var first = ordered[0];

            if (ordered.Any(x => x.X != first.X || x.Y != first.Y))
            {
                errors.Add(new ValidationError
                {
                    LineNumber = first.LineNumber,
                    WellId = first.WellId,
                    Message = "Coordinates X/Y are inconsistent within the same well."
                });
            }

            for (int i = 1; i < ordered.Count; i++)
            {
                var previous = ordered[i - 1];
                var current = ordered[i];

                if (current.DepthFrom < previous.DepthTo)
                {
                    errors.Add(new ValidationError
                    {
                        LineNumber = current.LineNumber,
                        WellId = current.WellId,
                        Message = $"Interval overlap detected with previous interval [{previous.DepthFrom}; {previous.DepthTo}]."
                    });
                }
            }
        }

        return errors;
    }
}