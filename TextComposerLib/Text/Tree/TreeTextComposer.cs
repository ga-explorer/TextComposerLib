using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace TextComposerLib.Text.Tree;

/// <summary>
/// A tree of text composer nodes addressed by dot-separated path keys (for example
/// "childName.grandchildName"). Each node is a name-to-child dictionary: children are
/// created with <see cref="AddChild"/>/<see cref="GetOrAddChild"/> (or the whole path at
/// once with <see cref="GetOrAddPath"/>) and looked up with the indexer,
/// <see cref="ContainsKey"/>, and <see cref="TryGetValue"/> using dotted path keys.
/// </summary>
public class TreeTextComposer :
    IReadOnlyDictionary<string, TreeTextComposer>
{
    private readonly List<TreeTextComposer> _orderedChildNodes
        = new List<TreeTextComposer>();

    private readonly Dictionary<string, TreeTextComposer> _namedChildNodes
        = new Dictionary<string, TreeTextComposer>();


    /// <summary>
    /// The parent node of this node, or null for the root node
    /// </summary>
    public TreeTextComposer? ParentNode { get; }

    /// <summary>
    /// True if this node is the tree root (has no parent)
    /// </summary>
    public bool IsRoot
        => ParentNode is null;

    /// <summary>
    /// True if this node has no named children
    /// </summary>
    public bool IsLeaf
        => _namedChildNodes.Count == 0;


    /// <summary>
    /// The number of named children of this node
    /// </summary>
    public int Count
        => _namedChildNodes.Count;

    /// <summary>
    /// The names of the named (direct) children of this node. The dictionary surface of
    /// this class uses direct child names, not dotted paths; use the indexer,
    /// <see cref="ContainsKey"/>, or <see cref="TryGetValue"/> for path-based lookups
    /// </summary>
    public IEnumerable<string> Keys
        => _namedChildNodes.Keys;

    /// <summary>
    /// The named (direct) children of this node
    /// </summary>
    public IEnumerable<TreeTextComposer> Values
        => _namedChildNodes.Values;

    /// <summary>
    /// Get the child node at the given dot-separated path key (each segment is trimmed
    /// and addressed as a direct child of the previous segment)
    /// </summary>
    /// <param name="key">The dot-separated path of the child node</param>
    /// <exception cref="KeyNotFoundException">When any segment of the path is not found</exception>
    public TreeTextComposer this[string key]
    {
        get
        {
            var keysList =
                key.Split('.').Select(k => k.Trim()).ToArray();

            var n = keysList.Length;
            var node = this;
            for (var i = 0; i < n; i++)
                node = node.GetChild(keysList[i]);

            return node;
        }
    }


    /// <summary>
    /// Create a root tree text composer node
    /// </summary>
    public TreeTextComposer()
    {
        ParentNode = null;
    }

    private TreeTextComposer([NotNull] TreeTextComposer parentNode)
    {
        ParentNode = parentNode;
    }


    /// <summary>
    /// Add a new child node with the given name to this node
    /// </summary>
    /// <param name="childName">The name of the new child node</param>
    /// <returns>The created child node</returns>
    /// <exception cref="ArgumentException">When the name is null or empty, or a child with the same name already exists</exception>
    public TreeTextComposer AddChild(string childName)
    {
        if (string.IsNullOrEmpty(childName))
            throw new ArgumentException("Child name cannot be null or empty", nameof(childName));

        if (_namedChildNodes.ContainsKey(childName))
            throw new ArgumentException($"A child with the name '{childName}' already exists under this node", nameof(childName));

        var child = new TreeTextComposer(this);

        _namedChildNodes.Add(childName, child);
        _orderedChildNodes.Add(child);

        return child;
    }

    /// <summary>
    /// Get the direct child with the given name, creating it if it does not exist yet
    /// </summary>
    /// <param name="childName">The name of the child node</param>
    /// <returns>The existing or newly created child node</returns>
    /// <exception cref="ArgumentException">When the name is null or empty</exception>
    public TreeTextComposer GetOrAddChild(string childName)
    {
        if (string.IsNullOrEmpty(childName))
            throw new ArgumentException("Child name cannot be null or empty", nameof(childName));

        if (_namedChildNodes.TryGetValue(childName, out var child))
            return child;

        child = new TreeTextComposer(this);

        _namedChildNodes.Add(childName, child);
        _orderedChildNodes.Add(child);

        return child;
    }

    /// <summary>
    /// Get the node at the given dot-separated path key, creating any missing
    /// intermediate nodes along the path
    /// </summary>
    /// <param name="key">The dot-separated path of the node</param>
    /// <returns>The existing or newly created node at the given path</returns>
    /// <exception cref="ArgumentException">When any segment of the path is null or empty</exception>
    public TreeTextComposer GetOrAddPath(string key)
    {
        var keysList =
            key.Split('.').Select(k => k.Trim()).ToArray();

        var node = this;
        foreach (var childName in keysList)
            node = node.GetOrAddChild(childName);

        return node;
    }


    /// <summary>
    /// Returns true if this node contains a direct child with the given name
    /// </summary>
    /// <param name="childName">The child node name</param>
    public bool ContainsChild(string childName)
    {
        return _namedChildNodes.ContainsKey(childName);
    }

    /// <summary>
    /// Returns true if the node at the given dot-separated path key exists under this node
    /// </summary>
    /// <param name="key">The dot-separated path of the node</param>
    public bool ContainsKey(string key)
    {
        var keysList =
            key.Split('.').Select(k => k.Trim()).ToArray();

        var n = keysList.Length;
        var node = this;
        for (var i = 0; i < n - 1; i++)
            if (!node.TryGetChild(keysList[i], out node))
                return false;

        return node.ContainsChild(keysList[^1]);
    }

    /// <summary>
    /// Get the direct child with the given name
    /// </summary>
    /// <param name="childName">The child node name</param>
    /// <returns>The child node</returns>
    /// <exception cref="KeyNotFoundException">When no child with the given name exists</exception>
    public TreeTextComposer GetChild(string childName)
    {
        return _namedChildNodes[childName];
    }

    /// <summary>
    /// Try to get the direct child with the given name
    /// </summary>
    /// <param name="childName">The child node name</param>
    /// <param name="value">The found child, or null when not found</param>
    public bool TryGetChild(string childName, [MaybeNullWhen(false)] out TreeTextComposer value)
    {
        return _namedChildNodes.TryGetValue(childName, out value);
    }

    /// <summary>
    /// Try to get the node at the given dot-separated path key
    /// </summary>
    /// <param name="key">The dot-separated path of the node</param>
    /// <param name="value">The found node, or null when not found</param>
    public bool TryGetValue(string key, [MaybeNullWhen(false)] out TreeTextComposer value)
    {
        var keysList =
            key.Split('.').Select(k => k.Trim()).ToArray();

        var n = keysList.Length;
        var node = this;
        for (var i = 0; i < n - 1; i++)
            if (!node.TryGetChild(keysList[i], out node))
            {
                value = null;
                return false;
            }

        return node.TryGetChild(keysList[^1], out value);
    }

    /// <summary>
    /// Get an enumerator over the name/child pairs of this node
    /// </summary>
    /// <returns>The children enumerator</returns>
    public IEnumerator<KeyValuePair<string, TreeTextComposer>> GetEnumerator()
    {
        return _namedChildNodes.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}