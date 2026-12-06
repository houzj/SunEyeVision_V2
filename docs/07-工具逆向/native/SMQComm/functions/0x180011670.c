// rea decompile_all
// name: FUN_180011670
// address: 0x180011670
// body: available
// range: 0x180011670-0x180011896 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180011670(longlong param_1,longlong param_2,undefined8 param_3,undefined8 *param_4)

{
  int iVar1;
  size_t _Size;
  ulonglong *puVar2;
  char *pcVar3;
  longlong lVar4;
  size_t _Size_00;
  ulonglong uVar5;
  ulonglong _Size_01;
  undefined1 auStack_98 [32];
  char *local_78;
  size_t sStack_70;
  undefined8 local_68;
  ulonglong *local_60;
  undefined8 *local_58;
  ulonglong local_50;
  char *local_48;
  undefined8 local_40;
  ulonglong local_38;
  
  local_68 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_98;
  iVar1 = *(int *)(param_2 + 0x10);
  lVar4 = (longlong)iVar1 * 0x10;
  puVar2 = (ulonglong *)(param_1 + 8);
  if (*puVar2 == 0) {
    pcVar3 = (&PTR_s_trace_18005cb50)[(longlong)iVar1 * 2];
    _Size_00 = *(size_t *)(&DAT_18005cb58 + lVar4);
    if (pcVar3 == (char *)0x0) {
      return;
    }
    uVar5 = param_4[2] + _Size_00;
    local_78 = pcVar3;
    sStack_70 = _Size_00;
    if ((ulonglong)param_4[3] < uVar5) {
      (**(code **)*param_4)(param_4,uVar5);
    }
  }
  else {
    local_48 = 
    "                                                                                                                                "
    ;
    local_40 = 0x80;
    local_60 = puVar2;
    local_58 = param_4;
    if (*(ulonglong *)(&DAT_18005cb58 + lVar4) < *puVar2) {
      _Size_00 = *puVar2 - *(ulonglong *)(&DAT_18005cb58 + lVar4);
      local_50 = _Size_00;
      if (*(int *)(param_1 + 0x10) == 0) {
        uVar5 = _Size_00 + param_4[2];
        if ((ulonglong)param_4[3] < uVar5) {
          (**(code **)*param_4)(param_4,uVar5);
        }
        memmove((void *)(param_4[1] + param_4[2]),
                "                                                                                                                                "
                ,_Size_00);
        param_4[2] = uVar5;
        _Size_00 = 0;
      }
      else if (*(int *)(param_1 + 0x10) == 2) {
        _Size_01 = _Size_00 >> 1;
        uVar5 = param_4[2] + _Size_01;
        if ((ulonglong)param_4[3] < uVar5) {
          (**(code **)*param_4)(param_4,uVar5);
        }
        memmove((void *)(param_4[1] + param_4[2]),
                "                                                                                                                                "
                ,_Size_01);
        param_4[2] = uVar5;
        _Size_00 = ((uint)_Size_00 & 1) + _Size_01;
      }
    }
    else {
      _Size_00 = 0;
    }
    pcVar3 = (&PTR_s_trace_18005cb50)[(longlong)iVar1 * 2];
    _Size = *(size_t *)(&DAT_18005cb58 + lVar4);
    local_78 = pcVar3;
    sStack_70 = _Size;
    local_50 = _Size_00;
    if (pcVar3 != (char *)0x0) {
      uVar5 = param_4[2] + _Size;
      if ((ulonglong)param_4[3] < uVar5) {
        (**(code **)*param_4)(param_4,uVar5);
      }
      memmove((void *)(param_4[1] + param_4[2]),pcVar3,_Size);
      param_4[2] = uVar5;
    }
    if (_Size_00 == 0) {
      return;
    }
    uVar5 = _Size_00 + param_4[2];
    if ((ulonglong)param_4[3] < uVar5) {
      (**(code **)*param_4)(param_4,uVar5);
    }
    pcVar3 = 
    "                                                                                                                                "
    ;
  }
  memmove((void *)(param_4[1] + param_4[2]),pcVar3,_Size_00);
  param_4[2] = uVar5;
  return;
}

