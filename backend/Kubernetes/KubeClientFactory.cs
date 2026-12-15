using k8s;

namespace KubeVisualizer.Api.Kubernetes;

/// <summary>
/// Auto-detects whether we're running inside a cluster (ServiceAccount) or on a
/// developer machine (kubeconfig), mirroring what `kubectl` itself would use.
/// </summary>
public static class KubeClientFactory
{
    public static IKubernetes Create(ILogger logger)
    {
        KubernetesClientConfiguration config;
        if (KubernetesClientConfiguration.IsInCluster())
        {
            config = KubernetesClientConfiguration.InClusterConfig();
            logger.LogInformation("Using in-cluster ServiceAccount configuration");
        }
        else
        {
            // Set by start.ps1 --admin <file> [--remote <host>]; otherwise default kubeconfig.
            var configPath = Environment.GetEnvironmentVariable("KUBEVIS_KUBECONFIG");
            config = string.IsNullOrWhiteSpace(configPath)
                ? KubernetesClientConfiguration.BuildConfigFromConfigFile()
                : KubernetesClientConfiguration.BuildConfigFromConfigFile(configPath);

            var remote = Environment.GetEnvironmentVariable("KUBEVIS_REMOTE");
            if (!string.IsNullOrWhiteSpace(remote))
            {
                // admin.conf usually points at 127.0.0.1 / a private IP; swap in the
                // reachable host but keep the original scheme and port.
                var original = new Uri(config.Host);
                config.Host = new UriBuilder(original) { Host = remote.Trim() }.Uri.ToString().TrimEnd('/');
                // The cluster cert rarely lists the remote name/IP in its SANs.
                config.SkipTlsVerify = true;
                logger.LogWarning(
                    "Remote override: {Original} -> {Host} (TLS verification disabled)",
                    original, config.Host);
            }

            logger.LogInformation(
                "Using kubeconfig configuration (context: {Context}, server: {Server})",
                config.CurrentContext, config.Host);
        }

        return new k8s.Kubernetes(config);
    }
}
