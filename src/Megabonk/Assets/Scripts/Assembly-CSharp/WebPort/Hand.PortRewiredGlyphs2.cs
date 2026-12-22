using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Rewired;
using Rewired.Utils.Libraries.TinyJson;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.UI;

// Second batch of hand-ported Rewired glyph / TMP helper members (recovered from the
// decompiler output; helper prefix Rg2_).
// Property accessors are not hand-portable by this pipeline (only methods and
// constructors are matched), so get_/set_ members stay stubbed.

namespace Rewired.Glyphs
{
    public abstract partial class ControllerElementGlyphBase
    {
    }
}

namespace Rewired.Glyphs.UnityUI
{
    public abstract partial class UnityUIPlayerControllerElementGlyphBase
    {
    }

    public abstract partial class UnityUIControllerElementGlyphBase
    {
    }

    public partial class UnityUIDefaultGlyphOrTextTMProPrefabProvider
    {
    }

    public partial class UnityUITextMeshProGlyphHelper
    {
        // Tag handlers, backing the stubbed tagHandlers accessor: the getter only builds this
        // dictionary once ("rewiredelement"/"rewiredaction"/"rewiredplayer").
        private Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler> Rg2_TagHandlers()
        {
            if (this.__tagHandlers == null)
            {
                Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler> handlers = new Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler>();
                handlers.Add("rewiredelement", new UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler(this.ProcessTag_ControllerElement));
                handlers.Add("rewiredaction", new UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler(this.ProcessTag_Action));
                handlers.Add("rewiredplayer", new UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler(this.ProcessTag_Player));
                this.__tagHandlers = handlers;
            }
            return this.__tagHandlers;
        }

        // Common tail of a parsed attribute: the value must not be blank.
        private static void Rg2_AddAttribute(StringBuilder sbKey, StringBuilder sbValue, Dictionary<string, string> results)
        {
            if (sbValue.Length == 0) throw new Exception("Value was blank.");
            results.Add(sbKey.ToString(), sbValue.ToString());
        }

        public sealed partial class ControllerElementTag
        {
        }

        public sealed partial class ActionTag
        {
        }

        public sealed partial class PlayerTag
        {
        }
    }
}

namespace Rewired.Glyphs.UnityUI
{
    public partial class UnityUITextMeshProGlyphHelper
    {
        public static partial class TMProAssetVersionHelper
        {
        }

        public partial class TMProSprite_AssetV1_1_0
        {

            public partial class TMPro_SpriteCharacter
            {
            }

            public partial class TMPro_SpriteGlyph
            {
            }

            public partial class TMPro_SpriteAsset
            {
            }
        }
    }
}

namespace Rewired.Glyphs.UnityUI
{
    public partial class UnityUITextMeshProGlyphHelper
    {

        public partial class Asset
        {
        }

        public partial class TMProSprite_AssetV1_0_0
        {
            public partial class TMPro_SpriteAsset
            {
            }
        }

        public partial class TMProSprite_AssetV1_1_0
        {
            public partial class TMPro_SpriteAsset
            {
            }
        }
    }
}

namespace Rewired.Internal
{
    public static partial class ControllerTemplateFactory
    {
    }
}

namespace Rewired.Data
{
    public partial class UserDataStore_KeyValue
    {
    }

    public partial class UserDataStore_PlayerPrefs
    {
    }
}

namespace Rewired.Localization
{
    public partial class LocalizedStringProvider
    {
    }
}
