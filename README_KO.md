[AI 작업 가이드](AI_WORK_GUIDE.md) | [공통 개발 지침](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

# Resource Pod Generate

RimWorld 1.7 자원 낙하 포드의 생성 내용을 조정하는 모드입니다.

## 설정

- **총 시장 가치:** 포드 안에 생성할 자원의 총 시장가치 최소·최대. 기본값 10,000~1,000,000.
- **스택 수량:** 각 아이템 스택의 최소·최대 수량. 기본값 100~10,000이며 ThingDef의 스택 제한을 넘지 않습니다.
- **포드당 개별 항목 최대 개수:** 포드 안에 생성되는 별도 아이템 스택의 최대 개수입니다. 기본값 100입니다. 낙하 포드 사건 자체의 생성 개수가 아닙니다.

각 항목마다 새로운 자원 Def를 선택해 여러 종류의 자원이 한 포드 안에 들어갈 수 있습니다. 바닐라의 생성 후보 및 재료 선택 기능을 재사용합니다. 입력값은 유효한 범위로 보정되며 기본값 복원도 지원합니다.

## 구현 및 빌드

기존 방식처럼 IL 상수나 로컬 변수 번호를 수정하지 않고 바닐라 자원 포드 생성 메서드를 직접 대체합니다.

- RimWorld 1.7
- Harmony 3.0
- .NET SDK 10 이상

모드 루트의 `Build.bat`을 실행하세요. 빌드 결과는 `Assemblies/ResourcePodGenerateLillyPatch.dll`입니다.

## GitHub Actions 빌드

브랜치 push와 수동 실행을 지원합니다. Windows 러너와 .NET SDK 10을 사용하고 `RimWorldModBase/dll`의 세 참조 DLL로 빌드합니다. 변경된 DLL만 `Assemblies/ResourcePodGeneratePatch.dll`에 커밋하며, About 버전과 CHANGELOG도 같은 빌드 커밋에서 갱신합니다.
