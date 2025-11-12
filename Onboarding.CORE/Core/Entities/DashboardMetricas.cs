using System;
using System.Collections.Generic;

namespace Onboarding.CORE.Infrastructure.Data;

public partial class DashboardMetricas
{
    public int IdDashboardMetrica { get; set; }

    public DateTime? Fecha { get; set; }

    public int? TotalEmpleados { get; set; }

    public int? OnboardingCompletado { get; set; }

    public int? InteraccionesDia { get; set; }

    public int? TiempoPromedioRespuesta { get; set; }

    public string? TemasMasConsultados { get; set; }

    public string? EmpleadosDetalle { get; set; }
}
