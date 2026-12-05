// rea decompile_all
// name: FUN_18000a980
// address: 0x18000a980
// body: available
// range: 0x18000a980-0x18000aaf5 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000a980(longlong *param_1,uint *param_2,char *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  char *pcVar4;
  void *_Dst;
  ulonglong uVar5;
  size_t _Size;
  undefined1 auStack_58 [32];
  void *local_38;
  ulonglong local_30;
  
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_58;
  puVar2 = (undefined8 *)*param_1;
  lVar3 = puVar2[2];
  uVar5 = (ulonglong)(int)((*param_3 != '\0') + 3);
  if (uVar5 < *param_2) {
    _Size = *param_2 - uVar5;
    uVar5 = _Size + lVar3 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    _Dst = (void *)(lVar3 + puVar2[1]);
    puVar2[2] = uVar5;
    cVar1 = (char)param_2[1];
    local_38 = _Dst;
    if (param_2[2] == 2) {
      memset(_Dst,(int)cVar1,_Size);
      pcVar4 = (char *)((longlong)_Dst + _Size);
      if (*param_3 != '\0') {
        *pcVar4 = *param_3;
        pcVar4 = pcVar4 + 1;
      }
      memmove(pcVar4,*(void **)(param_3 + 8),3);
    }
    else {
      if (param_2[2] == 3) {
        uVar5 = _Size >> 1;
        memset(_Dst,(int)cVar1,uVar5);
        local_38 = (void *)((longlong)_Dst + uVar5);
        FUN_18000b6c0(param_3,&local_38);
        _Size = _Size - uVar5;
      }
      else {
        FUN_18000b6c0(param_3,&local_38);
      }
      memset(local_38,(int)cVar1,_Size);
    }
  }
  else {
    uVar5 = lVar3 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    pcVar4 = (char *)(lVar3 + puVar2[1]);
    if (*param_3 != '\0') {
      *pcVar4 = *param_3;
      pcVar4 = pcVar4 + 1;
    }
    memmove(pcVar4,*(void **)(param_3 + 8),3);
  }
  return;
}

