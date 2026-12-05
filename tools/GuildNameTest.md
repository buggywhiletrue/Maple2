# 길드명·계급명 테스트

## S4에서 빌드

GitHub 테스트 브랜치의 `tools/Stage-GuildNameTest.ps1`을 내려받아 PowerShell에서 실행합니다. `ExpectedCommit`에는 테스트 PR에 표시된 전체 커밋 SHA를 입력합니다. 스크립트는 `C:\MS2Private` 아래에 별도 체크아웃을 만들고 Release 빌드까지 수행합니다. 운영 서버 프로세스나 `.env`를 변경하지 않습니다.

```powershell
.\Stage-GuildNameTest.ps1 -ExpectedCommit '<테스트 커밋 SHA 40자리>'
```

## 테스트 서버 시작·재시작

운영 서버가 실행 중이면 별도 호스트나 VM에서 테스트합니다. Login gRPC와 Game의 일부 포트는 `.env`로 바꿀 수 없습니다. 별도 테스트 DB를 가리키는 `.env`를 테스트 체크아웃 루트에 둡니다. 각 프로젝트 폴더를 작업 디렉터리로 지정한 PowerShell 창에서 아래 순서로 시작합니다. World가 기동한 뒤 Login, Web, Game을 시작합니다. 테스트 환경에서 재시작으로 보존 여부를 확인할 때는 Game, Web, Login, World를 순서대로 `Ctrl+C`로 종료하고 다시 시작합니다. 채널이 여러 개면 테스트할 Game 채널도 같은 커밋으로 실행합니다.

| 순서 | 테스트 체크아웃 아래 작업 디렉터리 | 실행 명령 |
| --- | --- | --- |
| 1 | `Maple2.Server.World` | `dotnet run -c Release --no-build` |
| 2 | `Maple2.Server.Login` | `dotnet run -c Release --no-build` |
| 3 | `Maple2.Server.Web` | `dotnet run -c Release --no-build` |
| 4 | `Maple2.Server.Game` | `dotnet run -c Release --no-build` |

## 게임에서 확인할 내용

- v3.2.0으로 테스트 서버에 접속한 뒤 `TestGuild123`, `혁명부`, `혁명Guild123`을 각각 생성합니다. 캐릭터의 길드 가입 여부와 생성 조건을 확인하고, 이미 사용 중인 이름의 중복 차단과 테스트 금칙어를 확인합니다.
- `학생회장`, `학생부회장`, `매화의 가조`, `난초의 무조`, `국화의 극조`, `죽목의 미조`를 저장합니다. 권한만 변경하는 경우와 권한 없는 계정에서 수정을 시도하는 경우도 시험합니다.
- 길드 창을 다시 열고 다른 채널의 길드원에게 전파되는지, 재접속과 World 및 Game 재시작 뒤 이름·권한이 유지되는지 확인합니다. 코디 탭과 RGB 염색도 확인합니다.
- Game 콘솔의 `Received guild creation request` 및 `Received guild rank update` 줄을 비교합니다. 같은 조건에서 영문 시도 때 줄이 나오고 한글 시도 때 줄이 없다면 거부 지점은 해당 핸들러보다 앞입니다. 줄이 나오면 뒤따르는 `Rejected guild creation name` 또는 `World server rejected guild` 메시지로 검사 위치를 좁힙니다. 로그에는 제출한 이름 원문을 기록하지 않습니다.

## 운영 체크아웃 확인

아래 명령은 S4의 체크아웃과 실행 중인 프로세스 경로를 읽습니다. Git의 현재 커밋만으로 실행 중인 바이너리가 그 커밋에서 빌드됐는지 확인할 수 없으므로, 실행 경로와 빌드 시각도 대조합니다.

```powershell
git -C C:\MS2Private\Server log -1 --oneline
Get-CimInstance Win32_Process -Filter "Name = 'Maple2.Server.Game.exe' OR Name = 'Maple2.Server.World.exe'" |
    Select-Object ProcessId, ExecutablePath, CreationDate
```
