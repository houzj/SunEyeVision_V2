// rea decompile_all
// name: FUN_180029e20
// address: 0x180029e20
// body: available
// range: 0x180029e20-0x180029fde inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

uint FUN_180029e20(longlong param_1,undefined8 *param_2)

{
  LPCRITICAL_SECTION lpCriticalSection;
  LPCRITICAL_SECTION lpCriticalSection_00;
  byte bVar1;
  char cVar2;
  uint uVar3;
  undefined8 uVar4;
  undefined1 auStack_f8 [32];
  undefined8 local_d8;
  uint local_d0;
  undefined8 local_c8;
  undefined8 local_b8;
  uint local_a8 [2];
  undefined8 local_a0;
  undefined8 uStack_98;
  undefined8 local_90;
  undefined8 uStack_88;
  undefined8 local_80;
  undefined8 uStack_78;
  undefined8 local_70;
  undefined8 uStack_68;
  undefined8 local_60;
  undefined8 uStack_58;
  undefined4 local_50;
  undefined4 uStack_4c;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined8 local_40;
  undefined1 local_38 [16];
  LPCRITICAL_SECTION local_28;
  ulonglong local_20;
  
  local_b8 = 0xfffffffffffffffe;
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_f8;
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x40);
  local_28 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  if (*(char *)(param_1 + 0x68) == '\0') {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      bVar1 = *(byte *)(param_1 + 0x68);
      uVar4 = FUN_180002910();
      local_d0 = (uint)bVar1;
      local_d8 = CONCAT44(local_d8._4_4_,0x2d);
      FUN_180002af0(uVar4,4,"[%s@%d] register timer proxy event, m_bRun[%d]","CTimerProxy::Regitser"
                   );
    }
    uVar3 = 0xffffffff;
  }
  else {
    uVar3 = FUN_18002a470(param_1);
    cVar2 = FUN_180002bf0(2);
    if (cVar2 != '\0') {
      uVar4 = FUN_180002910();
      local_c8 = param_2[2];
      local_d8 = CONCAT44(local_d8._4_4_,0x32);
      local_d0 = uVar3;
      FUN_180002af0(uVar4,2,"[%s@%d] Register timer event,Handle[%d],pUserData[%p]",
                    "CTimerProxy::Regitser");
    }
    lpCriticalSection_00 = (LPCRITICAL_SECTION)(param_1 + 8);
    if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(lpCriticalSection_00);
    }
    local_a0 = *param_2;
    uStack_98 = param_2[1];
    local_90 = param_2[2];
    uStack_88 = param_2[3];
    local_80 = param_2[4];
    uStack_78 = param_2[5];
    local_70 = param_2[6];
    uStack_68 = param_2[7];
    local_60 = param_2[8];
    uStack_58 = param_2[9];
    local_50 = *(undefined4 *)(param_2 + 10);
    uStack_4c = *(undefined4 *)((longlong)param_2 + 0x54);
    uStack_48 = *(undefined4 *)(param_2 + 0xb);
    uStack_44 = *(undefined4 *)((longlong)param_2 + 0x5c);
    local_40 = param_2[0xc];
    local_a8[0] = uVar3;
    local_d8 = FUN_18002a830(param_1 + 0x30,local_a8);
    FUN_18002a8a0(param_1 + 0x30,local_38);
    if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection_00);
    }
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return uVar3;
}

