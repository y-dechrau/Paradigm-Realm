# Installs the SpriteCook animals (owner request, 2 Dec 2026). Run from the Unity folder's parent with Python 3 + Pillow:
#   python install_animals.py <repo root>
# Stills: SpriteCook/candidates/<pick>.png -> Assets/Resources/Sprites/animal-K.png (128 x 128, figure fitted to 124 px,
#   centred, feet on row 125). The .meta files of the stills are left as they are.
# Clips: SpriteCook/anim/K-walk-sheet.png (6 frames) and K-attack-sheet.png (8 frames), square frames side by side
#   -> Assets/Resources/Visuals/Animals/animal-K-walk-NN.png / -attack-NN.png at 192 x 192, each with a new .meta.
import os, sys, uuid
from PIL import Image
root = sys.argv[1]
here = os.path.join(root, "Unity", "Design", "Animal-Art-2026-12-02")
res = os.path.join(root, "Unity", "Assets", "Resources")
PICKS = {0: "0-lion-b", 1: "1-smilodon-a", 2: "2-bear-a", 3: "3-wolf-b", 4: "4-sloth-a", 5: "5-mammoth-a", 6: "6-rhino-b"}
META = """fileFormatVersion: 2
guid: {guid}
TextureImporter:
  serializedVersion: 13
  mipmaps:
    enableMipMap: 0
  isReadable: 1
  textureType: 0
  alphaIsTransparency: 1
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 0
    aniso: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  textureCompression: 0
"""
def fit(img, size=128, fitpx=124, foot=125):
    img = img.convert("RGBA"); box = img.getchannel("A").point(lambda a: 255 if a > 24 else 0).getbbox()
    img = img.crop(box); k = fitpx / max(img.width, img.height)
    img = img.resize((max(1, round(img.width * k)), max(1, round(img.height * k))), Image.LANCZOS)
    out = Image.new("RGBA", (size, size), (0, 0, 0, 0)); out.paste(img, ((size - img.width) // 2, foot - img.height), img); return out
for k, pick in PICKS.items():
    fit(Image.open(os.path.join(here, "SpriteCook", "candidates", pick + ".png"))).save(os.path.join(res, "Sprites", "animal-%d.png" % k))
dest = os.path.join(res, "Visuals", "Animals"); os.makedirs(dest, exist_ok=True)
if not os.path.exists(dest + ".meta"):
    open(dest + ".meta", "w", newline="\n").write("fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n" % uuid.uuid4().hex)
for k in PICKS:
    for clip, n in (("walk", 6), ("attack", 8)):
        src = os.path.join(here, "SpriteCook", "anim", "%d-%s-sheet.png" % (k, clip))
        if not os.path.exists(src): print("missing", src); continue
        sheet = Image.open(src).convert("RGBA"); fw = sheet.width // n
        for f in range(n):
            name = os.path.join(dest, "animal-%d-%s-%02d.png" % (k, clip, f))
            sheet.crop((f * fw, 0, (f + 1) * fw, sheet.height)).resize((192, 192), Image.LANCZOS).save(name)
            if not os.path.exists(name + ".meta"): open(name + ".meta", "w", newline="\n").write(META.format(guid=uuid.uuid4().hex))
# Review sheet: still beside every frame of both clips, on grass.
rows = []
for k in PICKS:
    still = Image.open(os.path.join(res, "Sprites", "animal-%d.png" % k))
    frames = [still] + [Image.open(os.path.join(dest, "animal-%d-%s-%02d.png" % (k, c, f))).resize((128, 128)) for c, n in (("walk", 6), ("attack", 8)) for f in range(n) if os.path.exists(os.path.join(dest, "animal-%d-%s-%02d.png" % (k, c, f)))]
    rows.append(frames)
sheet = Image.new("RGBA", (128 * 15, 128 * len(rows)), (74, 96, 58, 255))
for r, frames in enumerate(rows):
    for c, im in enumerate(frames): sheet.paste(im, (c * 128, r * 128), im)
sheet.save(os.path.join(here, "animals-installed.png")); print("installed")
