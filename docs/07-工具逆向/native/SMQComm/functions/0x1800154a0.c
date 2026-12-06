// rea decompile_all
// name: FUN_1800154a0
// address: 0x1800154a0
// body: available
// range: 0x1800154a0-0x1800156a7 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800154a0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 *param_4)

{
  char *_Src;
  size_t _Size;
  ulonglong uVar1;
  ulonglong uVar2;
  size_t _Size_00;
  char *pcVar3;
  ulonglong _Size_01;
  undefined1 auStack_88 [32];
  undefined8 local_68;
  ulonglong *local_60;
  undefined8 *local_58;
  size_t local_50;
  char *local_48;
  undefined8 local_40;
  ulonglong local_38;
  
  local_68 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_88;
  if (*(int *)(param_2 + 0x40) != 0) {
    uVar1 = 0;
    _Size_00 = 0;
    if (**(char **)(param_2 + 0x48) != '\0') {
      uVar1 = 0xffffffffffffffff;
      do {
        uVar1 = uVar1 + 1;
      } while ((*(char **)(param_2 + 0x48))[uVar1] != '\0');
    }
    local_60 = (ulonglong *)(param_1 + 8);
    local_48 = 
    "                                                                                                                                "
    ;
    local_40 = 0x80;
    local_58 = param_4;
    if (uVar1 < *local_60) {
      uVar1 = *local_60 - uVar1;
      local_50 = uVar1;
      if (*(int *)(param_1 + 0x10) == 0) {
        uVar2 = param_4[2] + uVar1;
        if ((ulonglong)param_4[3] < uVar2) {
          (**(code **)*param_4)(param_4,uVar2);
        }
        memmove((void *)(param_4[1] + param_4[2]),
                "                                                                                                                                "
                ,uVar1);
        param_4[2] = uVar2;
        local_50 = 0;
      }
      else if (*(int *)(param_1 + 0x10) == 2) {
        _Size_01 = uVar1 >> 1;
        uVar2 = param_4[2] + _Size_01;
        if ((ulonglong)param_4[3] < uVar2) {
          (**(code **)*param_4)(param_4,uVar2);
        }
        memmove((void *)(param_4[1] + param_4[2]),
                "                                                                                                                                "
                ,_Size_01);
        param_4[2] = uVar2;
        local_50 = ((uint)uVar1 & 1) + _Size_01;
      }
    }
    else {
      local_50 = 0;
    }
    _Size = local_50;
    _Src = *(char **)(param_2 + 0x48);
    if (*_Src != '\0') {
      _Size_00 = 0xffffffffffffffff;
      do {
        _Size_00 = _Size_00 + 1;
      } while (_Src[_Size_00] != '\0');
    }
    pcVar3 = _Src + (param_4[2] - (longlong)_Src) + _Size_00;
    if ((char *)param_4[3] < pcVar3) {
      (**(code **)*param_4)(param_4,pcVar3);
    }
    memmove((void *)(param_4[1] + param_4[2]),_Src,_Size_00);
    param_4[2] = pcVar3;
    if (_Size != 0) {
      pcVar3 = pcVar3 + _Size;
      if ((char *)param_4[3] < pcVar3) {
        (**(code **)*param_4)(param_4,pcVar3);
      }
      memmove((void *)(param_4[1] + param_4[2]),
              "                                                                                                                                "
              ,_Size);
      param_4[2] = pcVar3;
    }
  }
  return;
}

