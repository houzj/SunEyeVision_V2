// rea decompile_all
// name: FUN_18000eb20
// address: 0x18000eb20
// body: available
// range: 0x18000eb20-0x18000ec40 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18000eb20(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  int iVar2;
  undefined2 uVar3;
  ushort uVar4;
  char cVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined8 in_stack_ffffffffffffffe0;
  undefined4 uVar8;
  
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
  cVar5 = FUN_180002bf0(0);
  if (cVar5 != '\0') {
    uVar7 = *(undefined8 *)(param_3 + 0x40);
    uVar6 = FUN_180002910();
    FUN_180002af0(uVar6,0,"[%s@%d] ProcessRecvData---- socket id[%d]",
                  "CMQCommRequire::ProcessRecvData",0x103,uVar7);
    uVar8 = (undefined4)((ulonglong)uVar7 >> 0x20);
  }
  LOCK();
  piVar1 = (int *)(param_1 + 0x1c8);
  iVar2 = *piVar1;
  *piVar1 = *piVar1;
  UNLOCK();
  if (iVar2 == 1) {
    if (*(short *)(param_2 + 0x12) == *(short *)(param_1 + 0x13c)) {
      uVar7 = FUN_18002f210(param_1,param_2,param_3);
    }
    else {
      cVar5 = FUN_180002bf0(4);
      if (cVar5 != '\0') {
        uVar3 = *(undefined2 *)(param_2 + 0x12);
        uVar4 = *(ushort *)(param_1 + 0x13c);
        uVar7 = FUN_180002910();
        FUN_180002af0(uVar7,4,"[%s@%d] requset seq no. is[%d],reponse seq no. is[%d]",
                      "CMQCommRequire::ProcessRecvData",0x10d,CONCAT44(uVar8,(uint)uVar4),uVar3);
      }
      uVar7 = 0xffffffff;
    }
  }
  else {
    cVar5 = FUN_180002bf0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,4,"[%s@%d] current status is[%d]","CMQCommRequire::ProcessRecvData",0x107,
                    CONCAT44(uVar8,iVar2));
    }
    uVar7 = 0;
  }
  return uVar7;
}

