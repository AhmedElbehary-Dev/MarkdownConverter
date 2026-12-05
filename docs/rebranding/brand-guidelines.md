# Nuvokitra Brand Guidelines

Status: approved identity assets are verified and prepared in Phase 2.2. Public UI identity migration remains gated to Phase 2.3.

| Element | Approved value |
|---|---|
| Product | Nuvokitra |
| Category | Desktop Productivity Suite |
| Slogan | Everyday tools. One private workspace. |
| Visual identity | Charcoal and Purple |
| UI libraries | Semi.Avalonia + Ursa |

The approved ZIP is the only source of truth for logos and marks. Preserve supplied pixels, geometry, connected purple modules, gradients, colors, proportions, typography, and transparency. Keep the four supplied PNGs byte-for-byte unchanged. Derive application/platform icons only from `brand_mark.png`; generated raster derivatives use alpha-aware Lanczos resampling and preserve the full source canvas. Preserve source and generated checksums. Do not redraw, trace, recolor, stretch, crop, create independent logo variations, or make an SVG with an embedded bitmap. Existing colored `Assets/Icons/*.svg` are tool icons and remain separate.

The white wordmark and lockups are intended for dark surfaces. Do not recolor them or use them on a light surface where visibility is lost. The approved standalone mark may be used where a square mark is required.

Keep “Markdown Converter” as the name of the conversion tool within Nuvokitra. Preserve historical authorship, copyright and license content. Repository and trademark/domain decisions are outside this implementation gate. This phase prepares assets only; visible identity and existing icon references remain unchanged until Phase 2.3.
