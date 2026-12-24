using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Day2eEditor
{
    /// <summary>
    /// The XML serializer drops comments. This puts the comments from the file on disk back into
    /// the newly written XML, beside the same entries, so saving keeps what was written by hand.
    /// </summary>
    public static class XmlCommentKeeper
    {
        /// <summary>
        /// Returns <paramref name="newXml"/> with the comments from <paramref name="oldXml"/> added.
        /// Returns <paramref name="newXml"/> itself when there are no comments to keep. Throws if
        /// <paramref name="oldXml"/> isn't valid XML or anything other than comments would change.
        /// </summary>
        public static byte[] Merge(byte[] oldXml, byte[] newXml)
        {
            var oldDoc = Load(oldXml, LoadOptions.PreserveWhitespace);
            if (!oldDoc.DescendantNodes().OfType<XComment>().Any())
                return newXml;

            var newDoc = Load(newXml, LoadOptions.PreserveWhitespace);
            CopyComments(oldDoc, newDoc);

            using var buffer = new MemoryStream();
            // The whitespace is already in the document, so the writer mustn't indent it again
            using (var writer = XmlWriter.Create(buffer, new XmlWriterSettings { Indent = false }))
            {
                newDoc.Save(writer);
            }

            var merged = buffer.ToArray();
            if (!SameWithoutComments(merged, newXml))
                throw new InvalidOperationException("adding them would have changed the settings.");
            return merged;
        }

        private static XDocument Load(byte[] xml, LoadOptions options)
        {
            using var stream = new MemoryStream(xml);
            return XDocument.Load(stream, options);
        }

        private static bool SameWithoutComments(byte[] merged, byte[] original)
        {
            var doc = Load(merged, LoadOptions.None);
            doc.DescendantNodes().OfType<XComment>().Remove();
            return XNode.DeepEquals(doc.Root, Load(original, LoadOptions.None).Root);
        }

        private static void CopyComments(XContainer oldParent, XContainer newParent)
        {
            var matches = MatchChildren(oldParent, newParent);

            // Where the last comment on a line went, so the next one on that line follows it
            var lastOnLine = new Dictionary<XNode, XNode>();
            foreach (var comment in oldParent.Nodes().OfType<XComment>().ToList())
                AddComment(comment, newParent, matches, lastOnLine);

            foreach (var (oldChild, newChild) in matches)
                CopyComments(oldChild, newChild);
        }

        private static void AddComment(XComment comment, XContainer newParent,
            Dictionary<XElement, XElement> matches, Dictionary<XNode, XNode> lastOnLine)
        {
            var copy = new XComment(comment.Value);

            // A value such as <nominal>5</nominal>: added whitespace would become part of the value
            if (newParent is XElement leaf && !leaf.HasElements && !string.IsNullOrWhiteSpace(leaf.Value))
            {
                leaf.Add(copy);
                return;
            }

            var previous = PreviousElementOnSameLine(comment, out var sameLine);

            // <item /> <!-- comment --> stays on the item's line
            if (sameLine && previous != null && matches.TryGetValue(previous, out var newPrevious))
            {
                lastOnLine.GetValueOrDefault(newPrevious, newPrevious).AddAfterSelf(new XText(" "), copy);
                lastOnLine[newPrevious] = copy;
                return;
            }

            // <item> <!-- comment --> stays on the line of the opening tag
            if (sameLine && previous == null && newParent is XElement { HasElements: true } parent)
            {
                if (lastOnLine.TryGetValue(parent, out var last))
                    last.AddAfterSelf(new XText(" "), copy);
                else
                    parent.AddFirst(new XText(" "), copy);
                lastOnLine[parent] = copy;
                return;
            }

            // Otherwise the comment is a heading: it goes above the next entry that is still there
            var newLine = "\n" + Indent(newParent);
            var next = comment.ElementsAfterSelf().FirstOrDefault(matches.ContainsKey);
            if (next != null)
            {
                matches[next].AddBeforeSelf(copy, new XText(newLine));
                return;
            }

            // Nothing left below it: put it at the end, before the closing tag
            if (newParent.LastNode is XText closing)
                closing.AddBeforeSelf(new XText(newLine), copy);
            else if (newParent is XElement element)
                element.Add(new XText(newLine), copy, new XText("\n" + Indent(element.Parent)));
            else
                newParent.Add(new XText("\n"), copy);
        }

        private static XElement? PreviousElementOnSameLine(XComment comment, out bool sameLine)
        {
            sameLine = true;
            var node = comment.PreviousNode;
            while (node is XText or XComment)
            {
                if (node is XText text && text.Value.Contains('\n'))
                    sameLine = false;
                node = node.PreviousNode;
            }
            return node as XElement;
        }

        private static string Indent(XContainer? parent)
            => new('\t', parent is XElement element ? element.AncestorsAndSelf().Count() : 0);

        /// <summary>Pairs each old child element with the new element for the same entry.</summary>
        private static Dictionary<XElement, XElement> MatchChildren(XContainer oldParent, XContainer newParent)
        {
            var matches = new Dictionary<XElement, XElement>();

            if (oldParent is XDocument oldDoc && newParent is XDocument newDoc)
            {
                matches[oldDoc.Root!] = newDoc.Root!;
                return matches;
            }

            var oldChildren = oldParent.Elements().ToList();
            var newChildren = newParent.Elements().ToList();
            var newIndex = newChildren.Select((x, i) => (x, i)).ToDictionary(p => p.x, p => p.i);
            var used = new HashSet<XElement>();

            void Pair(XElement oldChild, XElement newChild)
            {
                matches[oldChild] = newChild;
                used.Add(newChild);
            }

            // Same tag and name (or, with no name, the same attributes and value)
            PairInOrder(oldChildren, newChildren, IdentityKey);

            // Entries without a name whose settings were edited: same tag, in order
            PairInOrder(
                oldChildren.Where(x => !matches.ContainsKey(x) && !HasName(x)),
                newChildren.Where(x => !used.Contains(x) && !HasName(x)),
                x => x.Name.LocalName);

            // A renamed entry: the only change between two neighbours that both still match
            for (int i = 0; i < oldChildren.Count; i++)
            {
                var oldChild = oldChildren[i];
                if (matches.ContainsKey(oldChild))
                    continue;

                int position = 0;
                if (i > 0)
                {
                    if (!matches.TryGetValue(oldChildren[i - 1], out var before))
                        continue;
                    position = newIndex[before] + 1;
                }
                if (position >= newChildren.Count)
                    continue;

                var candidate = newChildren[position];
                if (used.Contains(candidate) || candidate.Name != oldChild.Name)
                    continue;

                var oldNext = i + 1 < oldChildren.Count ? oldChildren[i + 1] : null;
                var newNext = position + 1 < newChildren.Count ? newChildren[position + 1] : null;
                if (oldNext == null ? newNext == null : matches.TryGetValue(oldNext, out var after) && after == newNext)
                    Pair(oldChild, candidate);
            }

            return matches;

            void PairInOrder(IEnumerable<XElement> olds, IEnumerable<XElement> news, Func<XElement, string> key)
            {
                var waiting = news.GroupBy(key).ToDictionary(g => g.Key, g => new Queue<XElement>(g));
                foreach (var oldChild in olds.ToList())
                {
                    if (waiting.TryGetValue(key(oldChild), out var queue) && queue.Count > 0)
                        Pair(oldChild, queue.Dequeue());
                }
            }
        }

        private static bool HasName(XElement element) => element.Attribute("name") != null;

        private static string IdentityKey(XElement element)
        {
            var key = new StringBuilder(element.Name.LocalName).Append('|');
            if (element.Attribute("name") is XAttribute name)
                return key.Append(name.Value).ToString();

            foreach (var attribute in element.Attributes().OrderBy(a => a.Name.LocalName, StringComparer.Ordinal))
                key.Append(attribute.Name.LocalName).Append('=').Append(attribute.Value).Append(';');
            if (!element.HasElements)
                key.Append(element.Value);
            return key.ToString();
        }
    }
}
