from __future__ import annotations

import html
import zipfile
from pathlib import Path


OUT = Path("WillCreate_App_Presentation.pptx")

SLIDE_W = 13_333_000
SLIDE_H = 7_500_000

BLUE = "092E8F"
BLUE_DARK = "06164D"
BLUE_MID = "1746C2"
ORANGE = "FF6B35"
LIGHT = "F4F7FA"
TEXT = "1E2538"
MUTED = "647084"
WHITE = "FFFFFF"
GREEN = "198754"


def esc(value: str) -> str:
    return html.escape(value, quote=True)


def txbody(text: str, size: int = 2800, color: str = TEXT, bold: bool = False, align: str = "l") -> str:
    lines = text.split("\n")
    paras = []
    for line in lines:
        if line == "":
            paras.append("<a:p/>")
            continue
        b = "<a:b/>" if bold else ""
        paras.append(
            f'<a:p><a:pPr algn="{align}"/>'
            f'<a:r><a:rPr lang="en-US" sz="{size}">{b}<a:solidFill><a:srgbClr val="{color}"/></a:solidFill></a:rPr>'
            f"<a:t>{esc(line)}</a:t></a:r></a:p>"
        )
    return '<p:txBody><a:bodyPr wrap="square"/><a:lstStyle/>' + "".join(paras) + "</p:txBody>"


def shape(shape_id: int, name: str, x: int, y: int, cx: int, cy: int, fill: str, line: str | None = None, radius: str = "roundRect") -> str:
    ln = '<a:ln><a:noFill/></a:ln>' if line is None else f'<a:ln w="12700"><a:solidFill><a:srgbClr val="{line}"/></a:solidFill></a:ln>'
    return f"""
    <p:sp>
      <p:nvSpPr><p:cNvPr id="{shape_id}" name="{esc(name)}"/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
      <p:spPr>
        <a:xfrm><a:off x="{x}" y="{y}"/><a:ext cx="{cx}" cy="{cy}"/></a:xfrm>
        <a:prstGeom prst="{radius}"><a:avLst/></a:prstGeom>
        <a:solidFill><a:srgbClr val="{fill}"/></a:solidFill>
        {ln}
      </p:spPr>
    </p:sp>
    """


def text_box(shape_id: int, name: str, x: int, y: int, cx: int, cy: int, text: str, size: int = 2800, color: str = TEXT, bold: bool = False, align: str = "l") -> str:
    return f"""
    <p:sp>
      <p:nvSpPr><p:cNvPr id="{shape_id}" name="{esc(name)}"/><p:cNvSpPr txBox="1"/><p:nvPr/></p:nvSpPr>
      <p:spPr><a:xfrm><a:off x="{x}" y="{y}"/><a:ext cx="{cx}" cy="{cy}"/></a:xfrm><a:prstGeom prst="rect"><a:avLst/></a:prstGeom><a:noFill/><a:ln><a:noFill/></a:ln></p:spPr>
      {txbody(text, size, color, bold, align)}
    </p:sp>
    """


def bullet_list(shape_id: int, name: str, x: int, y: int, cx: int, cy: int, items: list[str], size: int = 2500) -> str:
    paras = []
    for item in items:
        paras.append(
            f'<a:p><a:pPr marL="342900" indent="-171450"><a:buChar char="•"/></a:pPr>'
            f'<a:r><a:rPr lang="en-US" sz="{size}"><a:solidFill><a:srgbClr val="{TEXT}"/></a:solidFill></a:rPr>'
            f"<a:t>{esc(item)}</a:t></a:r></a:p>"
        )
    return f"""
    <p:sp>
      <p:nvSpPr><p:cNvPr id="{shape_id}" name="{esc(name)}"/><p:cNvSpPr txBox="1"/><p:nvPr/></p:nvSpPr>
      <p:spPr><a:xfrm><a:off x="{x}" y="{y}"/><a:ext cx="{cx}" cy="{cy}"/></a:xfrm><a:prstGeom prst="rect"><a:avLst/></a:prstGeom><a:noFill/><a:ln><a:noFill/></a:ln></p:spPr>
      <p:txBody><a:bodyPr wrap="square"/><a:lstStyle/>{"".join(paras)}</p:txBody>
    </p:sp>
    """


def slide_xml(parts: list[str]) -> str:
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:sld xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main"
       xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"
       xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main">
  <p:cSld><p:spTree>
    <p:nvGrpSpPr><p:cNvPr id="1" name=""/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr>
    <p:grpSpPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="0" cy="0"/><a:chOff x="0" y="0"/><a:chExt cx="0" cy="0"/></a:xfrm></p:grpSpPr>
    {''.join(parts)}
  </p:spTree></p:cSld>
  <p:clrMapOvr><a:masterClrMapping/></p:clrMapOvr>
</p:sld>"""


def title_slide(title: str, subtitle: str) -> str:
    parts = [
        shape(2, "Background", 0, 0, SLIDE_W, SLIDE_H, BLUE_DARK, radius="rect"),
        shape(3, "Accent", 0, 0, 420_000, SLIDE_H, ORANGE, radius="rect"),
        shape(4, "Phone", 8_400_000, 720_000, 2_450_000, 5_900_000, WHITE, None),
        shape(5, "PhoneHeader", 8_650_000, 1_020_000, 1_950_000, 520_000, BLUE, None),
        text_box(6, "PhoneTitle", 8_850_000, 1_120_000, 1_550_000, 300_000, "DeathSwitch", 1900, WHITE, True, "ctr"),
        shape(7, "Ring", 9_050_000, 1_900_000, 1_150_000, 1_150_000, ORANGE, None, "ellipse"),
        shape(8, "RingInner", 9_185_000, 2_035_000, 880_000, 880_000, BLUE, None, "ellipse"),
        text_box(9, "Percent", 9_270_000, 2_260_000, 700_000, 340_000, "15%", 2600, WHITE, True, "ctr"),
        text_box(10, "PhoneBody", 8_760_000, 3_430_000, 1_750_000, 1_450_000, "Live signals\nBeneficiaries\nLocal documents", 1550, TEXT, False, "ctr"),
        text_box(11, "Title", 880_000, 1_580_000, 6_800_000, 950_000, title, 5000, WHITE, True),
        text_box(12, "Subtitle", 900_000, 2_720_000, 6_250_000, 900_000, subtitle, 2350, "DCE6FF"),
        text_box(13, "Footer", 920_000, 6_250_000, 5_900_000, 420_000, "ASP.NET Core MVC | Razor views | SQLite local prototype", 1800, "B8C7FF"),
    ]
    return slide_xml(parts)


def content_slide(title: str, bullets: list[str], right_title: str | None = None, right_lines: list[str] | None = None) -> str:
    parts = [
        shape(2, "Background", 0, 0, SLIDE_W, SLIDE_H, LIGHT, radius="rect"),
        shape(3, "TopBar", 0, 0, SLIDE_W, 350_000, BLUE, radius="rect"),
        text_box(4, "Title", 720_000, 680_000, 6_900_000, 650_000, title, 3600, TEXT, True),
        bullet_list(5, "Bullets", 790_000, 1_620_000, 6_150_000, 4_900_000, bullets),
    ]
    if right_title:
        parts += [
            shape(6, "RightPanel", 7_560_000, 1_180_000, 4_780_000, 5_370_000, WHITE, "E4E8F0"),
            shape(7, "RightAccent", 7_560_000, 1_180_000, 150_000, 5_370_000, ORANGE, None, "rect"),
            text_box(8, "RightTitle", 7_940_000, 1_580_000, 3_800_000, 450_000, right_title, 2500, BLUE, True),
        ]
        y = 2_260_000
        sid = 9
        for line in right_lines or []:
            parts.append(shape(sid, "MiniCard", 7_980_000, y, 3_570_000, 530_000, "F8FAFF", "E8ECF5")); sid += 1
            parts.append(text_box(sid, "MiniText", 8_180_000, y + 110_000, 3_150_000, 260_000, line, 1700, TEXT, False)); sid += 1
            y += 720_000
    return slide_xml(parts)


def metric_slide() -> str:
    parts = [
        shape(2, "Background", 0, 0, SLIDE_W, SLIDE_H, LIGHT, radius="rect"),
        text_box(3, "Title", 720_000, 590_000, 7_600_000, 620_000, "DeathSwitch Signal Model", 3600, TEXT, True),
        text_box(4, "Intro", 740_000, 1_220_000, 8_800_000, 450_000, "The repository combines local signals into a weighted probability score out of 100.", 2000, MUTED),
    ]
    signals = [
        ("Hospital discharge code", 40, BLUE),
        ("BI-1663 portal document", 30, ORANGE),
        ("Next of kin report", 15, BLUE_MID),
        ("Liveness ping", 10, GREEN),
        ("Network presence", 5, "7C8AA5"),
    ]
    y = 1_950_000
    sid = 5
    for name, score, color in signals:
        parts.append(text_box(sid, "SignalName", 980_000, y + 45_000, 3_300_000, 320_000, name, 1900, TEXT, True)); sid += 1
        parts.append(shape(sid, "Track", 4_550_000, y, 6_000_000, 410_000, "E2E7F0", None)); sid += 1
        parts.append(shape(sid, "Bar", 4_550_000, y, int(6_000_000 * score / 40), 410_000, color, None)); sid += 1
        parts.append(text_box(sid, "Score", 10_760_000, y + 45_000, 900_000, 320_000, f"{score} pts", 1900, TEXT, True)); sid += 1
        y += 820_000
    parts.append(shape(sid, "ThresholdCard", 8_850_000, 5_620_000, 3_160_000, 850_000, BLUE_DARK, None)); sid += 1
    parts.append(text_box(sid, "ThresholdText", 9_080_000, 5_830_000, 2_700_000, 320_000, "Trigger thresholds: 40% alert, 70% emergency, 85% full release", 1650, WHITE, True, "ctr"))
    return slide_xml(parts)


def architecture_slide() -> str:
    parts = [
        shape(2, "Background", 0, 0, SLIDE_W, SLIDE_H, LIGHT, radius="rect"),
        text_box(3, "Title", 720_000, 570_000, 7_200_000, 620_000, "Technical Architecture", 3600, TEXT, True),
    ]
    boxes = [
        ("Controllers", "HomeController\nDeathSwitchController\nLovedOnesController", 830_000, 1_700_000, BLUE),
        ("Models", "DashboardViewModel\nDeathSwitchViewModel\nMoneyBeneficiaryViewModel", 4_380_000, 1_700_000, ORANGE),
        ("Views", "Razor pages\nMobile-first UI\nBootstrap Icons", 7_930_000, 1_700_000, BLUE_MID),
        ("Data Layer", "DeathSwitchRepository\nSQLite willcreate.db\nApp_Data/uploads", 4_380_000, 4_440_000, GREEN),
    ]
    sid = 4
    for title, body, x, y, color in boxes:
        parts.append(shape(sid, title, x, y, 2_700_000, 1_540_000, WHITE, "DDE4F0")); sid += 1
        parts.append(shape(sid, title + "Head", x, y, 2_700_000, 360_000, color, None)); sid += 1
        parts.append(text_box(sid, title + "Label", x + 160_000, y + 70_000, 2_380_000, 220_000, title, 1750, WHITE, True, "ctr")); sid += 1
        parts.append(text_box(sid, title + "Body", x + 210_000, y + 560_000, 2_270_000, 720_000, body, 1550, TEXT, False, "ctr")); sid += 1
    parts.append(text_box(sid, "Note", 1_340_000, 6_360_000, 10_500_000, 320_000, "The app currently runs as a local demo: signals, documents, beneficiaries, and settings are stored on the machine.", 1700, MUTED, False, "ctr"))
    return slide_xml(parts)


def content_types(slide_count: int) -> str:
    overrides = "".join(
        f'<Override PartName="/ppt/slides/slide{i}.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.slide+xml"/>'
        for i in range(1, slide_count + 1)
    )
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/ppt/presentation.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.presentation.main+xml"/>
  <Override PartName="/ppt/theme/theme1.xml" ContentType="application/vnd.openxmlformats-officedocument.theme+xml"/>
  <Override PartName="/ppt/slideMasters/slideMaster1.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.slideMaster+xml"/>
  <Override PartName="/ppt/slideLayouts/slideLayout1.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.slideLayout+xml"/>
  {overrides}
</Types>"""


def presentation_xml(slide_count: int) -> str:
    ids = "".join(f'<p:sldId id="{255+i}" r:id="rId{i}"/>' for i in range(1, slide_count + 1))
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:presentation xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main"
 xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"
 xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main">
  <p:sldMasterIdLst><p:sldMasterId id="2147483648" r:id="rId{slide_count + 2}"/></p:sldMasterIdLst>
  <p:sldIdLst>{ids}</p:sldIdLst>
  <p:sldSz cx="{SLIDE_W}" cy="{SLIDE_H}" type="wide"/>
  <p:notesSz cx="6858000" cy="9144000"/>
</p:presentation>"""


def presentation_rels(slide_count: int) -> str:
    rels = "".join(
        f'<Relationship Id="rId{i}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slide" Target="slides/slide{i}.xml"/>'
        for i in range(1, slide_count + 1)
    )
    rels += f'<Relationship Id="rId{slide_count + 1}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme" Target="theme/theme1.xml"/>'
    rels += f'<Relationship Id="rId{slide_count + 2}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideMaster" Target="slideMasters/slideMaster1.xml"/>'
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">{rels}</Relationships>"""


ROOT_RELS = """<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="ppt/presentation.xml"/>
</Relationships>"""


THEME = """<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<a:theme xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" name="WillCreate">
  <a:themeElements>
    <a:clrScheme name="WillCreate"><a:dk1><a:srgbClr val="06164D"/></a:dk1><a:lt1><a:srgbClr val="FFFFFF"/></a:lt1><a:dk2><a:srgbClr val="1E2538"/></a:dk2><a:lt2><a:srgbClr val="F4F7FA"/></a:lt2><a:accent1><a:srgbClr val="092E8F"/></a:accent1><a:accent2><a:srgbClr val="FF6B35"/></a:accent2><a:accent3><a:srgbClr val="198754"/></a:accent3><a:accent4><a:srgbClr val="1746C2"/></a:accent4><a:accent5><a:srgbClr val="647084"/></a:accent5><a:accent6><a:srgbClr val="DCE6FF"/></a:accent6><a:hlink><a:srgbClr val="092E8F"/></a:hlink><a:folHlink><a:srgbClr val="092E8F"/></a:folHlink></a:clrScheme>
    <a:fontScheme name="Aptos"><a:majorFont><a:latin typeface="Aptos Display"/></a:majorFont><a:minorFont><a:latin typeface="Aptos"/></a:minorFont></a:fontScheme>
    <a:fmtScheme name="Default"><a:fillStyleLst><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:fillStyleLst><a:lnStyleLst><a:ln w="6350"><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:ln></a:lnStyleLst><a:effectStyleLst><a:effectStyle><a:effectLst/></a:effectStyle></a:effectStyleLst><a:bgFillStyleLst><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:bgFillStyleLst></a:fmtScheme>
  </a:themeElements>
</a:theme>"""


SLIDE_MASTER = f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:sldMaster xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main"
 xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"
 xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main">
  <p:cSld><p:spTree>
    <p:nvGrpSpPr><p:cNvPr id="1" name=""/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr>
    <p:grpSpPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="0" cy="0"/><a:chOff x="0" y="0"/><a:chExt cx="0" cy="0"/></a:xfrm></p:grpSpPr>
  </p:spTree></p:cSld>
  <p:clrMap bg1="lt1" tx1="dk1" bg2="lt2" tx2="dk2" accent1="accent1" accent2="accent2" accent3="accent3" accent4="accent4" accent5="accent5" accent6="accent6" hlink="hlink" folHlink="folHlink"/>
  <p:sldLayoutIdLst><p:sldLayoutId id="2147483649" r:id="rId1"/></p:sldLayoutIdLst>
  <p:txStyles><p:titleStyle/><p:bodyStyle/><p:otherStyle/></p:txStyles>
</p:sldMaster>"""


SLIDE_MASTER_RELS = """<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideLayout" Target="../slideLayouts/slideLayout1.xml"/>
  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme" Target="../theme/theme1.xml"/>
</Relationships>"""


SLIDE_LAYOUT = """<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:sldLayout xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main"
 xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"
 xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main" type="blank" preserve="1">
  <p:cSld name="Blank"><p:spTree>
    <p:nvGrpSpPr><p:cNvPr id="1" name=""/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr>
    <p:grpSpPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="0" cy="0"/><a:chOff x="0" y="0"/><a:chExt cx="0" cy="0"/></a:xfrm></p:grpSpPr>
  </p:spTree></p:cSld>
  <p:clrMapOvr><a:masterClrMapping/></p:clrMapOvr>
</p:sldLayout>"""


SLIDE_LAYOUT_RELS = """<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideMaster" Target="../slideMasters/slideMaster1.xml"/>
</Relationships>"""


slides = [
    title_slide("WillCreate", "A mobile banking prototype for protecting loved ones and releasing remaining bank-account money through a verified DeathSwitch workflow."),
    content_slide(
        "What The App Does",
        [
            "Shows a mobile-first banking dashboard for Thabo Mokoena with balance, activity, and a live DeathSwitch entry point.",
            "Monitors signals that may indicate the account holder has passed away.",
            "Manages beneficiaries and percentage allocations for money left in the bank account.",
            "Requires identity verification before adding a beneficiary.",
        ],
        "Current Demo Data",
        ["Account: MYMO PLUS ending 3148", "Balance: R62,418.07", "Protected loved ones: 4", "Last liveness ping: 12 days"],
    ),
    content_slide(
        "Core User Journey",
        [
            "Open the banking home screen and select Open DeathSwitch.",
            "Review probability, thresholds, live signals, beneficiaries, documents, and workflow status.",
            "Confirm alive, record hospital or next-of-kin signals, or upload a BI-1663 document.",
            "Verify identity through SA ID, face-scan placeholder, and fingerprint placeholder before adding a beneficiary.",
        ],
        "Screens In Code",
        ["Home dashboard", "DeathSwitch dashboard", "Verify identity", "Add beneficiary", "Loved ones list"],
    ),
    metric_slide(),
    content_slide(
        "Trigger Thresholds",
        [
            "40%: alert beneficiaries and softly freeze large transfers.",
            "70%: make emergency bank-account money release available.",
            "85%: begin full bank-account money distribution.",
            "Below 40%: continue local monitoring without release action.",
        ],
        "Design Intent",
        ["Gradual escalation", "Human-readable status", "Transparent weighted score", "Local demo controls"],
    ),
    content_slide(
        "Beneficiary Management",
        [
            "Beneficiaries store full name, relationship, and allocation percentage.",
            "Total allocation is protected from going over 100%.",
            "Seeded beneficiaries: spouse 50%, daughter 20%, son 20%, mother 10%.",
            "Loved ones screen displays ID status, media proof labels, bank mask, and name-match status.",
        ],
        "Trust Signals",
        ["ID verified", "Voice or video proof", "Bank record match", "Emergency-first badge"],
    ),
    content_slide(
        "Identity & Safety Flow",
        [
            "A 13-digit South African ID input is validated on the verification screen.",
            "Face scan and fingerprint steps are explicitly marked as prototype placeholders.",
            "The app explains that no real camera, fingerprint reader, or verification service is connected.",
            "Only after the prototype identity flow does the user reach the add-beneficiary form.",
        ],
        "Why It Matters",
        ["Prevents casual beneficiary changes", "Makes the sensitive workflow feel deliberate", "Shows future integration points"],
    ),
    architecture_slide(),
    content_slide(
        "Implementation Details",
        [
            "Built with ASP.NET Core MVC on .NET, using controllers, Razor views, and view models.",
            "DeathSwitchRepository owns SQLite setup, seeded records, signal scoring, uploads, and beneficiary changes.",
            "Local documents are saved under App_Data/uploads and linked in UploadedDocuments.",
            "UI uses Bootstrap, Bootstrap Icons, mobile-width containers, and a Standard Bank-inspired blue/orange visual language.",
        ],
        "Key Files",
        ["Program.cs", "Data/DeathSwitchRepository.cs", "Controllers/*.cs", "Models/*.cs", "Views/*/*.cshtml"],
    ),
    content_slide(
        "Demo Script",
        [
            "Start on Home: show the banking balance and DeathSwitch live banner.",
            "Open DeathSwitch: explain probability, live signals, thresholds, and liveness ping.",
            "Upload a document or record a signal: show how the score changes locally.",
            "Walk through identity verification, then add a beneficiary with an allocation percentage.",
            "Close on the loved ones dashboard: all recipients are visible and allocation totals are clear.",
        ],
        "Next Steps",
        ["Real identity provider", "Real bank account integration", "Audit log and consent", "Admin/legal review states"],
    ),
]


def main() -> None:
    if OUT.exists():
        OUT.unlink()
    with zipfile.ZipFile(OUT, "w", zipfile.ZIP_DEFLATED) as z:
        z.writestr("[Content_Types].xml", content_types(len(slides)))
        z.writestr("_rels/.rels", ROOT_RELS)
        z.writestr("ppt/presentation.xml", presentation_xml(len(slides)))
        z.writestr("ppt/_rels/presentation.xml.rels", presentation_rels(len(slides)))
        z.writestr("ppt/theme/theme1.xml", THEME)
        z.writestr("ppt/slideMasters/slideMaster1.xml", SLIDE_MASTER)
        z.writestr("ppt/slideMasters/_rels/slideMaster1.xml.rels", SLIDE_MASTER_RELS)
        z.writestr("ppt/slideLayouts/slideLayout1.xml", SLIDE_LAYOUT)
        z.writestr("ppt/slideLayouts/_rels/slideLayout1.xml.rels", SLIDE_LAYOUT_RELS)
        for i, content in enumerate(slides, 1):
            z.writestr(f"ppt/slides/slide{i}.xml", content)
            z.writestr(
                f"ppt/slides/_rels/slide{i}.xml.rels",
                '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideLayout" Target="../slideLayouts/slideLayout1.xml"/></Relationships>',
            )
    print(OUT.resolve())


if __name__ == "__main__":
    main()
