// rea decompile_all
// name: FUN_180034b00
// address: 0x180034b00
// body: available
// range: 0x180034b00-0x180034d5a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4
FUN_180034b00(longlong param_1,undefined4 *param_2,undefined8 param_3,undefined8 param_4,
             longlong param_5)

{
  longlong *plVar1;
  int *piVar2;
  ushort uVar3;
  int iVar4;
  longlong *plVar5;
  char cVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong lVar9;
  undefined4 uVar10;
  undefined8 in_stack_ffffffffffffff98;
  undefined4 uVar12;
  undefined8 uVar11;
  undefined8 in_stack_ffffffffffffffa0;
  undefined4 uVar13;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined5 local_38;
  undefined1 uStack_33;
  undefined2 uStack_32;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  local_48 = *param_2;
  uStack_44 = param_2[1];
  uStack_40 = param_2[2];
  uStack_3c = param_2[3];
  uVar10 = 0xffffffff;
  uStack_32 = (undefined2)((ulonglong)*(undefined8 *)(param_2 + 4) >> 0x30);
  local_38 = (undefined5)*(undefined8 *)(param_2 + 4);
  _local_38 = CONCAT15(1,local_38);
  if (*(short *)(param_2 + 4) == 7) {
    lVar9 = param_1 + 0x200;
    FUN_1800282a0(lVar9);
    lVar8 = FUN_180002910();
    plVar5 = *(longlong **)(lVar8 + 0x10);
    lVar8 = *(longlong *)(lVar8 + 8);
    if (plVar5 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
      UNLOCK();
    }
    if (lVar8 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
    }
    else {
      iVar4 = *(int *)(lVar8 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (iVar4 < 3) {
        uVar7 = FUN_180002910();
        uVar11 = CONCAT44(uVar12,0x68);
        FUN_180002af0(uVar7,2,
                      "[%s@%d] Recv Register Request,----Cur ClientSocket[%d], m_socketCurPairClient[%d]"
                      ,"CMQCommPairServer::ProcessRegisterCmd",uVar11,param_5,
                      *(undefined8 *)(param_1 + 0x230));
        uVar12 = (undefined4)((ulonglong)uVar11 >> 0x20);
      }
    }
    if (param_5 == -1) {
      FUN_1800283f0(lVar9);
      _local_38 = CONCAT15(2,local_38);
      lVar9 = FUN_180002910();
      plVar5 = *(longlong **)(lVar9 + 0x10);
      lVar9 = *(longlong *)(lVar9 + 8);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
        UNLOCK();
      }
      if (lVar9 == 0) {
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
      }
      else {
        iVar4 = *(int *)(lVar9 + 0x40);
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
        if (iVar4 < 5) {
          uVar7 = FUN_180002910();
          FUN_180002af0(uVar7,4,
                        "[%s@%d] socket exception,m_socketCurPairClient[%p] hClientSocket[%p]",
                        "CMQCommPairServer::ProcessRegisterCmd",CONCAT44(uVar12,0x6d),
                        *(undefined8 *)(param_1 + 0x230),0xffffffffffffffff);
        }
      }
    }
    else {
      *(longlong *)(param_1 + 0x230) = param_5;
      FUN_1800283f0(lVar9);
      uVar10 = 0;
    }
  }
  else {
    _local_38 = CONCAT15(2,local_38);
    cVar6 = FUN_180002bf0(4);
    if (cVar6 != '\0') {
      uVar3 = *(ushort *)(param_2 + 4);
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,4,"[%s@%d] Recv cmd id is[%d]","CMQCommPairServer::ProcessRegisterCmd",
                    CONCAT44(uVar12,99),CONCAT44(uVar13,(uint)uVar3));
    }
  }
  FUN_180033b50(param_1,&local_48);
  return uVar10;
}

