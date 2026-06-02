using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class HapaDocsViewerHud : MonoBehaviour
    {
        private const float Margin = 16f;
        private const float CompactWidth = 360f;
        private const float CompactHeight = 156f;
        private const float ExpandedWidth = 560f;
        private const float ExpandedHeight = 520f;
        private const int PreviewCharacterLimit = 5400;

        [SerializeField] private bool showHud = true;
        [SerializeField] private bool expanded;
        [SerializeField] private KeyCode toggleKey = KeyCode.F1;
        [SerializeField] private KeyCode cycleKey = KeyCode.F2;

        private readonly List<DocumentEntry> documents = new List<DocumentEntry>();
        private Vector2 scrollPosition;
        private int activeDocumentIndex;
        private GUIStyle panelStyle;
        private GUIStyle headerStyle;
        private GUIStyle bodyStyle;
        private GUIStyle mutedStyle;
        private GUIStyle warningStyle;
        private GUIStyle buttonStyle;
        private bool loadAttempted;

        public int DocumentCount => documents.Count;
        public int PresentDocumentCount => CountPresentDocuments();
        public bool HasReadme => HasDocument("README");
        public bool HasAgents => HasDocument("AGENTS");
        public bool HasTesting => HasDocument("TESTING");
        public bool HasFeatureParity => HasDocument("FEATURE PARITY");
        public bool RendersPrimaryDocs => HasReadme && HasAgents && HasTesting && HasFeatureParity;
        public bool SanitizesMarkdown => true;
        public bool ExecutesHtml => false;
        public bool RawCopyAvailable => true;
        public bool SourcePathVisible => !string.IsNullOrWhiteSpace(ActiveDocumentSourcePath);
        public bool IsPrimaryShellVisible => showHud;
        public string ActiveDocumentLabel => ActiveDocument?.label ?? "none";
        public string ActiveDocumentSourcePath => ActiveDocument?.sourcePath ?? string.Empty;

        private DocumentEntry ActiveDocument
        {
            get
            {
                EnsureLoaded();
                if (documents.Count == 0)
                {
                    return null;
                }

                activeDocumentIndex = Mathf.Clamp(activeDocumentIndex, 0, documents.Count - 1);
                return documents[activeDocumentIndex];
            }
        }

        public void Configure()
        {
            loadAttempted = false;
            RefreshDocuments();
        }

        public void RefreshDocuments()
        {
            documents.Clear();

            var projectRoot = ResolveProjectRoot();
            AddDocument(projectRoot, "README", "README.md", "Project launch, intent, and operator path.");
            AddDocument(projectRoot, "AGENTS", "AGENTS.md", "Agent protocol and mutation boundaries.");
            AddDocument(projectRoot, "TESTING", "TESTING.md", "Tiered smoke and verification ladder.");
            AddDocument(projectRoot, "FEATURE PARITY", "docs/FEATURE_PARITY.md", "Hapa standards coverage and gap cards.");

            loadAttempted = true;
            if (documents.Count == 0)
            {
                activeDocumentIndex = 0;
            }
            else
            {
                activeDocumentIndex = Mathf.Clamp(activeDocumentIndex, 0, documents.Count - 1);
                if (!documents[activeDocumentIndex].exists)
                {
                    for (var i = 0; i < documents.Count; i++)
                    {
                        if (documents[i].exists)
                        {
                            activeDocumentIndex = i;
                            break;
                        }
                    }
                }
            }
        }

        private void Awake()
        {
            RefreshDocuments();
        }

        private void OnGUI()
        {
            HandleHotkeys();
            if (!showHud)
            {
                return;
            }

            EnsureStyles();
            EnsureLoaded();

            var rect = ResolvePanelRect();
            GUILayout.BeginArea(rect, panelStyle);
            DrawHeader();

            var active = ActiveDocument;
            if (active == null)
            {
                GUILayout.Label("No project docs loaded.", warningStyle);
                GUILayout.EndArea();
                return;
            }

            GUILayout.Label(
                "Docs " + PresentDocumentCount + "/" + DocumentCount +
                " | active " + active.label +
                " | F1 expand | F2 cycle",
                mutedStyle);

            if (expanded)
            {
                DrawExpanded(active);
            }
            else
            {
                GUILayout.Space(6f);
                GUILayout.Label(active.description, bodyStyle);
                GUILayout.Label(Shorten(active.preview, 210), mutedStyle);
            }

            GUILayout.EndArea();
        }

        private void DrawHeader()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("DOCS // README / PROTOCOL", headerStyle);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(expanded ? "min" : "open", buttonStyle, GUILayout.Width(58f)))
            {
                expanded = !expanded;
            }
            if (GUILayout.Button("next", buttonStyle, GUILayout.Width(58f)))
            {
                CycleDocument(1);
            }
            GUILayout.EndHorizontal();
        }

        private void DrawExpanded(DocumentEntry active)
        {
            GUILayout.Space(6f);
            GUILayout.BeginHorizontal();
            for (var i = 0; i < documents.Count; i++)
            {
                var doc = documents[i];
                var previousColor = GUI.color;
                GUI.color = doc.exists ? new Color(0.65f, 1f, 0.88f) : new Color(1f, 0.55f, 0.55f);
                if (GUILayout.Button(doc.label, buttonStyle, GUILayout.Height(26f)))
                {
                    activeDocumentIndex = i;
                    scrollPosition = Vector2.zero;
                }
                GUI.color = previousColor;
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            GUILayout.Label(active.description, bodyStyle);
            GUILayout.BeginHorizontal();
            GUILayout.TextField(active.sourcePath, mutedStyle);
            if (GUILayout.Button("copy path", buttonStyle, GUILayout.Width(90f)))
            {
                GUIUtility.systemCopyBuffer = active.sourcePath;
            }
            GUILayout.EndHorizontal();

            if (!active.exists)
            {
                GUILayout.Label("Source document not found.", warningStyle);
                return;
            }

            GUILayout.Label("Safe text preview: markdown stripped, HTML/script blocks not executed.", mutedStyle);
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(330f));
            GUILayout.Label(active.preview, bodyStyle);
            GUILayout.EndScrollView();
        }

        private void HandleHotkeys()
        {
            var current = Event.current;
            if (current == null || current.type != EventType.KeyDown)
            {
                return;
            }

            if (current.keyCode == toggleKey)
            {
                expanded = !expanded;
                showHud = true;
                current.Use();
            }
            else if (current.keyCode == cycleKey)
            {
                CycleDocument(1);
                showHud = true;
                current.Use();
            }
        }

        private void CycleDocument(int direction)
        {
            EnsureLoaded();
            if (documents.Count == 0)
            {
                return;
            }

            activeDocumentIndex = (activeDocumentIndex + direction + documents.Count) % documents.Count;
            scrollPosition = Vector2.zero;
        }

        private void EnsureLoaded()
        {
            if (!loadAttempted)
            {
                RefreshDocuments();
            }
        }

        private void AddDocument(string projectRoot, string label, string relativePath, string description)
        {
            var safeRelativePath = relativePath.Replace('/', Path.DirectorySeparatorChar);
            var sourcePath = Path.GetFullPath(Path.Combine(projectRoot, safeRelativePath));
            var exists = File.Exists(sourcePath);
            var preview = exists
                ? SanitizeMarkdown(File.ReadAllText(sourcePath), PreviewCharacterLimit)
                : "Missing " + relativePath + ".";

            documents.Add(new DocumentEntry
            {
                label = label,
                relativePath = relativePath,
                sourcePath = sourcePath,
                description = description,
                exists = exists,
                preview = preview
            });
        }

        private static string ResolveProjectRoot()
        {
            var assetsPath = Application.dataPath;
            var assetsDirectory = new DirectoryInfo(assetsPath);
            return assetsDirectory.Parent == null ? assetsPath : assetsDirectory.Parent.FullName;
        }

        private static string SanitizeMarkdown(string raw, int maxCharacters)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return "empty document";
            }

            var text = raw.Replace("\r\n", "\n").Replace('\r', '\n');
            text = RemoveScriptBlocks(text);
            text = text.Replace("<", "[").Replace(">", "]");

            var lines = text.Split('\n');
            var output = new System.Text.StringBuilder(Mathf.Min(maxCharacters, text.Length));
            var inFence = false;
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i].TrimEnd();
                var trimmed = line.TrimStart();
                if (trimmed.StartsWith("```", StringComparison.Ordinal))
                {
                    inFence = !inFence;
                    continue;
                }

                if (!inFence)
                {
                    line = line.TrimStart('#', ' ');
                    line = line.Replace("|", " / ");
                    line = line.Replace("`", string.Empty);
                    line = line.Replace("**", string.Empty);
                    line = line.Replace("__", string.Empty);
                    line = line.Replace("- [ ]", "[ ]");
                    line = line.Replace("- [x]", "[x]");
                }

                if (string.IsNullOrWhiteSpace(line))
                {
                    if (output.Length > 0 && output[output.Length - 1] != '\n')
                    {
                        output.AppendLine();
                    }
                    continue;
                }

                output.AppendLine(line);
                if (output.Length >= maxCharacters)
                {
                    output.AppendLine("...");
                    output.AppendLine("Preview truncated inside Unity. Open the source path for the full document.");
                    break;
                }
            }

            return output.ToString();
        }

        private static string RemoveScriptBlocks(string text)
        {
            const string scriptOpen = "<script";
            const string scriptClose = "</script>";
            var current = text;

            while (true)
            {
                var start = current.IndexOf(scriptOpen, StringComparison.OrdinalIgnoreCase);
                if (start < 0)
                {
                    return current;
                }

                var end = current.IndexOf(scriptClose, start, StringComparison.OrdinalIgnoreCase);
                if (end < 0)
                {
                    return current.Substring(0, start) + "[script removed]";
                }

                var after = end + scriptClose.Length;
                current = current.Substring(0, start) + "[script removed]" + current.Substring(after);
            }
        }

        private bool HasDocument(string label)
        {
            EnsureLoaded();
            for (var i = 0; i < documents.Count; i++)
            {
                if (documents[i].exists && string.Equals(documents[i].label, label, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private int CountPresentDocuments()
        {
            EnsureLoaded();
            var count = 0;
            for (var i = 0; i < documents.Count; i++)
            {
                if (documents[i].exists)
                {
                    count++;
                }
            }

            return count;
        }

        private Rect ResolvePanelRect()
        {
            var width = Mathf.Min(expanded ? ExpandedWidth : CompactWidth, Mathf.Max(1f, Screen.width - Margin * 2f));
            var height = Mathf.Min(expanded ? ExpandedHeight : CompactHeight, Mathf.Max(1f, Screen.height - Margin * 2f));
            return new Rect(Margin, Mathf.Max(Margin, Screen.height - height - Margin), width, height);
        }

        private static string Shorten(string value, int maxCharacters)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length <= maxCharacters)
            {
                return value ?? string.Empty;
            }

            return value.Substring(0, maxCharacters) + "...";
        }

        private void EnsureStyles()
        {
            if (panelStyle != null)
            {
                return;
            }

            panelStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(14, 14, 12, 12),
                alignment = TextAnchor.UpperLeft
            };

            headerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.68f, 0.96f, 1f) }
            };

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                wordWrap = true,
                normal = { textColor = new Color(0.9f, 0.96f, 1f) }
            };

            mutedStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                wordWrap = true,
                normal = { textColor = new Color(0.64f, 0.78f, 0.86f) }
            };

            warningStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                wordWrap = true,
                normal = { textColor = new Color(1f, 0.63f, 0.5f) }
            };

            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.84f, 1f, 0.98f) }
            };
        }

        private sealed class DocumentEntry
        {
            public string label;
            public string relativePath;
            public string sourcePath;
            public string description;
            public bool exists;
            public string preview;
        }
    }
}
