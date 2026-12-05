// rea decompile_all
// name: FUN_180016100
// address: 0x180016100
// body: available
// range: 0x180016100-0x180016276 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180016100(longlong param_1,longlong param_2,undefined8 *param_3)

{
  size_t _Size;
  longlong lVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  void *_Src;
  ulonglong uVar4;
  longlong local_98;
  longlong local_90;
  tm local_88;
  tm local_60;
  
  lVar1 = *(longlong *)(param_2 + 0x18) +
          SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(*(longlong *)(param_2 + 0x18)),8);
  lVar1 = (lVar1 >> 0x17) - (lVar1 >> 0x3f);
  if (lVar1 != *(longlong *)(param_1 + 0x70)) {
    if (*(int *)(param_1 + 0x48) == 0) {
      local_90 = lVar1;
      _localtime64_s(&local_88,&local_90);
    }
    else {
      local_98 = lVar1;
      _gmtime64_s(&local_60,&local_98);
      local_88.tm_sec = local_60.tm_sec;
      local_88.tm_min = local_60.tm_min;
      local_88.tm_hour = local_60.tm_hour;
      local_88.tm_mday = local_60.tm_mday;
      local_88.tm_mon = local_60.tm_mon;
      local_88.tm_year = local_60.tm_year;
      local_88.tm_wday = local_60.tm_wday;
      local_88.tm_yday = local_60.tm_yday;
      local_88.tm_isdst = local_60.tm_isdst;
    }
    *(int *)(param_1 + 0x4c) = local_88.tm_sec;
    *(int *)(param_1 + 0x50) = local_88.tm_min;
    *(int *)(param_1 + 0x54) = local_88.tm_hour;
    *(int *)(param_1 + 0x58) = local_88.tm_mday;
    *(int *)(param_1 + 0x5c) = local_88.tm_mon;
    *(int *)(param_1 + 0x60) = local_88.tm_year;
    *(int *)(param_1 + 100) = local_88.tm_wday;
    *(int *)(param_1 + 0x68) = local_88.tm_yday;
    *(int *)(param_1 + 0x6c) = local_88.tm_isdst;
    *(longlong *)(param_1 + 0x70) = lVar1;
  }
  puVar2 = *(undefined8 **)(param_1 + 0x78);
  uVar3 = 0;
  uVar4 = (ulonglong)((longlong)*(undefined8 **)(param_1 + 0x80) + (7 - (longlong)puVar2)) >> 3;
  if (*(undefined8 **)(param_1 + 0x80) < puVar2) {
    uVar4 = uVar3;
  }
  if (uVar4 != 0) {
    do {
      (**(code **)(*(longlong *)*puVar2 + 8))((longlong *)*puVar2,param_2,param_1 + 0x4c,param_3);
      uVar3 = uVar3 + 1;
      puVar2 = puVar2 + 1;
    } while (uVar3 != uVar4);
  }
  if (*(ulonglong *)(param_1 + 0x40) < 0x10) {
    _Src = (void *)(param_1 + 0x28);
  }
  else {
    _Src = *(void **)(param_1 + 0x28);
  }
  _Size = *(size_t *)(param_1 + 0x38);
  if (_Src != (void *)0x0) {
    uVar4 = param_3[2] + _Size;
    if ((ulonglong)param_3[3] < uVar4) {
      (**(code **)*param_3)(param_3,uVar4);
    }
    memmove((void *)(param_3[1] + param_3[2]),_Src,_Size);
    param_3[2] = uVar4;
  }
  return;
}

