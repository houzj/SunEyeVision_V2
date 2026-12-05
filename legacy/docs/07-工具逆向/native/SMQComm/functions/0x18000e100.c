// rea decompile_all
// name: FUN_18000e100
// address: 0x18000e100
// body: available
// range: 0x18000e100-0x18000e344 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_18000e100(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  int *piVar1;
  int iVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 in_stack_ffffffffffffffc0;
  undefined4 uVar8;
  undefined8 uVar7;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar9;
  undefined8 in_stack_ffffffffffffffd0;
  undefined8 uVar10;
  undefined4 uVar11;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffc0 >> 0x20);
  LOCK();
  piVar1 = (int *)(param_1 + 0x1c8);
  iVar4 = *piVar1;
  *piVar1 = *piVar1;
  UNLOCK();
  cVar3 = FUN_180002bf0(0);
  if (cVar3 != '\0') {
    uVar6 = *(undefined8 *)(param_1 + 0x10);
    uVar5 = FUN_180002910();
    uVar7 = CONCAT44(uVar8,param_3);
    uVar10 = uVar6;
    FUN_180002af0(uVar5,0,
                  "[%s@%d] want send data len[%d]---socketid[%d]--[%p],dwCurNeedStatus[%d],m_dwSpliceSendBufSize[%d]"
                  ,"CMQCommRequire::SendData",0x20,uVar7,uVar6,uVar6,iVar4,
                  *(undefined4 *)(param_1 + 0x78));
    uVar9 = (undefined4)((ulonglong)uVar6 >> 0x20);
    uVar8 = (undefined4)((ulonglong)uVar7 >> 0x20);
    uVar11 = (undefined4)((ulonglong)uVar10 >> 0x20);
  }
  LOCK();
  piVar1 = (int *)(param_1 + 0x1b0);
  iVar2 = *piVar1;
  *piVar1 = *piVar1;
  UNLOCK();
  if (iVar2 == 0) {
    if (iVar4 == 2) {
      LOCK();
      *(undefined4 *)(param_1 + 0x1c8) = 1;
      UNLOCK();
      LOCK();
      piVar1 = (int *)(param_1 + 0x1b0);
      iVar4 = *piVar1;
      *piVar1 = *piVar1;
      UNLOCK();
      if (iVar4 == 0) {
        iVar4 = FUN_180004230(param_1,param_2,param_3,10);
        if (iVar4 == 0) {
          cVar3 = FUN_180002bf0(1);
          if (cVar3 == '\0') {
            return 0;
          }
          uVar6 = FUN_180002910();
          FUN_180002af0(uVar6,1,"[%s@%d] %s","CMQCommRequire::SendData",0x3e,"SendData  sucess");
          return 0;
        }
      }
      else {
        iVar4 = 0xe;
      }
      cVar3 = FUN_180002bf0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_180002910();
        FUN_180002af0(uVar6,4,"[%s@%d] %s","CMQCommRequire::SendData",0x35,
                      "SendData  Fail!,Error[%d]",CONCAT44(uVar9,iVar4));
      }
      LOCK();
      *(undefined4 *)(param_1 + 0x1c8) = 2;
      UNLOCK();
      LOCK();
      piVar1 = (int *)(param_1 + 0x1b0);
      iVar2 = *piVar1;
      *piVar1 = *piVar1;
      UNLOCK();
      if (iVar2 != 0) {
        iVar4 = 0xe;
      }
    }
    else {
      cVar3 = FUN_180002bf0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_180002910();
        FUN_180002af0(uVar6,4,"[%s@%d] SendData:current status is[%d],socketid [%d]",
                      "CMQCommRequire::SendData",0x2c,CONCAT44(uVar8,iVar4),
                      *(undefined8 *)(param_1 + 0x10));
      }
      iVar4 = 0xb;
    }
  }
  else {
    cVar3 = FUN_180002bf0(3);
    if (cVar3 != '\0') {
      LOCK();
      piVar1 = (int *)(param_1 + 0x1b0);
      iVar2 = *piVar1;
      *piVar1 = *piVar1;
      UNLOCK();
      uVar6 = FUN_180002910();
      FUN_180002af0(uVar6,3,"[%s@%d] !!!socketid[%d] dwCurNeedStatus[%d],m_bNeedReconn[%d]",
                    "CMQCommRequire::SendData",0x24,*(undefined8 *)(param_1 + 0x10),
                    CONCAT44(uVar9,iVar4),CONCAT44(uVar11,(uint)(iVar2 != 0)));
    }
    LOCK();
    *(undefined4 *)(param_1 + 0x1c8) = 2;
    UNLOCK();
    iVar4 = 0xe;
  }
  return iVar4;
}

