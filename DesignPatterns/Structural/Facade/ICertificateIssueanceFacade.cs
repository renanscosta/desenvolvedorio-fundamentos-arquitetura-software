using System;

namespace DesignPatterns.Structural.Facade;

public interface ICertificateIssueanceFacade
{
    Task<string> IssueCertificateAsync(
            StudentEnrollment enrollment,
            CertificateData data);
}
