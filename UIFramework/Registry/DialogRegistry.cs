using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UIFramework.Interfaces;

namespace UIFramework.Registry;

public class DialogRegistry
{
    private readonly Dictionary<string, IDialog> _prototypes = new();

    public void Register(string key, IDialog prototype) =>
        _prototypes[key] = prototype ?? throw new ArgumentNullException(nameof(prototype));

    public IDialog Create(string key)
    {
        if (!_prototypes.TryGetValue(key, out var prototype))
            throw new KeyNotFoundException($"Prototype '{key}' not found.");
        return prototype.Clone();
    }
}
