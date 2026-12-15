# C# 굿즈샵 키오스크

상품을 고르고 피팅룸·장바구니·배송 정보·결제 화면으로 이동하는 Windows 데스크톱 키오스크입니다.

| 구분 | 내용 |
| --- | --- |
| 개발 | 김상원 개인 프로젝트 |
| 기간 | 2026.07.30 ~ 07.31 |
| 기술 | C#, .NET 6, Windows Forms, Windows Media Player COM |
| 시연 | [시연영상 보기](https://github.com/jinkyu1452-cmd/csharp-goods-kiosk/releases/download/demo-v1/demo.mp4) |

## 시연영상

[![키오스크 실제 시연 미리보기](docs/demo-preview.png)](https://github.com/jinkyu1452-cmd/csharp-goods-kiosk/releases/download/demo-v1/demo.mp4)

**1분 46초 · 1920×1080 · 30fps · 무음/기능 설명 자막**

실제 프로그램을 실행해 인트로, 피팅룸, 상품 옵션, 굿즈·피규어, 장바구니, 가상 배송 정보, 모의 결제, 주문내역을 녹화했습니다. 대기 구간을 줄여 편집했으며 실제 결제 사업자와 연결하지 않습니다. [영상 구성·확인 범위](docs/demo.md)를 확인할 수 있습니다.

## 내가 구현한 부분

개인 프로젝트로 상품 탐색부터 주문까지의 화면과 동작 흐름을 구현했습니다.

| 기능 | 담당 구현 및 코드 |
| --- | --- |
| 메인 상점 | 상품 분류·목록과 구매 흐름 연결 — [Form_MainShop.cs](first_project_g/Form_MainShop.cs) |
| 피팅룸 | 의류 선택과 착장 미리보기 — [Form_FittingRoom.cs](first_project_g/Form_FittingRoom.cs) |
| 상품 상세 | 상품 상세 확인과 구매 선택 — [Form_ProductDetail.cs](first_project_g/Form_ProductDetail.cs) |
| 주문·배송 | 주문 확인·배송 정보 입력 — [주문](first_project_g/Form_OrderDetail.cs), [배송](first_project_g/Form_ShippingInfo.cs) |
| 결제 화면 | 결제 수단 선택과 완료 상태 처리 — [Form_Checkout.cs](first_project_g/Form_Checkout.cs) |
| 인트로 | 영상 재생 화면에서 상점 진입 — [Form_Intro.cs](first_project_g/Form_Intro.cs) |

결제는 교육용 UI 시뮬레이션이며 실제 카드사·간편결제 서비스와 연결하지 않습니다.

## 실행 방법

1. Windows에서 Visual Studio의 .NET 데스크톱 개발 환경과 .NET 6 SDK를 준비합니다.
2. [first_project_g.sln](first_project_g.sln)을 엽니다.
3. Windows Media Player COM 참조(`WMPLib`, `AxWMPLib`)를 확인하고 빌드합니다. SDK 방식의 명령줄 빌드에서는 COM 참조가 지원되지 않을 수 있습니다.
4. 프로젝트를 실행합니다. `Images` 리소스가 출력 폴더로 복사되도록 공개본의 프로젝트 파일을 보완했습니다.

## 자료와 확인 범위

- ZIP의 `lost intro.mp4`·`lost add.mp4`는 앱 내부 재생용 리소스로, 시연영상으로 표시하지 않았습니다.
- Visual Studio MSBuild로 Release 빌드를 확인했습니다. 기존 .NET 6 지원 종료·COM·nullable 관련 경고는 남아 있으며, 실제 GUI에서 피팅·상품 담기·가상 배송 정보·모의 결제·주문내역 경로를 확인하고 시연영상으로 기록했습니다.
- 상용 게임을 소재로 한 교육용 개인 프로젝트이며, 이미지·영상의 권리는 원저작자에게 있습니다.

## 다른 프로젝트

[AI 이미지 편집 프로그램](https://github.com/jinkyu1452-cmd/ai-image-editor) · [PIRATE DEFENSE — 실시간 협동 디펜스](https://github.com/jinkyu1452-cmd/pirate-defense) · [원격근무 업무처리 시스템](https://github.com/jinkyu1452-cmd/remote-work-management) · [라즈베리파이 무인 주차 정산·차단기 제어](https://github.com/jinkyu1452-cmd/raspberrypi-parking-system) · [웨이퍼 모형 검사·분류 자동화 라인](https://github.com/jinkyu1452-cmd/wafer-inspection-automation)

[소스·기여 안내](SOURCE_NOTICE.md)

