// rea decompile_all
// name: FUN_18002cc70
// address: 0x18002cc70
// body: available
// range: 0x18002cc70-0x18002d0a7 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong FUN_18002cc70(longlong param_1,int param_2,undefined4 *param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  longlong lVar5;
  int iVar6;
  int *piVar7;
  longlong lVar8;
  int iVar9;
  longlong lVar10;
  char *pcVar11;
  undefined4 uVar12;
  longlong in_stack_ffffffffffffff90;
  undefined4 uVar13;
  undefined8 in_stack_ffffffffffffff98;
  undefined8 uVar14;
  
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff90 >> 0x20);
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
  *param_3 = 0;
  if (param_2 < 0) {
    *param_3 = 0;
    cVar3 = FUN_180002bf0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_180002910();
      FUN_180002af0(uVar4,4,
                    "[%s@%d] 000 pop buffer from Pool,want buffer size[%d]---real buffersize[%d],this[%p]"
                    ,"CMemPool::PopMemFromPool",0x78,CONCAT44(uVar13,param_2),
                    CONCAT44(uVar12,*param_3),param_1);
    }
    return 0;
  }
  iVar9 = -1;
  lVar8 = -1;
LAB_18002cd20:
  do {
    iVar6 = iVar9 + 1;
    lVar10 = lVar8 + 1;
    if ((iVar6 < 0) ||
       ((int)(*(longlong *)(param_1 + 0x58) - *(longlong *)(param_1 + 0x50) >> 2) <= iVar6)) {
      iVar6 = 0;
      lVar10 = 0;
    }
    lVar8 = -1;
    iVar9 = -1;
    if (iVar6 < (int)(*(longlong *)(param_1 + 0x58) - *(longlong *)(param_1 + 0x50) >> 2)) {
      piVar7 = (int *)(*(longlong *)(param_1 + 0x50) + lVar10 * 4);
      do {
        lVar8 = lVar10;
        iVar9 = iVar6;
        if (param_2 <= *piVar7) break;
        iVar6 = iVar6 + 1;
        lVar10 = lVar10 + 1;
        piVar7 = piVar7 + 1;
        lVar8 = -1;
        iVar9 = -1;
      } while (iVar6 < (int)(*(longlong *)(param_1 + 0x58) - *(longlong *)(param_1 + 0x50) >> 2));
    }
    lVar10 = FUN_180002910();
    plVar2 = *(longlong **)(lVar10 + 0x10);
    lVar10 = *(longlong *)(lVar10 + 8);
    if (plVar2 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar2 + 1) = (int)plVar2[1] + 1;
      UNLOCK();
    }
    if (lVar10 == 0) {
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar2 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar7 = (int *)((longlong)plVar2 + 0xc);
          *piVar7 = *piVar7 + -1;
          UNLOCK();
          if (*piVar7 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar10 + 0x40);
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar2 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar7 = (int *)((longlong)plVar2 + 0xc);
          *piVar7 = *piVar7 + -1;
          UNLOCK();
          if (*piVar7 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
      uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff90 >> 0x20);
      if (iVar6 < 1) {
        uVar4 = FUN_180002910();
        in_stack_ffffffffffffff90 = CONCAT44(uVar13,iVar9);
        FUN_180002af0(uVar4,0,"[%s@%d] pop buffer from Pool, Get buffer index[%d]",
                      "CMemPool::PopMemFromPool",0x84,in_stack_ffffffffffffff90);
      }
    }
    uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff90 >> 0x20);
    uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
    if (iVar9 == -1) {
      lVar8 = FUN_18002d2c0();
      cVar3 = FUN_180002bf0(3);
      if (cVar3 == '\0') {
        return lVar8;
      }
      uVar4 = FUN_180002910();
      uVar14 = CONCAT44(uVar12,0xffffffff);
      pcVar11 = 
      "[%s@%d] 222pop buffer from Pool,want buffer size[%d]---Index[%d],this[%p].pBufTemp[%p]";
      uVar12 = 0x88;
      goto LAB_18002d068;
    }
    lVar5 = FUN_18002d380(param_1);
    lVar10 = FUN_180002910();
    plVar2 = *(longlong **)(lVar10 + 0x10);
    lVar10 = *(longlong *)(lVar10 + 8);
    if (plVar2 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar2 + 1) = (int)plVar2[1] + 1;
      UNLOCK();
    }
    if (lVar10 == 0) {
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar2 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar7 = (int *)((longlong)plVar2 + 0xc);
          *piVar7 = *piVar7 + -1;
          UNLOCK();
          if (*piVar7 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar10 + 0x40);
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar2 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar7 = (int *)((longlong)plVar2 + 0xc);
          *piVar7 = *piVar7 + -1;
          UNLOCK();
          if (*piVar7 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
      if (iVar6 < 1) {
        uVar4 = FUN_180002910();
        in_stack_ffffffffffffff90 = lVar5;
        FUN_180002af0(uVar4,0,"[%s@%d] pop buffer from Pool, GetCanUsedBufByIndex ret, pBufTemp[%p]"
                      ,"CMemPool::PopMemFromPool",0x8d,lVar5);
      }
    }
    uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff90 >> 0x20);
    uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
    if (lVar5 != 0) {
      return lVar5;
    }
    lVar10 = *(longlong *)(param_1 + 0x58) - *(longlong *)(param_1 + 0x50) >> 2;
    if (iVar9 + 1 == (int)lVar10) {
      lVar8 = FUN_18002d2c0(lVar10,param_2,param_3);
      cVar3 = FUN_180002bf0(3);
      if (cVar3 != '\0') {
        uVar4 = FUN_180002910();
        uVar14 = CONCAT44(uVar12,iVar9);
        pcVar11 = 
        "[%s@%d] xxxpop buffer from Pool,want buffer size[%d]---Index[%d],this[%p],pBufTemp[%p]";
        uVar12 = 0x97;
LAB_18002d068:
        FUN_180002af0(uVar4,3,pcVar11,"CMemPool::PopMemFromPool",uVar12,CONCAT44(uVar13,param_2),
                      uVar14,param_1,lVar8);
      }
      return lVar8;
    }
    lVar10 = FUN_180002910();
    plVar2 = *(longlong **)(lVar10 + 0x10);
    lVar10 = *(longlong *)(lVar10 + 8);
    if (plVar2 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar2 + 1) = (int)plVar2[1] + 1;
      UNLOCK();
    }
    if (lVar10 == 0) {
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar2 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar7 = (int *)((longlong)plVar2 + 0xc);
          *piVar7 = *piVar7 + -1;
          UNLOCK();
          if (*piVar7 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
            Sleep(0);
            goto LAB_18002cd20;
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar10 + 0x40);
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar2 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar7 = (int *)((longlong)plVar2 + 0xc);
          *piVar7 = *piVar7 + -1;
          UNLOCK();
          if (*piVar7 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
      uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff90 >> 0x20);
      if (iVar6 < 4) {
        uVar4 = FUN_180002910();
        in_stack_ffffffffffffff98 = 0;
        in_stack_ffffffffffffff90 = CONCAT44(uVar13,iVar9);
        FUN_180002af0(uVar4,3,"[%s@%d] nnnnnn here index[%d],pBufTemp[%p]",
                      "CMemPool::PopMemFromPool",0x9e,in_stack_ffffffffffffff90,0);
      }
    }
    Sleep(0);
  } while( true );
}

