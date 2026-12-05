"""Upload na YouTube (Data API v3). Podrazumijevano privatno, da prije objave možeš pregledati klip."""
from __future__ import annotations

from pathlib import Path

SCOPES = ["https://www.googleapis.com/auth/youtube.upload"]


def build_body(title: str, description: str, hashtags: list[str], language: str, privacy: str = "private") -> dict:
    tags = " ".join(f"#{t}" for t in dict.fromkeys(["Shorts", *hashtags]))
    return {
        "snippet": {
            "title": title[:100],
            "description": f"{description}\n\n{tags}"[:5000],
            "tags": [t for t in hashtags][:15],
            "categoryId": "28",  # Nauka i tehnologija
            "defaultAudioLanguage": language,
            "defaultLanguage": language,
        },
        "status": {"privacyStatus": privacy, "selfDeclaredMadeForKids": False},
    }


def _service(client_secret: Path, token: Path):  # pragma: no cover - mrežni poziv
    from google.auth.transport.requests import Request
    from google.oauth2.credentials import Credentials
    from google_auth_oauthlib.flow import InstalledAppFlow
    from googleapiclient.discovery import build

    creds = Credentials.from_authorized_user_file(str(token), SCOPES) if token.exists() else None
    if not creds or not creds.valid:
        if creds and creds.expired and creds.refresh_token:
            creds.refresh(Request())
        else:
            creds = InstalledAppFlow.from_client_secrets_file(str(client_secret), SCOPES).run_local_server(port=0)
        token.write_text(creds.to_json())
    return build("youtube", "v3", credentials=creds)


def upload_video(video: Path, body: dict, client_secret: Path, token: Path, thumbnail: Path | None = None) -> str:  # pragma: no cover
    from googleapiclient.http import MediaFileUpload

    service = _service(client_secret, token)
    request = service.videos().insert(
        part="snippet,status", body=body, media_body=MediaFileUpload(str(video), chunksize=-1, resumable=True)
    )
    response = None
    while response is None:
        _, response = request.next_chunk()
    if thumbnail is not None and thumbnail.exists():
        try:  # Shorts i neprovjereni kanali ponekad ne dozvoljavaju sopstveni thumbnail; video je već poslat
            service.thumbnails().set(videoId=response["id"], media_body=MediaFileUpload(str(thumbnail))).execute()
        except Exception as exc:
            print(f"Upozorenje: thumbnail nije postavljen ({exc}).")
    return response["id"]
