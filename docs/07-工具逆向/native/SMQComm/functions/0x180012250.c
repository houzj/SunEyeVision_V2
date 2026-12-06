// rea decompile_all
// name: FUN_180012250
// address: 0x180012250
// body: available
// range: 0x180012250-0x1800125b8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180012250(longlong param_1,undefined8 param_2,undefined4 *param_3,undefined8 *param_4)

{
  char *pcVar1;
  size_t _Size;
  size_t _Size_00;
  uint uVar2;
  ulonglong uVar3;
  size_t _Size_01;
  ulonglong uVar4;
  char *pcVar5;
  undefined1 auStack_98 [32];
  undefined8 local_78;
  ulonglong *local_70;
  undefined8 *local_68;
  size_t local_60;
  char *local_58;
  undefined8 local_50;
  ulonglong local_48;
  
  local_78 = 0xfffffffffffffffe;
  local_48 = DAT_18005c000 ^ (ulonglong)auStack_98;
  local_70 = (ulonglong *)(param_1 + 8);
  local_58 = 
  "                                                                                                                                "
  ;
  local_50 = 0x80;
  uVar4 = *local_70;
  _Size_01 = 0;
  local_68 = param_4;
  if (uVar4 < 0x19) {
    local_60 = 0;
  }
  else {
    local_60 = uVar4 - 0x18;
    if (*(int *)(param_1 + 0x10) == 0) {
      uVar3 = param_4[2] + (uVar4 - 0x18);
      if ((ulonglong)param_4[3] < uVar3) {
        (**(code **)*param_4)(param_4,uVar3);
      }
      memmove((void *)(param_4[1] + param_4[2]),
              "                                                                                                                                "
              ,uVar4 - 0x18);
      param_4[2] = uVar3;
      local_60 = 0;
    }
    else if (*(int *)(param_1 + 0x10) == 2) {
      uVar3 = local_60 >> 1;
      uVar2 = (uint)local_60;
      uVar4 = param_4[2] + uVar3;
      if ((ulonglong)param_4[3] < uVar4) {
        (**(code **)*param_4)(param_4,uVar4);
      }
      memmove((void *)(param_4[1] + param_4[2]),
              "                                                                                                                                "
              ,uVar3);
      param_4[2] = uVar4;
      local_60 = (uVar2 & 1) + uVar3;
    }
  }
  _Size = local_60;
  pcVar1 = (&PTR_DAT_18005c210)[(int)param_3[6]];
  _Size_00 = _Size_01;
  if (*pcVar1 != '\0') {
    _Size_00 = 0xffffffffffffffff;
    do {
      _Size_00 = _Size_00 + 1;
    } while (pcVar1[_Size_00] != '\0');
  }
  pcVar5 = pcVar1 + (param_4[2] - (longlong)pcVar1) + _Size_00;
  if ((char *)param_4[3] < pcVar5) {
    (**(code **)*param_4)(param_4,pcVar5);
  }
  memmove((void *)(param_4[1] + param_4[2]),pcVar1,_Size_00);
  param_4[2] = pcVar5;
  if ((char *)param_4[3] < pcVar5 + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  pcVar1 = (&PTR_DAT_1800456a0)[(int)param_3[4]];
  if (*pcVar1 != '\0') {
    _Size_01 = 0xffffffffffffffff;
    do {
      _Size_01 = _Size_01 + 1;
    } while (pcVar1[_Size_01] != '\0');
  }
  pcVar5 = pcVar1 + (param_4[2] - (longlong)pcVar1) + _Size_01;
  if ((char *)param_4[3] < pcVar5) {
    (**(code **)*param_4)(param_4,pcVar5);
  }
  memmove((void *)(param_4[1] + param_4[2]),pcVar1,_Size_01);
  param_4[2] = pcVar5;
  if ((char *)param_4[3] < pcVar5 + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  FUN_18001cb90(param_3[3],param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  FUN_18001cce0(param_3[2],param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x3a;
  param_4[2] = param_4[2] + 1;
  FUN_18001cce0(param_3[1],param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x3a;
  param_4[2] = param_4[2] + 1;
  FUN_18001cce0(*param_3,param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  FUN_18001cb90(param_3[5] + 0x76c,param_4);
  if (_Size != 0) {
    uVar4 = param_4[2] + _Size;
    if ((ulonglong)param_4[3] < uVar4) {
      (**(code **)*param_4)(param_4,uVar4);
    }
    memmove((void *)(param_4[2] + param_4[1]),
            "                                                                                                                                "
            ,_Size);
    param_4[2] = uVar4;
  }
  return;
}

