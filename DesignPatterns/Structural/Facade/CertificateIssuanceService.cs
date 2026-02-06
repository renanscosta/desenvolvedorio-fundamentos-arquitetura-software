using System;

namespace DesignPatterns.Structural.Facade;

public class CertificateIssuanceService // Cliente atual
{
    private readonly ICertificateIssueanceFacade _facade;

    public CertificateIssuanceService(ICertificateIssueanceFacade facade)
    {
        _facade = facade;
    }

    public async Task<string> IssueCertificateAsync(
        StudentEnrollment enrollment,
        CertificateData data)
    {
        return await _facade.IssueCertificateAsync(enrollment, data);
    }

}

