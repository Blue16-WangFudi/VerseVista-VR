import re
import sys
from pathlib import Path
from urllib.parse import unquote


ROOT = Path(__file__).resolve().parents[2]
MARKDOWN_LINK = re.compile(r"\[[^\]]+\]\(([^)]+)\)")
SKIP_PARTS = {
    ".git",
    ".idea",
    ".venv",
    "__pycache__",
    "Library",
    "Logs",
    "build",
    "build_webGL",
}


def should_skip(target: str) -> bool:
    return (
        not target
        or target.startswith("#")
        or "://" in target
        or target.startswith("mailto:")
    )


def main() -> int:
    errors = []

    for md_file in ROOT.rglob("*.md"):
        if any(part in SKIP_PARTS for part in md_file.parts):
            continue
        rel_path = md_file.relative_to(ROOT)
        lines = md_file.read_text(encoding="utf-8").splitlines()
        for line_number, line in enumerate(lines, start=1):
            for match in MARKDOWN_LINK.finditer(line):
                target = match.group(1).strip()
                if should_skip(target):
                    continue

                clean_target = unquote(target.split("#", 1)[0])
                if clean_target.startswith("/"):
                    candidate = Path(clean_target)
                else:
                    candidate = (md_file.parent / clean_target).resolve()

                if not candidate.exists():
                    errors.append(f"{rel_path}:{line_number} -> missing target: {target}")

    if errors:
        print("\n".join(errors))
        return 1

    print("Markdown link check passed.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
