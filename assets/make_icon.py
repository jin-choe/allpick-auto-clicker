import pathlib
from PIL import Image, ImageDraw

out_dir = pathlib.Path(__file__).resolve().parent
ico_path = out_dir / "app.ico"

def make_icon(size: int) -> Image.Image:
    # Draw at 4x supersampling for ultra-clean anti-aliasing
    s = size * 4
    img = Image.new("RGBA", (s, s), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)

    # Rounded square dark-blue gradient feel background
    pad = int(s * 0.06)
    rad = int(s * 0.24)
    d.rounded_rectangle([pad, pad, s - pad, s - pad], radius=rad, fill=(37, 99, 235, 255))

    # Inner subtle highlight ring
    d.rounded_rectangle(
        [pad + int(s * 0.03), pad + int(s * 0.03), s - pad - int(s * 0.03), s - pad - int(s * 0.03)],
        radius=int(rad * 0.9),
        outline=(147, 197, 253, 120),
        width=max(2, int(s * 0.02)),
    )

    # Emerald click ripple arcs top-left around cursor tip
    cx, cy = int(s * 0.34), int(s * 0.32)
    r1 = int(s * 0.16)
    r2 = int(s * 0.24)
    w = max(3, int(s * 0.035))
    d.arc([cx - r1, cy - r1, cx + r1, cy + r1], start=170, end=330, fill=(52, 211, 153, 255), width=w)
    d.arc([cx - r2, cy - r2, cx + r2, cy + r2], start=185, end=315, fill=(110, 231, 183, 180), width=max(2, int(w * 0.8)))

    # Crisp white mouse cursor arrow
    pts = [
        (int(s * 0.35), int(s * 0.29)),  # tip
        (int(s * 0.35), int(s * 0.78)),  # bottom-left
        (int(s * 0.49), int(s * 0.65)),  # inner notch left
        (int(s * 0.60), int(s * 0.83)),  # tail bottom-left
        (int(s * 0.69), int(s * 0.78)),  # tail bottom-right
        (int(s * 0.58), int(s * 0.60)),  # inner notch right
        (int(s * 0.76), int(s * 0.58)),  # right wing
    ]
    d.polygon(pts, fill=(255, 255, 255, 255))

    return img.resize((size, size), Image.Resampling.LANCZOS)

sizes = [256, 64, 48, 32, 16]
images = [make_icon(sz) for sz in sizes]
images[0].save(ico_path, format="ICO", sizes=[(sz, sz) for sz in sizes])
print(f"Created {ico_path} ({ico_path.stat().st_size} bytes)")
