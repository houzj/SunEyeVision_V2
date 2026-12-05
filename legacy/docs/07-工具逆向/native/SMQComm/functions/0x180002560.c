// rea decompile_all
// name: FUN_180002560
// address: 0x180002560
// body: available
// range: 0x180002560-0x1800026a3 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180002560(longlong *param_1,undefined8 *param_2,int param_3,char *param_4)

{
  longlong lVar1;
  DWORD DVar2;
  longlong *plVar3;
  undefined1 auStack_138 [64];
  longlong *local_f8;
  undefined8 local_f0;
  undefined8 uStack_e8;
  undefined8 local_d8;
  undefined8 local_a8;
  undefined8 uStack_a0;
  undefined8 local_98;
  undefined8 uStack_90;
  undefined8 local_80;
  undefined4 local_78;
  undefined4 uStack_74;
  undefined4 uStack_70;
  undefined4 uStack_6c;
  int local_68;
  undefined8 local_60;
  ulonglong local_58;
  undefined8 local_50;
  undefined8 local_48;
  undefined8 local_40;
  undefined8 uStack_38;
  undefined8 local_30;
  undefined4 local_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  ulonglong local_18;
  
  local_80 = 0xfffffffffffffffe;
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_138;
  if ((int)param_1[8] <= param_3) {
    if (*param_4 == '\0') {
      uStack_e8 = 0;
    }
    else {
      uStack_e8 = -1;
      do {
        uStack_e8 = uStack_e8 + 1;
      } while (param_4[uStack_e8] != '\0');
    }
    if ((ulonglong)param_1[4] < 0x10) {
      plVar3 = param_1 + 1;
    }
    else {
      plVar3 = (longlong *)param_1[1];
    }
    lVar1 = param_1[3];
    local_98 = *param_2;
    uStack_90 = param_2[1];
    local_d8 = param_2[2];
    local_a8._0_4_ = SUB84(plVar3,0);
    local_a8._4_4_ = (undefined4)((ulonglong)plVar3 >> 0x20);
    uStack_a0._0_4_ = (undefined4)lVar1;
    uStack_a0._4_4_ = (undefined4)((ulonglong)lVar1 >> 0x20);
    local_78 = (undefined4)local_a8;
    uStack_74 = local_a8._4_4_;
    uStack_70 = (undefined4)uStack_a0;
    uStack_6c = uStack_a0._4_4_;
    local_f8 = param_1;
    local_f0 = param_4;
    local_a8 = plVar3;
    uStack_a0 = lVar1;
    local_68 = param_3;
    local_60 = _Xtime_get_ticks();
    DVar2 = GetCurrentThreadId();
    local_58 = (ulonglong)DVar2;
    local_50 = 0;
    local_48 = 0;
    local_40 = local_98;
    uStack_38 = uStack_90;
    local_30 = local_d8;
    local_28 = (undefined4)local_f0;
    uStack_24 = local_f0._4_4_;
    uStack_20 = (undefined4)uStack_e8;
    uStack_1c = uStack_e8._4_4_;
    (**(code **)(*param_1 + 0x10))(param_1,&local_78);
  }
  return;
}

