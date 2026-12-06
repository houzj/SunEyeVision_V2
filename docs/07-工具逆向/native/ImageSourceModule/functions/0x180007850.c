// rea decompile_all
// name: FUN_180007850
// address: 0x180007850
// body: available
// range: 0x180007850-0x180007c77 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


DWORD FUN_180007850(longlong param_1,char *param_2,longlong param_3,longlong *param_4)

{
  int *piVar1;
  char cVar2;
  char cVar3;
  int iVar4;
  DWORD DVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  char *pcVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong lVar13;
  uint local_68 [2];
  uint *local_60;
  longlong *local_58;
  undefined8 local_50;
  longlong *local_48;
  longlong *plStack_40;
  
  local_50 = 0xfffffffffffffffe;
  local_68[0] = 0xffffffff;
  if (param_2 == (char *)0x0) {
    DVar5 = 0xe0000001;
  }
  else {
    DVar5 = 0;
    iVar4 = sscanf_s(param_2,"{%d-%d-*}");
    if (iVar4 != 2) {
      cVar3 = HSlog_ShouldLog(4);
      if (cVar3 != '\0') {
        if ((DAT_18003cf00 & 1) == 0) {
          DAT_18003cf00 = DAT_18003cf00 | 1;
          FUN_180001360();
          atexit(FUN_18002cbc0);
        }
        puVar8 = &DAT_18003cee0;
        if (0xf < DAT_18003cef8) {
          puVar8 = DAT_18003cee0;
        }
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] %s parse fail",puVar8,0xffffffff,
                       "CModuleSharedMemoryBase::ParseSharedName",0x17c,param_2);
      }
      DVar5 = 0xe0000018;
    }
    if (DVar5 == 0) {
      plVar6 = *(longlong **)(param_1 + 0x70);
      cVar3 = *(char *)(plVar6[1] + 0x19);
      plVar12 = plVar6;
      plVar11 = (longlong *)plVar6[1];
      while (cVar3 == '\0') {
        if ((int)plVar11[4] < (int)local_68[0]) {
          plVar9 = (longlong *)plVar11[2];
          plVar11 = plVar12;
        }
        else {
          plVar9 = (longlong *)*plVar11;
        }
        plVar12 = plVar11;
        plVar11 = plVar9;
        cVar3 = *(char *)((longlong)plVar9 + 0x19);
      }
      if ((plVar12 == plVar6) || ((int)local_68[0] < (int)plVar12[4])) {
        local_60 = local_68;
        plVar6 = FUN_180009c50((undefined8 *)(param_1 + 0x70),(ulonglong)local_68[0],&local_60);
        FUN_180009cd0((longlong *)(param_1 + 0x70),&local_58,plVar12,(int *)(plVar6 + 4),plVar6);
        plVar12 = local_58;
      }
      local_48 = (longlong *)0x0;
      plStack_40 = (longlong *)0x0;
      puVar8 = *(undefined8 **)plVar12[5];
      do {
        if (puVar8 == (undefined8 *)plVar12[5]) {
LAB_180007ba8:
          DVar5 = 0xe0000007;
          plVar6 = plStack_40;
LAB_180007bad:
          plVar12 = plStack_40;
          if (plVar6 == (longlong *)0x0) {
            return DVar5;
          }
          LOCK();
          plVar6 = plVar6 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)*plVar6 != 0) {
            return DVar5;
          }
          (**(code **)*plStack_40)(plStack_40);
          LOCK();
          piVar1 = (int *)((longlong)plVar12 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 != 0) {
            return DVar5;
          }
          (**(code **)(*plStack_40 + 8))();
          return DVar5;
        }
        pcVar10 = (char *)(puVar8[2] + 0x14);
        lVar13 = (longlong)param_2 - (longlong)pcVar10;
        do {
          cVar3 = *pcVar10;
          cVar2 = pcVar10[lVar13];
          if (cVar3 != cVar2) break;
          pcVar10 = pcVar10 + 1;
        } while (cVar2 != '\0');
        if (cVar3 == cVar2) {
          plVar6 = (longlong *)puVar8[3];
          plVar12 = (longlong *)puVar8[2];
          if (plVar6 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar6 + 1) = (int)plVar6[1] + 1;
            UNLOCK();
          }
          local_48 = plVar12;
          plStack_40 = plVar6;
          if (plVar12 != (longlong *)0x0) {
            if ((ulonglong)*(uint *)(plVar12 + 2) < param_3 + 0x80U) {
              DVar5 = FUN_180008290(param_3 + 0x80U,0xffffffff,plVar12);
              if (DVar5 != 0) {
                cVar3 = HSlog_ShouldLog(4);
                if (cVar3 != '\0') {
                  if ((DAT_18003cf00 & 1) == 0) {
                    DAT_18003cf00 = DAT_18003cf00 | 1;
                    FUN_180001360();
                    atexit(FUN_18002cbc0);
                  }
                  puVar8 = &DAT_18003cee0;
                  if (0xf < DAT_18003cef8) {
                    puVar8 = DAT_18003cee0;
                  }
                  HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Close mapping %s fail",puVar8,
                                 0xffffffff,"CModuleSharedMemoryBase::ReuseSharedMemory",0xc2,
                                 param_2);
                }
                goto LAB_180007bad;
              }
              *(int *)(plVar12 + 2) = (int)param_3;
              uVar7 = FUN_180007f30(param_1,0xffffffff,plVar12);
              DVar5 = (DWORD)uVar7;
              if (DVar5 != 0) {
                cVar3 = HSlog_ShouldLog(4);
                if (cVar3 != '\0') {
                  puVar8 = FUN_180001320();
                  if (0xf < (ulonglong)puVar8[3]) {
                    puVar8 = (undefined8 *)*puVar8;
                  }
                  HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Create mapping %s fail",puVar8,
                                 0xffffffff,"CModuleSharedMemoryBase::ReuseSharedMemory",0xca,
                                 param_2);
                }
                goto LAB_180007bad;
              }
            }
            plVar11 = (longlong *)*plVar12;
            *plVar11 = param_3;
            *(undefined4 *)(plVar11 + 10) = 0;
            *param_4 = *plVar12 + 0x80;
            if (plVar6 == (longlong *)0x0) {
              return 0;
            }
            LOCK();
            plVar12 = plVar6 + 1;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            if ((int)*plVar12 != 0) {
              return 0;
            }
            (**(code **)*plVar6)(plVar6);
            LOCK();
            piVar1 = (int *)((longlong)plVar6 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 != 0) {
              return 0;
            }
            (**(code **)(*plVar6 + 8))(plVar6);
            return 0;
          }
          goto LAB_180007ba8;
        }
        puVar8 = (undefined8 *)*puVar8;
      } while( true );
    }
  }
  cVar3 = HSlog_ShouldLog(4);
  if (cVar3 != '\0') {
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    puVar8 = &DAT_18003cee0;
    if (0xf < DAT_18003cef8) {
      puVar8 = DAT_18003cee0;
    }
    HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Parse shared name %s fail",puVar8,0xffffffff,
                   "CModuleSharedMemoryBase::ReuseSharedMemory",0xd7,param_2);
  }
  return DVar5;
}

