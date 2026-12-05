// rea decompile_all
// name: FUN_18001e540
// address: 0x18001e540
// body: available
// range: 0x18001e540-0x18001e6b5 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_18001e540(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4,
             undefined8 *param_5,undefined4 param_6)

{
  int *piVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined1 auStack_a8 [32];
  undefined8 local_88;
  undefined8 *local_80;
  undefined8 *local_78;
  undefined8 *local_70;
  undefined1 local_68 [32];
  undefined8 *local_48;
  ulonglong local_40;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_18005c000 ^ (ulonglong)auStack_a8;
  local_70 = param_5;
  param_1[0xd] = 0;
  param_1[0xe] = 0;
  local_80 = param_1;
  local_48 = param_2;
  puVar5 = (undefined8 *)FUN_18001aad0(local_68);
  *param_1 = spdlog::logger::vftable;
  local_78 = puVar5;
  FUN_18001aad0(param_1 + 1,puVar5);
  param_1[5] = 0;
  param_1[6] = 0;
  param_1[7] = 0;
  FUN_180021030(param_1 + 5,param_3,param_4);
  LOCK();
  *(undefined4 *)(param_1 + 8) = 2;
  UNLOCK();
  LOCK();
  *(undefined4 *)((longlong)param_1 + 0x44) = 6;
  UNLOCK();
  param_1[0xc] = 0;
  if (0xf < (ulonglong)puVar5[3]) {
    operator_delete((void *)*puVar5);
  }
  puVar5[3] = 0xf;
  puVar5[2] = 0;
  *(undefined1 *)puVar5 = 0;
  *param_1 = spdlog::async_logger::vftable;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  lVar2 = param_5[1];
  uVar3 = *param_5;
  if (lVar2 != 0) {
    LOCK();
    *(int *)(lVar2 + 0xc) = *(int *)(lVar2 + 0xc) + 1;
    UNLOCK();
  }
  plVar4 = (longlong *)param_1[0x10];
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    piVar1 = (int *)((longlong)plVar4 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 == 0) {
      (**(code **)(*plVar4 + 8))();
    }
  }
  param_1[0x10] = lVar2;
  param_1[0xf] = uVar3;
  *(undefined4 *)(param_1 + 0x11) = param_6;
  if (0xf < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  plVar4 = (longlong *)param_5[1];
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    piVar1 = (int *)((longlong)plVar4 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 == 0) {
      (**(code **)(*plVar4 + 8))();
    }
  }
  return param_1;
}

