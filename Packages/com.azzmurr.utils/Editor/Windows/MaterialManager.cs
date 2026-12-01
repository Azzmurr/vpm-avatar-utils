using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UIElements;

namespace Azzmurr.Utils {
    internal class MaterialManager : CommonEditorWindow {
        public void CreateGUI() {
            var root = CreateRootUIElement();

            var actions = CreateActionsGUI();
            var materials = CreateMaterialsListGUI();

            var avatarSelector = CreateAvatarSelectorField(_ => {
                if (Avatar == null) materials.itemsSource = null;
                if (Avatar != null) materials.itemsSource = Avatar.materials;
            });

            root.Add(avatarSelector);

            ToggleLists(false);

            var scrollView = new ScrollView(ScrollViewMode.Vertical) {
                style = {
                    flexDirection = FlexDirection.Column
                }
            };

            scrollView.Add(actions);
            scrollView.Add(materials);
            root.Add(scrollView);
        }

        private MultiColumnListView CreateActionsGUI() {
            CreateActionsListGUI();

            ActionsListView.itemsSource = new List<ActionGroup> {
                new() {
                    Name = "Avatar",
                    Actions = new List<Button> {
                        new(() => { DoAndRedraw(() => Avatar.Recalculate()); }) { text = "Recalculate" },
                    }
                },
                new() {
                    Name = "Material",
                    Actions = new List<Button> {
                        new(() => { DoAndRedraw(() => Avatar.UnlockMaterials()); }) { text = "Unlock Materials", style = { maxWidth = 162 }},
                        new(() => { DoAndRedraw(() => Avatar.UpdateMaterials()); }) { text = "Update To Latest", style = { maxWidth = 162 }},
                        new(() => { DoAndRedraw(() => Avatar.LockMaterials()); }) { text = "Lock Materials", style = { maxWidth = 150 }},
                    }
                },
                new() {
                    Name = "PC Textures",
                    Actions = new List<Button> {
                        new(() => { DoAndRedraw(() => Avatar.ChangeAllPCTexturesSize(1024)); }) { text = "-> 1k", style = { maxWidth = 50}},
                        new(() => { DoAndRedraw(() => Avatar.ChangeAllPCTexturesSize(2048)); }) { text = "-> 2k", style = { maxWidth = 50}},
                        new(() => { DoAndRedraw(() => Avatar.ChangeAllPCTexturesSize(4096)); }) { text = "-> 4k", style = { maxWidth = 50}},
                        new(() => { DoAndRedraw(() => Avatar.SetBestPCTexturesFormat()); }) { text = "Set Best Format", style = { maxWidth = 150 }},
                        new(() => { DoAndRedraw(() => Avatar.CrunchThemAll()); }) { text = "CRUNCH THEM ALL", style = { maxWidth = 150 }},
                    }
                },
                new() {
                    Name = "Android Textures",
                    Actions = new List<Button> {
                        new(() => { DoAndRedraw(() => Avatar.ChangeAllAndroidTexturesSize(1024)); }) { text = "-> 1k", style = { maxWidth = 50}},
                        new(() => { DoAndRedraw(() => Avatar.ChangeAllAndroidTexturesSize(2048)); }) { text = "-> 2k", style = { maxWidth = 50}},
                        new(() => { DoAndRedraw(() => Avatar.ChangeAllAndroidTexturesSize(4096)); }) { text = "-> 4k", style = { maxWidth = 50}},
                        new(() => { DoAndRedraw(() => Avatar.SetBestAndroidTexturesFormat()); }) { text = "Set Best Format", style = { maxWidth = 150 }},
                        new(() => { DoAndRedraw(() => Avatar.MakeTexturesReadyForAndroid()); }) { text = "Prepare for Android", style = { maxWidth = 150 }},
                        new(() => { DoAndRedraw(() => Avatar.CreateQuestMaterialPresets()); }) { text = "Create Quest Material Presets", style = { maxWidth = 200 }},
                    }
                },
            };

            return ActionsListView;
        }

        private MultiColumnListView CreateMaterialsListGUI() {
            CreateMainListGUI();
            
            MainListView.columns.Add(new Column {
                title = "Material",
                width = 230,
                stretchable = false,
                resizable = false,
                makeCell = () => {
                    var field = new ObjectField {
                        objectType = typeof(Material)
                    };
                    
                    
                    return field;
                },
                bindCell = (element, index) => {
                    var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                    var materialField = (ObjectField)element;
                    materialField.value = material.Material;
                }
                
            });
            
            MainListView.columns.Add(new Column {
                title = "Shader",
                width = 100,
                resizable = true,
                makeCell = () => new Label { style = { flexGrow = 1, unityTextAlign = TextAnchor.MiddleLeft } },
                bindCell = (element, index) => {
                    var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                    var shaderLabel = (Label)element;
                    shaderLabel.text = material.ShaderName;
                }
            });
            
            MainListView.columns.Add(new Column {
                title = "Version",
                width = 100,
                resizable = true,
                makeCell = () => new Label { style = { flexGrow = 1, unityTextAlign = TextAnchor.MiddleLeft } },
                bindCell = (element, index) => {
                    var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                    var versionLabel = (Label)element;
                    versionLabel.text = material.ShaderVersion;

                    versionLabel.style.color = material.ShaderVersionError switch {
                        null => Color.white,
                        true => Color.red,
                        false => Color.green
                    };
                }
            });
            
            MainListView.columns.Add(new Column {
                title = "Locked",
                width = 100,
                resizable = true,
                makeCell = () => new Label { style = { flexGrow = 1, unityTextAlign = TextAnchor.MiddleLeft } },
                bindCell = (element, index) => {
                    var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                    var lockedLabel = (Label)element;
                    lockedLabel.text = material.ShaderLockedString;

                    lockedLabel.style.color = material.ShaderLockedError switch {
                        null => Color.white,
                        true => Color.red,
                        false => Color.green
                    };
                }
            });
            
            MainListView.columns.Add(new Column {
                title = "Check list",
                width = 100,
                resizable = false,
                makeCell = () => {
                    var button = new Button { text = "Checklist" };

                    button.clicked += () => {
                        var index = (int)button.userData;
                        var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                        
                        var window = (MaterialChecklist)GetWindow(typeof(MaterialChecklist));
                        window.titleContent = new GUIContent("Material Checklist");
                        window.SetMaterial(material.Material);
                    };

                    return button;
                },
                bindCell = (element, index) => element.userData = index
            });
            
            MainListView.columns.Add(new Column {
                title = "Unlock",
                width = 100,
                resizable = false,
                makeCell = () => {
                    var button = new Button { text = "Unlock" };

                    button.clicked += () => {
                        var index = (int)button.userData;
                        var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                        DoAndRedraw(index, material.UnlockMaterial);
                    };

                    return button;
                },
                bindCell = (element, index) => {
                    var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                    element.userData = index;
                    element.SetEnabled(material.CanUnlock);
                }
            });
            
            MainListView.columns.Add(new Column {
                title = "Update",
                width = 100,
                resizable = false,
                makeCell = () => {
                    var button = new Button { text = "Update" };

                    button.clicked += () => {
                        var index = (int)button.userData;
                        var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                        DoAndRedraw(index, material.UpdateMaterial);
                    };

                    return button;
                },
                bindCell = (element, index) => {
                    var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                    element.userData = index;
                    element.SetEnabled(material.CanUpdate);
                }
            });
            
            MainListView.columns.Add(new Column {
                title = "Lock",
                width = 100,
                resizable = false,
                makeCell = () => {
                    var button = new Button { text = "Lock" };

                    button.clicked += () => {
                        var index = (int)button.userData;
                        var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                        DoAndRedraw(index, material.LockMaterial);
                    };

                    return button;
                },
                bindCell = (element, index) => {
                    var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                    element.userData = index;
                    element.SetEnabled(material.CanLock);
                }
            });

            MainListView.columns.Add(new Column {
                title = "Translate",
                width = 100,
                resizable = false,
                makeCell = () => {
                    var button = new Button { text = "To Poiyomi" };

                    button.clicked += () => {
                        var index = (int)button.userData;
                        var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                        DoAndRedraw(index, material.TranslateMaterial);
                    };

                    return button;
                },
                bindCell = (element, index) => {
                    var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                    element.userData = index;
                    element.SetEnabled(material.CanTranslate);
                }
            });

            MainListView.columns.Add(new Column {
                title = "Textures",
                width = Length.Auto(),
                minWidth = 90,
                stretchable = true,
                resizable = true,
                makeCell = () => new VisualElement
                    { style = { flexDirection = FlexDirection.Row, flexGrow = 1, flexShrink = 0, alignItems = Align.Center } },
                bindCell = (element, index) => {
                    var material = (MaterialMeta)MainListView.viewController.GetItemForIndex(index);
                    element.Clear();
                    material.Textures
                        .ConvertAll((texture) => {
                            var element = new VisualElement {
                                style = {
                                    width = 16,
                                    height = 16,
                                    marginLeft = 8,
                                    flexShrink = 0,
                                    backgroundImage = texture.GetTextureBackground(),
                                }
                            };

                            var clickable = new Clickable(e => EditorGUIUtility.PingObject(texture.Texture));
                            element.AddManipulator(clickable);

                            return element;
                        })
                        .ForEach(element.Add);
                }
            });

            return MainListView;
        }

        [MenuItem("Azzmurr/Material Manager")]
        public static void Init() {
            var window = (MaterialManager)GetWindow(typeof(MaterialManager));
            window.titleContent = new GUIContent("Material Manager");
            window.SetAvatar(Selection.activeGameObject);
            window.Show();
        }

        [MenuItem("GameObject/Azzmurr/Material Manager", true)]
        public static bool CanShowFromSelection() {
            return Selection.activeGameObject != null;
        }

        [MenuItem("GameObject/Azzmurr/Material Manager", false)]
        public static void ShowFromSelection() {
            var window = (MaterialManager)GetWindow(typeof(MaterialManager));
            window.titleContent = new GUIContent("Material Manager");
            window.SetAvatar(Selection.activeGameObject);
            window.Show();
        }

        public static void Init(GameObject avatar) {
            var window = (MaterialManager)GetWindow(typeof(MaterialManager));
            window.titleContent = new GUIContent("Material Manager");
            window.SetAvatar(avatar);
            window.Show();
        }
    }
}
