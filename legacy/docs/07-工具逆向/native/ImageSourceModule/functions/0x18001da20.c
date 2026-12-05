// rea decompile_all
// name: CMyAlgorithmManager::SetImageOutputMono8
// address: 0x18001da20
// body: available
// range: 0x18001da20-0x18001dd14 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: int __cdecl CMyAlgorithmManager::SetImageOutputMono8(void * __ptr64,struct
   CAMERA_IMAGE_DATA * __ptr64) __ptr64 */

int __thiscall
CMyAlgorithmManager::SetImageOutputMono8
          (CMyAlgorithmManager *this,void *param_1,CAMERA_IMAGE_DATA *param_2)

{
  double dVar1;
  double dVar2;
  double dVar3;
  double dVar4;
  double dVar5;
  char cVar6;
  int iVar7;
  undefined4 uVar8;
  undefined8 *puVar9;
  undefined1 auStack_1a8 [32];
  char *local_188;
  undefined4 local_180;
  double local_178;
  double local_170;
  double local_168;
  double local_160;
  double local_158;
  LARGE_INTEGER local_148;
  LARGE_INTEGER local_140;
  undefined8 local_138;
  undefined8 local_128;
  undefined4 local_120;
  ulonglong local_98;
  
                    /* 0x1da20  40
                       ?SetImageOutputMono8@CMyAlgorithmManager@@QEAAHPEAXPEAUCAMERA_IMAGE_DATA@@@Z
                        */
  local_138 = 0xfffffffffffffffe;
  local_98 = DAT_18003c000 ^ (ulonglong)auStack_1a8;
  QueryPerformanceCounter(&local_140);
  QueryPerformanceFrequency(&local_148);
  dVar1 = ((double)local_140.QuadPart / (double)local_148.QuadPart) * 1000.0;
  uVar8 = 0x1080001;
  if ((*(int *)(param_2 + 8) != 0x1080001) && (uVar8 = 0, *(int *)(param_2 + 8) == 0x2180014)) {
    uVar8 = 0x2180014;
  }
  QueryPerformanceCounter(&local_148);
  QueryPerformanceFrequency(&local_140);
  dVar2 = ((double)local_148.QuadPart / (double)local_140.QuadPart) * 1000.0;
  VM_M_SetInt(param_1,"WidthMono8",0,*(undefined4 *)param_2);
  VM_M_SetInt(param_1,"HeightMono8",0,*(undefined4 *)(param_2 + 4));
  VM_M_SetInt(param_1,"PixelFormatMono8",0,uVar8);
  QueryPerformanceCounter(&local_148);
  QueryPerformanceFrequency(&local_140);
  dVar3 = ((double)local_148.QuadPart / (double)local_140.QuadPart) * 1000.0;
  memset(&local_128,0,0x90);
  local_128 = *(undefined8 *)(param_2 + 0x18);
  local_120 = *(undefined4 *)(param_2 + 0xc);
  QueryPerformanceCounter(&local_148);
  QueryPerformanceFrequency(&local_140);
  dVar4 = ((double)local_148.QuadPart / (double)local_140.QuadPart) * 1000.0;
  local_188 = *(char **)(param_2 + 0x28);
  iVar7 = VM_M_SetImageEx(param_1,"ImageMono8",0,&local_128);
  QueryPerformanceCounter(&local_148);
  QueryPerformanceFrequency(&local_140);
  dVar5 = ((double)local_148.QuadPart / (double)local_140.QuadPart) * 1000.0;
  cVar6 = HSlog_ShouldLog(1);
  if (cVar6 != '\0') {
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    puVar9 = &DAT_18003cee0;
    if (0xf < DAT_18003cef8) {
      puVar9 = DAT_18003cee0;
    }
    local_158 = dVar5 - dVar4;
    local_160 = dVar4 - dVar3;
    local_168 = dVar3 - dVar2;
    local_170 = dVar2 - dVar1;
    local_178 = dVar5 - dVar1;
    local_180 = 0x1416;
    local_188 = "CMyAlgorithmManager::SetImageOutputMono8";
    HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] [hftest] SetImageOutputMono8 %f,%f,%f,%f,%f",puVar9,
                   *(undefined4 *)(this + 0x24938));
  }
  return iVar7;
}

