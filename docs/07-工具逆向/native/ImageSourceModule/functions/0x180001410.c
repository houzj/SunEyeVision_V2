// rea decompile_all
// name: FUN_180001410
// address: 0x180001410
// body: available
// range: 0x180001410-0x180001672 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong * FUN_180001410(ulonglong *param_1)

{
  ulonglong uVar1;
  ulonglong *puVar2;
  undefined1 auStack_278 [32];
  HMODULE local_258;
  void *local_250 [3];
  ulonglong local_238;
  WCHAR local_228;
  undefined1 local_226 [526];
  ulonglong local_18;
  
  local_18 = DAT_18003c000 ^ (ulonglong)auStack_278;
  uVar1 = 0;
  param_1[2] = 0;
  puVar2 = param_1;
  if (7 < param_1[3]) {
    puVar2 = (ulonglong *)*param_1;
  }
  *(undefined2 *)puVar2 = 0;
  local_228 = L'\0';
  memset(local_226,0,0x206);
  local_258 = (HMODULE)0x0;
  GetModuleHandleExW(6,(LPCWSTR)FUN_180001410,&local_258);
  GetModuleFileNameW(local_258,&local_228,0x104);
  if (local_228 != L'\0') {
    uVar1 = 0xffffffffffffffff;
    do {
      uVar1 = uVar1 + 1;
    } while (*(short *)(local_226 + uVar1 * 2 + -2) != 0);
  }
  FUN_180002350(param_1,&local_228,uVar1);
  uVar1 = FUN_180002060(param_1,(ushort *)&DAT_18002d840,uVar1,1);
  if (uVar1 != 0xffffffffffffffff) {
    uVar1 = uVar1 + 1;
    puVar2 = (ulonglong *)
             FUN_180001c30((longlong *)param_1,(longlong *)local_250,uVar1,0xffffffffffffffff);
    if (param_1 != puVar2) {
      if (7 < param_1[3]) {
        operator_delete((void *)*param_1);
      }
      param_1[3] = 7;
      param_1[2] = 0;
      *(undefined2 *)param_1 = 0;
      if (puVar2[3] < 8) {
        uVar1 = 0;
        if (puVar2[2] + 1 != 0) {
          uVar1 = (puVar2[2] + 1) * 2;
          memmove(param_1,puVar2,uVar1);
        }
      }
      else {
        *param_1 = *puVar2;
        *puVar2 = 0;
      }
      param_1[2] = puVar2[2];
      param_1[3] = puVar2[3];
      puVar2[3] = 7;
      puVar2[2] = 0;
      *(undefined2 *)puVar2 = 0;
    }
    if (7 < local_238) {
      operator_delete(local_250[0]);
    }
    uVar1 = FUN_180002060(param_1,(ushort *)&DAT_18002d844,uVar1,1);
    if (uVar1 != 0xffffffffffffffff) {
      puVar2 = (ulonglong *)FUN_180001c30((longlong *)param_1,(longlong *)local_250,0,uVar1);
      if (param_1 != puVar2) {
        if (7 < param_1[3]) {
          operator_delete((void *)*param_1);
        }
        param_1[3] = 7;
        param_1[2] = 0;
        *(undefined2 *)param_1 = 0;
        if (puVar2[3] < 8) {
          if (puVar2[2] + 1 != 0) {
            memmove(param_1,puVar2,(puVar2[2] + 1) * 2);
          }
        }
        else {
          *param_1 = *puVar2;
          *puVar2 = 0;
        }
        param_1[2] = puVar2[2];
        param_1[3] = puVar2[3];
        puVar2[3] = 7;
        puVar2[2] = 0;
        *(undefined2 *)puVar2 = 0;
      }
      if (7 < local_238) {
        operator_delete(local_250[0]);
      }
    }
  }
  if (7 < param_1[3]) {
    param_1 = (ulonglong *)*param_1;
  }
  return param_1;
}

