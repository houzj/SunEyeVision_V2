// rea decompile_all
// name: FUN_180004230
// address: 0x180004230
// body: available
// range: 0x180004230-0x180004616 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_180004230(longlong param_1,longlong param_2,int param_3,short param_4)

{
  bool bVar1;
  bool bVar2;
  int iVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  void *_Dst;
  undefined8 uVar7;
  longlong lVar8;
  uint uVar9;
  int iVar10;
  uint uVar11;
  ulonglong uVar12;
  bool bVar13;
  undefined8 in_stack_ffffffffffffff68;
  undefined4 uVar14;
  uint local_78 [2];
  _FILETIME local_70;
  _FILETIME local_68;
  longlong local_60;
  undefined8 local_58;
  undefined4 local_50;
  uint local_4c;
  short local_48;
  undefined2 local_46;
  undefined4 local_44;
  
  uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
  if ((*(longlong *)(param_1 + 0xe0) == 0) || (*(longlong *)(param_1 + 0x10) == -1)) {
    cVar4 = FUN_180002bf0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_180002910();
      FUN_180002af0(uVar6,4,"[%s@%d] m_pIocp is [%p],m_hSocketHandle[%d]",
                    "CMQCommBaseClient::PackageMsgAndSendData",CONCAT44(uVar14,0x1bf),
                    *(undefined8 *)(param_1 + 0xe0),*(undefined8 *)(param_1 + 0x10));
    }
    return 4;
  }
  _Dst = *(void **)(param_1 + 0x70);
  iVar5 = 0;
  local_78[0] = *(uint *)(param_1 + 0x78);
  uVar11 = param_3 + 0x18;
  bVar2 = true;
  bVar1 = false;
  uVar9 = local_78[0];
  if (uVar11 < local_78[0]) {
    uVar9 = uVar11;
  }
  if (local_78[0] < uVar11) {
    uVar6 = FUN_180005ca0();
    _Dst = (void *)FUN_18002cc70(uVar6,uVar11,local_78);
    uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
    if (_Dst == (void *)0x0) goto LAB_1800042d7;
    bVar1 = true;
    uVar9 = local_78[0];
    if (uVar11 < local_78[0]) {
      uVar9 = uVar11;
    }
  }
  iVar3 = DAT_180874024;
  uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
  if (_Dst != (void *)0x0) {
    local_50 = 0;
    iVar10 = 0;
    uVar14 = 1;
    local_58 = 0x686b726d;
    local_44 = 0;
    LOCK();
    UNLOCK();
    bVar13 = DAT_180874024 == 0xfffe;
    DAT_180874024 = DAT_180874024 + 1;
    if (bVar13) {
      LOCK();
      DAT_180874024 = 1;
      UNLOCK();
      uVar14 = 0xffff;
    }
    local_46 = (undefined2)iVar3;
    if (param_4 == 10) {
      *(undefined2 *)(param_1 + 0x13c) = local_46;
    }
    local_4c = uVar11;
    local_48 = param_4;
    FUN_1800393c0(uVar14);
    uVar12 = 3000;
    if (0 < (int)uVar11) {
      while (uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20),
            0 < (longlong)uVar12) {
        GetSystemTimeAsFileTime(&local_70);
        local_60 = (longlong)local_70 / 10 + -0x295e9648864000;
        if (bVar2) {
          iVar10 = uVar9 - 0x18;
          bVar2 = false;
          cVar4 = FUN_180030d40(&local_58,param_2,iVar10,_Dst);
          if (cVar4 == '\0') {
            cVar4 = FUN_180002bf0(4);
            if (cVar4 != '\0') {
              uVar6 = FUN_180002910();
              FUN_180002af0(uVar6,4,"[%s@%d] package msg failed",
                            "CMQCommBaseClient::PackageMsgAndSendData",CONCAT44(uVar14,500));
            }
            iVar5 = 10;
            break;
          }
        }
        else {
          uVar9 = local_78[0];
          if (uVar11 < local_78[0]) {
            uVar9 = uVar11;
          }
          memcpy(_Dst,(void *)(iVar10 + param_2),(longlong)(int)uVar9);
          iVar10 = iVar10 + uVar9;
        }
        in_stack_ffffffffffffff68 = 0;
        iVar5 = FUN_18002bd90(*(undefined8 *)(param_1 + 0xe0),_Dst,uVar9,0,0,uVar12 & 0xffffffff);
        GetSystemTimeAsFileTime(&local_68);
        uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
        lVar8 = SUB168(SEXT816(-0x20c49ba5e353f7cf) *
                       SEXT816(((longlong)local_68 / 10 - local_60) + -0x295e9648864000),8);
        uVar12 = uVar12 + ((lVar8 >> 7) - (lVar8 >> 0x3f));
        if (iVar5 < 0) {
          cVar4 = FUN_180002bf0();
          iVar5 = 6;
          if (cVar4 != '\0') {
            uVar6 = *(undefined8 *)(*(longlong *)(param_1 + 0xe0) + 0x40);
            uVar7 = FUN_180002910();
            FUN_180002af0(uVar7,4,"[%s@%d] Send data to server failed,socketid[%d]",
                          "CMQCommBaseClient::PackageMsgAndSendData",CONCAT44(uVar14,0x20a),uVar6);
            iVar5 = 6;
          }
          break;
        }
        uVar11 = uVar11 - uVar9;
        if ((int)uVar11 < 1) break;
      }
    }
    if (!bVar1) {
      return iVar5;
    }
    uVar6 = FUN_180005ca0();
    FUN_18002d0b0(uVar6,_Dst,uVar9);
    return iVar5;
  }
LAB_1800042d7:
  cVar4 = FUN_180002bf0(4);
  if (cVar4 != '\0') {
    uVar6 = FUN_180002910();
    FUN_180002af0(uVar6,4,"[%s@%d] pSendBufTmp is null,m_hSocketHandle[%d]",
                  "CMQCommBaseClient::PackageMsgAndSendData",CONCAT44(uVar14,0x1d8),
                  *(undefined8 *)(param_1 + 0x10));
  }
  return 10;
}

