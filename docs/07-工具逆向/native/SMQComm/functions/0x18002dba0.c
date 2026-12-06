// rea decompile_all
// name: FUN_18002dba0
// address: 0x18002dba0
// body: available
// range: 0x18002dba0-0x18002dd47 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_18002dba0(longlong param_1,undefined8 param_2)

{
  int iVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  longlong lVar5;
  int iVar6;
  undefined8 in_stack_ffffffffffffffd8;
  undefined4 uVar8;
  longlong lVar7;
  undefined8 in_stack_ffffffffffffffe0;
  undefined4 uVar9;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  if (param_1 == 0) {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_180002910();
      FUN_180002af0(uVar3,4,"[%s@%d] pIocp is null","pfnConnRecvData",CONCAT44(uVar8,0x1f));
    }
    return -1;
  }
  if (*(char *)(param_1 + 0x32) == '\0') {
    cVar2 = FUN_180002bf0(1);
    if (cVar2 != '\0') {
      iVar6 = *(int *)(param_1 + 0x24);
      iVar1 = *(int *)(param_1 + 0x28);
      uVar3 = *(undefined8 *)(param_1 + 0x40);
      uVar4 = FUN_180002910();
      FUN_180002af0(uVar4,1,"[%s@%d] recv body=----recv len[%d],need more recv[%d]--socketID[%d]",
                    "pfnConnRecvData",CONCAT44(uVar8,0x2b),CONCAT44(uVar9,iVar6),iVar1 - iVar6,uVar3
                   );
    }
    iVar6 = *(int *)(param_1 + 0x28) - *(uint *)(param_1 + 0x24);
    lVar5 = (ulonglong)*(uint *)(param_1 + 0x24) + *(longlong *)(param_1 + 0x18);
  }
  else {
    cVar2 = FUN_180002bf0(1);
    if (cVar2 != '\0') {
      iVar6 = *(int *)(param_1 + 0x24);
      iVar1 = *(int *)(param_1 + 0x28);
      uVar3 = *(undefined8 *)(param_1 + 0x40);
      uVar4 = FUN_180002910();
      FUN_180002af0(uVar4,1,"[%s@%d] recv header=----recv len[%d],need more recv[%d]--socketID[%d]",
                    "pfnConnRecvData",CONCAT44(uVar8,0x26),CONCAT44(uVar9,iVar6),iVar1 - iVar6,uVar3
                   );
    }
    iVar6 = *(int *)(param_1 + 0x28) - *(uint *)(param_1 + 0x24);
    lVar5 = (ulonglong)*(uint *)(param_1 + 0x24) + param_1;
  }
  lVar7 = param_1;
  iVar6 = FUN_18002bf60(param_1,lVar5,iVar6,param_2,param_1);
  uVar8 = (undefined4)((ulonglong)lVar7 >> 0x20);
  if (iVar6 != 0) {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_180002910();
      FUN_180002af0(uVar3,4,"[%s@%d] %s","pfnConnRecvData",CONCAT44(uVar8,0x31),
                    "Recv dev data fail!");
    }
    FUN_18002dad0(iVar6,*(undefined8 *)(param_1 + 0xc0),param_1);
  }
  return iVar6;
}

