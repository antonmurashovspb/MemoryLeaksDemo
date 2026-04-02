namespace CopilotManagedLeaksApp
{
    public static class StaticCache
    {
        private static readonly LinkedList<(string k, string v)> _order = new();
        private static readonly Dictionary<string, LinkedListNode<(string k, string v)>> _store = new();

        public static void Add(string k, string v)
        {
            if (_store.TryGetValue(k, out var node))
            {
                _order.Remove(node);
                node.Value = (k, v);
                _order.AddFirst(node);
            }
            else
            {
                var newNode = new LinkedListNode<(string k, string v)>((k, v));
                _order.AddFirst(newNode);
                _store[k] = newNode;
            }
        }
        public static int Count => _store.Count;
        public static void Clear() { _order.Clear(); _store.Clear(); }
    }
}
