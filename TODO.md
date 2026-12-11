# TODO

## 프로젝트 세팅
- [ ] **Git LFS 설정** : 첫 이미지/사운드/폰트를 Assets에 넣기 *전에* 할 것
  - 소스트리 → 저장소 → Git LFS → 초기화
  - 추적 확장자: `*.png` `*.psd` `*.aseprite` `*.wav` `*.ogg` `*.mp3` `*.ttf` `*.otf` `*.fbx`
  - 생성된 `.gitattributes`를 먼저 커밋
  - 확인: `git lfs ls-files`
  - 새로운 종류의 파일(예: `.mp4`)이 생기면 커밋 전에 패턴 추가
