// rea decompile_all
// name: FUN_1800316e0
// address: 0x1800316e0
// body: available
// range: 0x1800316e0-0x1800319d7 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_1800316e0(longlong param_1,longlong param_2)

{
  int *piVar1;
  undefined2 uVar2;
  undefined2 uVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar9;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  if (param_2 == 0) {
    cVar5 = FUN_180002bf0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,4,"[%s@%d] pIocpObj is null","ProcRecvClientData",CONCAT44(uVar9,0x17));
    }
    return 0xffffffff;
  }
  plVar4 = *(longlong **)(param_2 + 0xc0);
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    piVar1 = (int *)((longlong)plVar4 + 0x1e4);
    iVar6 = *piVar1;
    *piVar1 = *piVar1;
    UNLOCK();
    if (iVar6 != 1) {
      LOCK();
      piVar1 = (int *)((longlong)plVar4 + 0x1e4);
      iVar6 = *piVar1;
      *piVar1 = *piVar1;
      UNLOCK();
      if (iVar6 != 0) {
        cVar5 = FUN_180002bf0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_180002910();
          FUN_180002af0(uVar7,4,"[%s@%d] pCommObj recv exit signal","ProcRecvClientData",
                        CONCAT44(uVar9,0x28));
        }
        return 0xffffffff;
      }
      LOCK();
      *(undefined4 *)((longlong)plVar4 + 0x1e4) = 2;
      UNLOCK();
      uVar7 = *(undefined8 *)(param_2 + 0x40);
      switch(*(undefined2 *)(param_1 + 0x10)) {
      case 1:
      case 5:
      case 7:
        cVar5 = FUN_180002bf0(2);
        if (cVar5 != '\0') {
          uVar3 = *(undefined2 *)(param_1 + 0x16);
          uVar2 = *(undefined2 *)(param_1 + 0x10);
          uVar8 = FUN_180002910();
          FUN_180002af0(uVar8,2,"[%s@%d] Recv client Register,Type[%d],hClientSocket[%d],pid[%d] ",
                        "ProcRecvClientData",CONCAT44(uVar9,0x35),uVar2,uVar7,uVar3);
        }
        iVar6 = (**(code **)(*plVar4 + 0x88))
                          (plVar4,param_1,*(undefined8 *)(param_2 + 0x18),
                           *(undefined4 *)(param_2 + 0x24),uVar7);
        if (iVar6 == 0) {
          FUN_180033360(plVar4,uVar7);
        }
        break;
      case 2:
      case 6:
      case 8:
        (**(code **)(*plVar4 + 0x90))
                  (plVar4,param_1,*(undefined8 *)(param_2 + 0x18),*(undefined4 *)(param_2 + 0x24),
                   uVar7);
        break;
      case 3:
        (**(code **)(*plVar4 + 0x98))
                  (plVar4,*(undefined8 *)(param_2 + 0x18),*(int *)(param_2 + 0xc) + -0x18,uVar7);
        break;
      case 4:
        (**(code **)(*plVar4 + 0xa0))
                  (plVar4,*(undefined8 *)(param_2 + 0x18),*(int *)(param_2 + 0xc) + -0x18,uVar7);
        break;
      case 9:
        break;
      case 10:
        (**(code **)(*plVar4 + 0x78))(plVar4,param_1,param_2);
        break;
      default:
        cVar5 = FUN_180002bf0(4);
        if (cVar5 != '\0') {
          uVar3 = *(undefined2 *)(param_1 + 0x10);
          uVar7 = FUN_180002910();
          FUN_180002af0(uVar7,4,"[%s@%d] not support cmd type[%d]","ProcRecvClientData",
                        CONCAT44(uVar9,0x4e),uVar3);
        }
      }
      LOCK();
      piVar1 = (int *)((longlong)plVar4 + 0x1e4);
      iVar6 = *piVar1;
      *piVar1 = *piVar1;
      UNLOCK();
      if (iVar6 == 1) {
        plVar4 = plVar4 + 0x3d;
        if ((*plVar4 != 0) && (plVar4 != (longlong *)0x0)) {
          ReleaseSemaphore((HANDLE)*plVar4,1,(LPLONG)0x0);
          return 0;
        }
      }
      else {
        LOCK();
        *(undefined4 *)((longlong)plVar4 + 0x1e4) = 0;
        UNLOCK();
      }
    }
    return 0;
  }
  cVar5 = FUN_180002bf0(4);
  if (cVar5 != '\0') {
    uVar7 = FUN_180002910();
    FUN_180002af0(uVar7,4,"[%s@%d] pCommObj is null","ProcRecvClientData",CONCAT44(uVar9,0x1e));
  }
  return 0xffffffff;
}

