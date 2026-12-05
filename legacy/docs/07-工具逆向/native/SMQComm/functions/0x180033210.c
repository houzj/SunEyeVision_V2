// rea decompile_all
// name: FUN_180033210
// address: 0x180033210
// body: available
// range: 0x180033210-0x18003335a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180033210(longlong param_1,longlong param_2)

{
  ulonglong *puVar1;
  ulonglong *puVar2;
  char cVar3;
  undefined8 uVar4;
  undefined4 extraout_var;
  ulonglong *puVar5;
  ulonglong *puVar6;
  undefined8 uVar7;
  char *pcVar8;
  undefined8 in_stack_ffffffffffffffd8;
  undefined4 uVar10;
  undefined8 uVar9;
  undefined8 uVar11;
  ulonglong *local_18;
  longlong local_10;
  
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  if (param_2 != 0) {
    FUN_1800282a0(param_1 + 0x140);
    puVar1 = *(ulonglong **)(param_1 + 0x170);
    puVar2 = *(ulonglong **)(param_2 + 0x40);
    cVar3 = *(char *)((longlong)puVar1[1] + 0x19);
    local_18 = puVar1;
    puVar6 = (ulonglong *)puVar1[1];
    while (cVar3 == '\0') {
      if ((ulonglong *)puVar6[4] < puVar2) {
        puVar5 = (ulonglong *)puVar6[2];
        puVar6 = local_18;
      }
      else {
        puVar5 = (ulonglong *)*puVar6;
      }
      local_18 = puVar6;
      puVar6 = puVar5;
      cVar3 = *(char *)((longlong)puVar5 + 0x19);
    }
    if ((local_18 == puVar1) || (puVar2 < (ulonglong *)local_18[4])) {
      local_18 = puVar1;
    }
    if (local_18 == puVar1) {
      local_18 = puVar2;
      local_10 = param_2;
      FUN_180034210(param_1 + 0x170,&local_18);
      uVar10 = extraout_var;
      FUN_180034250(param_1 + 0x170,&local_18);
      FUN_1800283f0(param_1 + 0x140);
      cVar3 = FUN_180002bf0(2);
      if (cVar3 == '\0') {
        return;
      }
      uVar11 = *(undefined8 *)(param_2 + 0x40);
      uVar4 = FUN_180002910();
      uVar9 = CONCAT44(uVar10,0x244);
      pcVar8 = "[%s@%d] AddConnClientInfo--- ConnSocketFd[%d]";
      uVar7 = 2;
    }
    else {
      FUN_1800283f0(param_1 + 0x140);
      cVar3 = FUN_180002bf0(4);
      if (cVar3 == '\0') {
        return;
      }
      uVar11 = *(undefined8 *)(param_2 + 0x40);
      uVar4 = FUN_180002910();
      uVar9 = CONCAT44(uVar10,0x23e);
      pcVar8 = "[%s@%d] exist socket id[%d] in map";
      uVar7 = 4;
    }
    FUN_180002af0(uVar4,uVar7,pcVar8,"CMQCommBaseServer::AddConnClientInfo",uVar9,uVar11);
  }
  return;
}

