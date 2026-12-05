// rea decompile_all
// name: FUN_18000dc00
// address: 0x18000dc00
// body: available
// range: 0x18000dc00-0x18000defe inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000defe with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18000dc00(longlong param_1)

{
  longlong *plVar1;
  LPCRITICAL_SECTION lpCriticalSection;
  int *piVar2;
  undefined1 uVar3;
  int iVar4;
  longlong *plVar5;
  code *pcVar6;
  char cVar7;
  DWORD DVar8;
  int iVar9;
  undefined8 uVar10;
  longlong lVar11;
  longlong lVar12;
  bool bVar13;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar14;
  undefined4 extraout_XMM0_Da_00;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar15;
  undefined8 local_38;
  undefined8 uStack_30;
  
  cVar7 = *(char *)(param_1 + 0x108);
  while ((cVar7 != '\0' && (*(longlong *)(param_1 + 0xe0) != 0))) {
    lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x1c8);
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(lpCriticalSection);
    }
    lVar11 = *(longlong *)(param_1 + 0x1f8);
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection);
    }
    if (lVar11 == 0) {
      if (((undefined8 *)(param_1 + 0x208) != (undefined8 *)0x0) &&
         (DVar8 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x208),5), DVar8 == 0)) break;
    }
    else {
      local_38 = 0;
      uStack_30 = 0;
      if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
        EnterCriticalSection(lpCriticalSection);
      }
      bVar13 = *(longlong *)(param_1 + 0x1f8) != 0;
      if (bVar13) {
        local_38 = *(undefined8 *)(**(longlong **)(param_1 + 0x1f0) + 0x10);
        uStack_30 = *(ulonglong *)(**(longlong **)(param_1 + 0x1f0) + 0x18);
        plVar5 = (longlong *)**(undefined8 **)(param_1 + 0x1f0);
        *(longlong *)plVar5[1] = *plVar5;
        *(longlong *)(*plVar5 + 8) = plVar5[1];
        *(longlong *)(param_1 + 0x1f8) = *(longlong *)(param_1 + 0x1f8) + -1;
        operator_delete(plVar5);
      }
      if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
        LeaveCriticalSection(lpCriticalSection);
      }
      if (bVar13) {
        LOCK();
        piVar2 = (int *)(param_1 + 0x1b0);
        iVar9 = *piVar2;
        *piVar2 = *piVar2;
        UNLOCK();
        if (iVar9 == 0) {
          iVar9 = FUN_180004230(param_1,local_38,uStack_30 & 0xffffffff,10);
        }
        else {
          iVar9 = 0xe;
        }
        lVar11 = FUN_180002910();
        plVar5 = *(longlong **)(lVar11 + 0x10);
        lVar11 = *(longlong *)(lVar11 + 8);
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
          UNLOCK();
        }
        uVar14 = extraout_XMM0_Da;
        if (lVar11 == 0) {
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              uVar14 = (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                uVar14 = (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
        }
        else {
          iVar4 = *(int *)(lVar11 + 0x40);
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              uVar14 = (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                uVar14 = (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
          uVar15 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
          if (iVar4 < 2) {
            uVar10 = FUN_180002910();
            in_stack_ffffffffffffffb8 = CONCAT44(uVar15,iVar9);
            uVar14 = FUN_180002af0(uVar10,1,"[%s@%d] Send data from list !!!,DataLen[%d],Ret[%d]",
                                   "CMQCommPairClient::DoSendDataInList",0xe4,(undefined4)uStack_30,
                                   in_stack_ffffffffffffffb8);
          }
        }
        if (iVar9 == 0) {
          uVar10 = FUN_180005ca0();
          FUN_18002d0b0(uVar10,local_38,uStack_30._4_4_);
        }
        else {
          if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
            EnterCriticalSection(lpCriticalSection);
            uVar14 = extraout_XMM0_Da_00;
          }
          lVar11 = **(longlong **)(param_1 + 0x1f0);
          lVar12 = FUN_18000dfb0(uVar14,lVar11,*(undefined8 *)(lVar11 + 8),&local_38);
          if (*(longlong *)(param_1 + 0x1f8) == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            pcVar6 = (code *)swi(3);
            (*pcVar6)();
            return;
          }
          *(longlong *)(param_1 + 0x1f8) = *(longlong *)(param_1 + 0x1f8) + 1;
          *(longlong *)(lVar11 + 8) = lVar12;
          **(longlong **)(lVar12 + 8) = lVar12;
          if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
            LeaveCriticalSection(lpCriticalSection);
          }
          if ((undefined8 *)(param_1 + 0x208) != (undefined8 *)0x0) {
            WaitForSingleObject(*(HANDLE *)(param_1 + 0x208),3);
          }
        }
      }
    }
    cVar7 = *(char *)(param_1 + 0x108);
  }
  cVar7 = FUN_180002bf0(2);
  if (cVar7 != '\0') {
    uVar3 = *(undefined1 *)(param_1 + 0x108);
    uVar10 = FUN_180002910();
    FUN_180002af0(uVar10,2,"[%s@%d] Exit DoSendDataInList thread,m_bCallConn[%d],m_pIocp[%p]",
                  "CMQCommPairClient::DoSendDataInList",0xf4,uVar3,*(undefined8 *)(param_1 + 0xe0));
  }
  return;
}

