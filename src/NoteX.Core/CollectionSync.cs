using System.Collections.ObjectModel;

namespace NoteX.Core;

public static class CollectionSync
{
    /// <summary>
    /// Deja <paramref name="target"/> igual que <paramref name="source"/> con el mínimo de cambios
    /// (quitar, mover, insertar). Así las tarjetas que siguen visibles no se vuelven a crear
    /// ni repiten la animación de entrada al escribir en el buscador.
    /// </summary>
    public static void SyncTo<T>(this ObservableCollection<T> target, IReadOnlyList<T> source) where T : class
    {
        var keep = new HashSet<T>(source, ReferenceEqualityComparer.Instance);
        for (var i = target.Count - 1; i >= 0; i--)
            if (!keep.Contains(target[i])) target.RemoveAt(i);

        for (var i = 0; i < source.Count; i++)
        {
            var item = source[i];
            var current = target.IndexOf(item);
            if (current < 0) target.Insert(i, item);
            else if (current != i) target.Move(current, i);
        }
    }
}
