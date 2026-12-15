using KubeVisualizer.Api.Models;

namespace KubeVisualizer.Api.Graph;

/// <summary>Holds the latest built KubeGraph so REST reads never have to rebuild or touch the k8s API.</summary>
public class GraphCache
{
    private KubeGraph _current = new([], []);

    public KubeGraph Current => _current;

    public void Set(KubeGraph graph) => _current = graph;
}
