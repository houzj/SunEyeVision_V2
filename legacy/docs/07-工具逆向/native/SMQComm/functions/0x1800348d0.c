// rea decompile_all
// name: FUN_1800348d0
// address: 0x1800348d0
// body: available
// range: 0x1800348d0-0x180034a3b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 FUN_1800348d0(longlong param_1,longlong param_2,int param_3,undefined4 param_4)

{
  int iVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  bool bVar5;
  undefined8 in_stack_ffffffffffffffa8;
  undefined8 in_stack_ffffffffffffffb0;
  undefined4 uVar7;
  undefined8 uVar6;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar8;
  undefined8 local_28;
  undefined8 local_20;
  undefined2 local_18;
  undefined2 local_16;
  undefined4 local_14;
  
  iVar1 = DAT_180874024;
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
  uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffffa8 >> 0x20);
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  if ((param_2 == 0) || (param_3 == 0)) {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_180002910();
      FUN_180002af0(uVar4,4,"[%s@%d] param error,pSendBuf[%p], nSendLen[%d]",
                    "CMQCommPairServer::SendData",CONCAT44(uVar3,0x1d),param_2,
                    CONCAT44(uVar8,param_3));
    }
    uVar3 = 2;
  }
  else {
    local_28 = 0x686b726d;
    local_20 = 0;
    local_14 = 0;
    local_18 = 10;
    LOCK();
    UNLOCK();
    bVar5 = DAT_180874024 == 0xfffe;
    DAT_180874024 = DAT_180874024 + 1;
    if (bVar5) {
      LOCK();
      DAT_180874024 = 1;
      UNLOCK();
    }
    local_16 = (undefined2)iVar1;
    cVar2 = FUN_180002bf0(1);
    if (cVar2 != '\0') {
      uVar4 = FUN_180002910();
      uVar6 = CONCAT44(uVar7,param_3);
      FUN_180002af0(uVar4,1,"[%s@%d] Send Data Len [%d],pSendBuf[%p],this[%p]--ClientID[%d]",
                    "CMQCommPairServer::SendData",CONCAT44(uVar3,0x24),uVar6,param_2,param_1,
                    *(undefined8 *)(param_1 + 0x230));
      uVar7 = (undefined4)((ulonglong)uVar6 >> 0x20);
    }
    FUN_1800281e0(param_1 + 0x200);
    uVar3 = FUN_180032870(param_1,&local_28,param_2,param_3,*(undefined8 *)(param_1 + 0x230),
                          CONCAT44(uVar7,param_4));
    FUN_180028350(param_1 + 0x200);
  }
  return uVar3;
}

