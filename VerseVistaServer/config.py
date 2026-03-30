import os


def get_vivo_credentials():
    return os.getenv("VIVO_APP_ID"), os.getenv("VIVO_APP_KEY")


def require_vivo_credentials():
    app_id, app_key = get_vivo_credentials()
    if app_id and app_key:
        return app_id, app_key

    raise RuntimeError(
        "Missing VIVO credentials. Set VIVO_APP_ID and VIVO_APP_KEY before calling external AI services."
    )
