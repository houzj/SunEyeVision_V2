// rea decompile_all
// name: FUN_180004620
// address: 0x180004620
// body: available
// range: 0x180004620-0x1800047be inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180004620(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined4 uVar1;
  longlong lVar2;
  longlong lVar3;
  undefined4 uStack_e4;
  undefined4 local_88 [2];
  undefined8 local_80;
  code *pcStack_78;
  longlong local_70;
  undefined8 uStack_68;
  undefined8 local_60;
  undefined8 uStack_58;
  undefined8 local_50;
  undefined8 uStack_48;
  undefined8 local_40;
  undefined8 uStack_38;
  undefined4 local_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  undefined1 local_18 [16];
  
  lVar2 = FUN_180005e30();
  uVar1 = FUN_180028d60(lVar2);
  FUN_1800282a0(lVar2 + 0x10);
  local_80 = CONCAT44(uStack_e4,1);
  pcStack_78 = FUN_180002e80;
  uStack_68 = 3000;
  local_60 = 0;
  uStack_58 = 0;
  local_50 = 0;
  uStack_48 = 0;
  local_40 = 0;
  uStack_38 = 0;
  local_30 = 0;
  uStack_2c = 0;
  uStack_28 = 0;
  local_88[0] = uVar1;
  local_70 = param_1;
  lVar3 = FUN_180029710(lVar2 + 0x40,local_88);
  FUN_180029770(lVar2 + 0x40,local_18,param_3,lVar3 + 0x20,lVar3);
  FUN_1800283f0(lVar2 + 0x10);
  *(undefined4 *)(param_1 + 0x134) = uVar1;
  lVar2 = FUN_180005e30();
  uVar1 = FUN_180028d60(lVar2);
  FUN_1800282a0(lVar2 + 0x10);
  local_80 = CONCAT44(uStack_e4,2);
  pcStack_78 = FUN_180002e80;
  uStack_68 = 3000;
  local_60 = 0;
  uStack_58 = 0;
  local_50 = 0;
  uStack_48 = 0;
  local_40 = 0;
  uStack_38 = 0;
  local_30 = 0;
  uStack_2c = 0;
  uStack_28 = 0;
  local_88[0] = uVar1;
  local_70 = param_1;
  lVar3 = FUN_180029710(lVar2 + 0x40,local_88);
  FUN_180029770(lVar2 + 0x40,local_18,param_3,lVar3 + 0x20,lVar3);
  FUN_1800283f0(lVar2 + 0x10);
  *(undefined4 *)(param_1 + 0x130) = uVar1;
  return;
}

