// rea decompile_all
// name: CMyAlgorithmManager::ConvertRgbToMono8
// address: 0x18001dd20
// body: available
// range: 0x18001dd20-0x18001e2e9 inclusive
// range: 0x18001e2fa-0x18001e4b6 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: int __cdecl CMyAlgorithmManager::ConvertRgbToMono8(struct CAMERA_IMAGE_DATA *
   __ptr64,struct CAMERA_IMAGE_DATA * __ptr64) __ptr64 */

int __thiscall
CMyAlgorithmManager::ConvertRgbToMono8
          (CMyAlgorithmManager *this,CAMERA_IMAGE_DATA *param_1,CAMERA_IMAGE_DATA *param_2)

{
  int iVar1;
  double dVar2;
  char cVar3;
  undefined4 uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined1 auStack_318 [32];
  longlong *local_2f8;
  undefined4 local_2f0;
  double local_2e8;
  double local_2e0;
  double local_2d8;
  double local_2d0;
  double local_2c8;
  double local_2c0;
  double local_2b8;
  double local_2b0;
  double local_2a8;
  double local_2a0;
  LARGE_INTEGER local_298;
  LARGE_INTEGER local_290;
  CMyAlgorithmManager *local_288;
  LARGE_INTEGER local_280 [3];
  double local_268;
  double local_260;
  double local_258;
  double local_250;
  double local_248;
  double local_240;
  double local_238;
  double local_230;
  double local_228;
  undefined8 local_1e8;
  longlong local_1d8;
  undefined8 uStack_1d0;
  undefined8 local_1c8;
  undefined8 uStack_1c0;
  undefined8 local_1b8;
  longlong lStack_1b0;
  undefined8 local_1a8;
  undefined8 uStack_1a0;
  undefined8 local_198;
  undefined8 uStack_190;
  longlong local_188;
  undefined8 uStack_180;
  undefined8 local_178;
  undefined8 uStack_170;
  undefined8 local_168;
  undefined8 uStack_160;
  undefined8 local_158;
  undefined8 uStack_150;
  undefined4 local_148;
  undefined4 uStack_144;
  undefined4 uStack_140;
  undefined4 uStack_13c;
  undefined4 local_138;
  undefined4 uStack_134;
  undefined4 uStack_130;
  undefined4 uStack_12c;
  longlong local_128;
  int iStack_120;
  int iStack_11c;
  int local_118;
  undefined4 uStack_114;
  undefined8 uStack_110;
  undefined8 local_108;
  longlong lStack_100;
  int local_f8;
  int iStack_f4;
  undefined8 uStack_f0;
  undefined8 local_e8;
  undefined8 uStack_e0;
  longlong local_d8;
  int iStack_d0;
  int iStack_cc;
  undefined8 local_c8;
  undefined8 uStack_c0;
  undefined8 local_b8;
  undefined8 uStack_b0;
  undefined8 local_a8;
  undefined8 uStack_a0;
  undefined4 local_98;
  undefined4 uStack_94;
  undefined4 uStack_90;
  undefined4 uStack_8c;
  undefined4 local_88;
  undefined4 uStack_84;
  undefined4 uStack_80;
  undefined4 uStack_7c;
  ulonglong local_78;
  
                    /* 0x1dd20  14
                       ?ConvertRgbToMono8@CMyAlgorithmManager@@QEAAHPEAUCAMERA_IMAGE_DATA@@0@Z */
  local_1e8 = 0xfffffffffffffffe;
  local_78 = DAT_18003c000 ^ (ulonglong)auStack_318;
  local_288 = this;
  memset(&local_260,0,0x70);
  QueryPerformanceCounter(local_280);
  QueryPerformanceFrequency(&local_298);
  local_268 = ((double)CONCAT44(local_280[0].s.HighPart,local_280[0].s.LowPart) /
              (double)local_298.QuadPart) * 1000.0;
  local_280[0].s.LowPart = 0;
  if (*(int *)(param_1 + 8) == 0x2180014) {
    memset(&local_128,0,0xb0);
    local_128 = *(longlong *)(param_1 + 0x18);
    iStack_120 = *(int *)param_1 * *(int *)(param_1 + 4) * 3;
    local_118 = *(int *)param_1 * 3;
    iStack_11c = iStack_120;
    QueryPerformanceCounter(&local_298);
    QueryPerformanceFrequency(&local_290);
    local_260 = ((double)local_298.QuadPart / (double)local_290.QuadPart) * 1000.0;
    uStack_1d0 = CONCAT44(iStack_11c,iStack_120);
    local_1d8 = local_128;
    local_1c8 = CONCAT44(uStack_114,local_118);
    uStack_1c0 = uStack_110;
    local_1b8 = local_108;
    lStack_1b0 = lStack_100;
    local_1a8 = CONCAT44(iStack_f4,local_f8);
    uStack_1a0 = uStack_f0;
    local_198 = local_e8;
    uStack_190 = uStack_e0;
    uStack_180 = CONCAT44(iStack_cc,iStack_d0);
    local_188 = local_d8;
    local_178 = local_c8;
    uStack_170 = uStack_c0;
    local_168 = local_b8;
    uStack_160 = uStack_b0;
    local_158 = local_a8;
    uStack_150 = uStack_a0;
    local_148 = local_98;
    uStack_144 = uStack_94;
    uStack_140 = uStack_90;
    uStack_13c = uStack_8c;
    local_138 = local_88;
    uStack_134 = uStack_84;
    uStack_130 = uStack_80;
    uStack_12c = uStack_7c;
    local_2f8 = &local_1d8;
    (**(code **)(**(longlong **)(this + 0x25ab0) + 0x40))
              (*(longlong **)(this + 0x25ab0),*(undefined4 *)param_1,*(undefined4 *)(param_1 + 4),
               0xc9);
    QueryPerformanceCounter(&local_290);
    QueryPerformanceFrequency(&local_298);
    local_258 = ((double)local_290.QuadPart / (double)local_298.QuadPart) * 1000.0;
    (**(code **)(**(longlong **)(this + 0x25ab0) + 0x78))(*(longlong **)(this + 0x25ab0),1);
    QueryPerformanceCounter(&local_290);
    QueryPerformanceFrequency(&local_298);
    local_250 = ((double)local_290.QuadPart / (double)local_298.QuadPart) * 1000.0;
  }
  else if (*(int *)(param_1 + 8) == 0x2180021) {
    QueryPerformanceCounter(&local_290);
    QueryPerformanceFrequency(&local_298);
    local_248 = ((double)local_290.QuadPart / (double)local_298.QuadPart) * 1000.0;
    memset(&local_128,0,0xb0);
    iVar1 = *(int *)(param_1 + 0x20);
    local_128 = *(longlong *)(param_1 + 0x18);
    iStack_120 = iVar1 / 3;
    lStack_100 = (iVar1 / 3 + (iVar1 >> 0x1f) +
                 (int)(((longlong)iVar1 / 3 + ((longlong)iVar1 >> 0x3f) & 0xffffffffU) >> 0x1f)) +
                 local_128;
    iVar1 = iVar1 * 2;
    local_d8 = ((int)(((longlong)iVar1 / 3 + ((longlong)iVar1 >> 0x3f) & 0xffffffffU) >> 0x1f) +
               iVar1 / 3 + (iVar1 >> 0x1f)) + local_128;
    iStack_11c = iStack_120;
    local_f8 = iStack_120;
    iStack_f4 = iStack_120;
    iStack_d0 = iStack_120;
    iStack_cc = iStack_120;
    QueryPerformanceCounter(&local_290);
    QueryPerformanceFrequency(&local_298);
    local_240 = ((double)local_290.QuadPart / (double)local_298.QuadPart) * 1000.0;
    uStack_1d0 = CONCAT44(iStack_11c,iStack_120);
    local_1d8 = local_128;
    local_1c8 = CONCAT44(uStack_114,local_118);
    uStack_1c0 = uStack_110;
    local_1b8 = local_108;
    lStack_1b0 = lStack_100;
    local_1a8 = CONCAT44(iStack_f4,local_f8);
    uStack_1a0 = uStack_f0;
    local_198 = local_e8;
    uStack_190 = uStack_e0;
    uStack_180 = CONCAT44(iStack_cc,iStack_d0);
    local_188 = local_d8;
    local_178 = local_c8;
    uStack_170 = uStack_c0;
    local_168 = local_b8;
    uStack_160 = uStack_b0;
    local_158 = local_a8;
    uStack_150 = uStack_a0;
    local_148 = local_98;
    uStack_144 = uStack_94;
    uStack_140 = uStack_90;
    uStack_13c = uStack_8c;
    local_138 = local_88;
    uStack_134 = uStack_84;
    uStack_130 = uStack_80;
    uStack_12c = uStack_7c;
    local_2f8 = &local_1d8;
    (**(code **)(**(longlong **)(this + 0x25ab0) + 0x40))
              (*(longlong **)(this + 0x25ab0),*(undefined4 *)param_1,*(undefined4 *)(param_1 + 4),
               200);
    QueryPerformanceCounter(&local_290);
    QueryPerformanceFrequency(&local_298);
    local_238 = ((double)local_290.QuadPart / (double)local_298.QuadPart) * 1000.0;
    (**(code **)(**(longlong **)(this + 0x25ab0) + 0x78))(*(longlong **)(this + 0x25ab0),1);
    QueryPerformanceCounter(&local_290);
    QueryPerformanceFrequency(&local_298);
    local_230 = ((double)local_290.QuadPart / (double)local_298.QuadPart) * 1000.0;
  }
  QueryPerformanceCounter(&local_290);
  QueryPerformanceFrequency(&local_298);
  local_228 = ((double)local_290.QuadPart / (double)local_298.QuadPart) * 1000.0;
  *(undefined4 *)(param_2 + 8) = 0x1080001;
  puVar5 = (undefined8 *)
           (**(code **)(**(longlong **)(this + 0x25ab0) + 0x30))(*(longlong **)(this + 0x25ab0),0);
  *(undefined8 *)(param_2 + 0x18) = *puVar5;
  lVar6 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x30))(*(longlong **)(this + 0x25ab0),0);
  *(undefined4 *)(param_2 + 0xc) = *(undefined4 *)(lVar6 + 0xc);
  uVar4 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x10))();
  *(undefined4 *)param_2 = uVar4;
  uVar4 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0x18))();
  *(undefined4 *)(param_2 + 4) = uVar4;
  uVar7 = (**(code **)(**(longlong **)(this + 0x25ab0) + 0xb8))
                    (*(longlong **)(this + 0x25ab0),"SharedMemName");
  *(undefined8 *)(param_2 + 0x28) = uVar7;
  QueryPerformanceCounter(&local_290);
  QueryPerformanceFrequency(&local_298);
  dVar2 = ((double)local_290.QuadPart / (double)local_298.QuadPart) * 1000.0;
  cVar3 = HSlog_ShouldLog(1);
  if (cVar3 != '\0') {
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    puVar5 = &DAT_18003cee0;
    if (0xf < DAT_18003cef8) {
      puVar5 = DAT_18003cee0;
    }
    local_2a0 = dVar2 - local_228;
    local_2a8 = local_228 - local_230;
    local_2b0 = local_230 - local_238;
    local_2b8 = local_238 - local_240;
    local_2c0 = local_240 - local_248;
    local_2c8 = local_248 - local_250;
    local_2d0 = local_250 - local_258;
    local_2d8 = local_258 - local_260;
    local_2e0 = local_260 - local_268;
    local_2e8 = dVar2 - local_268;
    local_2f0 = 0x1462;
    local_2f8 = (longlong *)0x180031018;
    HSlog_LogPrint(1,
                   "[%s] [ModuId:%d] [%s@%d] [hftest] ConvertRgbToMono8 %f,%f,%f,%f,%f,%f,%f,%f,%f,%f"
                   ,puVar5,*(undefined4 *)(this + 0x24938));
  }
  return local_280[0].s.LowPart;
}

