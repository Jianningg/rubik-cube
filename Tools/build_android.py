"""在獨立的英數路徑建置 Android，避免 Unity 拒絕含中文的專案路徑。"""
import argparse
import fcntl
from pathlib import Path
import shutil
import subprocess
from tempfile import TemporaryDirectory

ROOT = Path(__file__).resolve().parents[1]
UNITY = Path("/Applications/Unity/Hub/Editor/2022.3.62f3/Unity.app/Contents/MacOS/Unity")
OUTPUT = ROOT / "Builds"
TARGETS = {"RubikCube": "BuildAndroid", "GoogleTest": "BuildGoogleTest"}


def build(stage, name):
    print(f"正在建置 {name}", flush=True)
    log = stage / f"{name}.log"
    result = subprocess.run([
        str(UNITY), "-batchmode", "-nographics", "-quit", "-projectPath", str(stage),
        "-buildTarget", "Android", "-executeMethod", "ProjectBuilder." + TARGETS[name],
        "-logFile", str(log)
    ])
    if log.exists():
        shutil.copyfile(log, OUTPUT / log.name)
    apk = stage / "Builds" / f"{name}.apk"
    if result.returncode or not apk.is_file():
        raise SystemExit(f"建置失敗，請查看 {OUTPUT / log.name}")
    shutil.copyfile(apk, OUTPUT / apk.name)
    print(OUTPUT / apk.name, flush=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("target", choices=[*TARGETS, "all"], default="RubikCube", nargs="?")
    args = parser.parse_args()
    OUTPUT.mkdir(exist_ok=True)
    # 同一專案若同時跑兩個 Unity，前一個退出會停止另一個的 Gradle。
    with (OUTPUT / "android.lock").open("a") as lock:
        fcntl.flock(lock, fcntl.LOCK_EX)
        build_targets(args.target)


def build_targets(target):
    with TemporaryDirectory(prefix="CubeLab-", dir="/private/tmp") as tmp:
        stage = Path(tmp)
        print(f"暫存建置目錄 {stage}", flush=True)
        for folder in ("Assets", "Packages", "ProjectSettings"):
            shutil.copytree(ROOT / folder, stage / folder)
        for name in TARGETS if target == "all" else [target]:
            build(stage, name)


if __name__ == "__main__":
    main()
