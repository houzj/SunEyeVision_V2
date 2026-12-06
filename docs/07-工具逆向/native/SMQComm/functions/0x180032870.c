// rea decompile_all
// name: FUN_180032870
// address: 0x180032870
// body: available
// range: 0x180032870-0x180032cba inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4
FUN_180032870(undefined8 param_1,longlong param_2,longlong param_3,int param_4,longlong param_5,
             int param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  uint uVar4;
  bool bVar5;
  char cVar6;
  u_short uVar7;
  int iVar8;
  undefined8 uVar9;
  void *_Dst;
  longlong lVar10;
  undefined4 uVar11;
  int iVar12;
  uint uVar13;
  uint uVar14;
  longlong lVar15;
  uint local_88 [2];
  longlong local_80;
  _FILETIME local_78;
  longlong local_70;
  _FILETIME local_68;
  undefined8 local_60;
  _FILETIME local_58;
  _FILETIME local_50 [2];
  
  local_70 = param_3;
  local_60 = param_1;
  if (param_5 == -1) {
    cVar6 = FUN_180002bf0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_180002910();
      FUN_180002af0(uVar9,4,"[%s@%d] hSocketHandle is invalid","CMQCommBaseServer::SendDataToClient"
                    ,0x178);
    }
    return 8;
  }
  uVar13 = param_4 + 0x18;
  uVar4 = uVar13;
  if (0x100000 < param_4) {
    uVar4 = 0x10000;
  }
  uVar9 = FUN_180005ca0();
  iVar12 = 0;
  local_88[0] = 0;
  _Dst = (void *)FUN_18002cc70(uVar9,uVar4,local_88);
  cVar6 = FUN_180002bf0(0);
  if (cVar6 != '\0') {
    uVar9 = FUN_180002910();
    FUN_180002af0(uVar9,0,
                  "[%s@%d] CCCpop buffer from Pool,want buffer size[%d]---real buffersize[%d]",
                  "CMemPool::PopMemFromPoolRetSize",0xad,uVar4,local_88[0]);
  }
  uVar4 = local_88[0];
  if (_Dst == (void *)0x0) {
    cVar6 = FUN_180002bf0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_180002910();
      FUN_180002af0(uVar9,4,"[%s@%d] malloc memory failed,len[%d]",
                    "CMQCommBaseServer::SendDataToClient",0x186,param_4);
    }
    uVar11 = 3;
  }
  else {
    bVar5 = true;
    uVar14 = local_88[0];
    if (uVar13 < local_88[0]) {
      uVar14 = uVar13;
    }
    cVar6 = FUN_180002bf0(1);
    if (cVar6 != '\0') {
      uVar9 = FUN_180002910();
      FUN_180002af0(uVar9,1,
                    "[%s@%d] want send data len[%d] get buffer len[%d],nOnceSendDataLen[%d],hSocketID[%d]"
                    ,"CMQCommBaseServer::SendDataToClient",0x18d,uVar13,uVar4,uVar14,param_5);
    }
    local_80 = (longlong)param_6;
    *(uint *)(param_2 + 0xc) = uVar13;
    if (param_6 == 0) {
      local_80 = 3000;
    }
    lVar15 = local_80;
    GetSystemTimeAsFileTime(&local_58);
    GetSystemTimeAsFileTime(local_50);
    if (0 < (int)uVar13) {
      while (0 < lVar15) {
        if (bVar5) {
          iVar12 = uVar14 - 0x18;
          bVar5 = false;
          if (((int)local_88[0] < (int)uVar14) ||
             (cVar6 = FUN_180030d40(param_2,local_70,iVar12,_Dst), cVar6 == '\0')) {
            cVar6 = FUN_180002bf0(4);
            if (cVar6 != '\0') {
              uVar9 = FUN_180002910();
              FUN_180002af0(uVar9,4,"[%s@%d] package msg failed",
                            "CMQCommBaseServer::SendDataToClient",0x19b);
            }
            uVar11 = 10;
            goto LAB_180032c6f;
          }
        }
        else {
          if ((int)uVar13 < (int)uVar14) {
            uVar14 = uVar13;
          }
          memcpy(_Dst,(void *)(iVar12 + local_70),(longlong)(int)uVar14);
          iVar12 = iVar12 + uVar14;
        }
        lVar10 = FUN_180002910();
        plVar3 = *(longlong **)(lVar10 + 0x10);
        lVar10 = *(longlong *)(lVar10 + 8);
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar3 + 1) = (int)plVar3[1] + 1;
          UNLOCK();
        }
        if (lVar10 == 0) {
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar3 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar3 + 8))(plVar3);
              }
            }
          }
        }
        else {
          iVar8 = *(int *)(lVar10 + 0x40);
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar3 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar3 + 8))(plVar3);
              }
            }
          }
          lVar15 = local_80;
          if (iVar8 < 2) {
            uVar7 = ntohs(*(u_short *)(param_2 + 0x12));
            uVar9 = FUN_180002910();
            FUN_180002af0(uVar9,1,"[%s@%d] this time send data len[%d],nOffsetLen[%d],SeqNo[%d]",
                          "CMQCommBaseServer::SendDataToClient",0x1a8,uVar14,iVar12,uVar7);
            lVar15 = local_80;
          }
        }
        GetSystemTimeAsFileTime(&local_68);
        iVar8 = FUN_180033910(local_60,_Dst,uVar14,param_5,(int)lVar15);
        GetSystemTimeAsFileTime(&local_78);
        lVar10 = SUB168(SEXT816(-0x20c49ba5e353f7cf) *
                        SEXT816((longlong)local_78 / 10 - (longlong)local_68 / 10),8);
        lVar15 = lVar15 + ((lVar10 >> 7) - (lVar10 >> 0x3f));
        local_80 = lVar15;
        if ((iVar8 < 0) || (uVar13 = uVar13 - uVar14, (int)uVar13 < 1)) break;
      }
    }
    uVar11 = 0;
LAB_180032c6f:
    uVar9 = FUN_180005ca0();
    FUN_18002d0b0(uVar9,_Dst,local_88[0]);
  }
  return uVar11;
}

