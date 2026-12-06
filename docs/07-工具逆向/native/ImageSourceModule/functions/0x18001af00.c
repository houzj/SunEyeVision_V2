// rea decompile_all
// name: CMyAlgorithmManager::AddShareMemoryImgToList
// address: 0x18001af00
// body: available
// range: 0x18001af00-0x18001beea inclusive
// range: 0x18001bef0-0x18001c0c4 inclusive
// range: 0x18001c0c6-0x18001c24b inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18001c0c0 to 0x180029aa4 MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */
/* public: int __cdecl CMyAlgorithmManager::AddShareMemoryImgToList(char const * __ptr64) __ptr64 */

int __thiscall CMyAlgorithmManager::AddShareMemoryImgToList(CMyAlgorithmManager *this,char *param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  uint uVar7;
  undefined8 *puVar8;
  ULONG_PTR *pUVar9;
  longlong *plVar10;
  char *pcVar11;
  longlong lVar12;
  undefined8 uVar13;
  ULONG_PTR *pUVar14;
  PRTL_CRITICAL_SECTION_DEBUG p_Var15;
  DWORD *_Src;
  PRTL_CRITICAL_SECTION_DEBUG p_Var16;
  ulonglong uVar17;
  PRTL_CRITICAL_SECTION_DEBUG p_Var18;
  undefined8 **ppuVar19;
  ulonglong uVar20;
  undefined1 auStackY_178 [32];
  PRTL_CRITICAL_SECTION_DEBUG local_138;
  PRTL_CRITICAL_SECTION_DEBUG p_Stack_130;
  undefined8 local_128;
  char local_120;
  int local_11c;
  LPCRITICAL_SECTION local_118;
  undefined8 local_110;
  undefined8 local_108;
  undefined8 local_100;
  int local_f8;
  longlong *local_f0;
  longlong *plStack_e8;
  undefined8 local_e0;
  uchar *local_d8;
  int local_d0;
  ulonglong local_c8 [2];
  undefined8 local_b8;
  undefined8 local_b0;
  undefined8 local_a8;
  ulonglong local_a0 [2];
  undefined8 local_90;
  ulonglong local_88;
  PRTL_CRITICAL_SECTION_DEBUG local_80;
  PRTL_CRITICAL_SECTION_DEBUG p_Stack_78;
  undefined8 local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
                    /* 0x1af00  6  ?AddShareMemoryImgToList@CMyAlgorithmManager@@QEAAHPEBD@Z */
  local_a8 = 0xfffffffffffffffe;
  local_40 = DAT_18003c000 ^ (ulonglong)auStackY_178;
  if (param_1 == (char *)0x0) {
    cVar3 = HSlog_ShouldLog(4);
    if (cVar3 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      ppuVar19 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        ppuVar19 = (undefined8 **)DAT_18003cee0;
      }
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] CopyFileFunction fail, param error.",ppuVar19,
                     *(undefined4 *)(this + 0x24938));
    }
    return -0x1fffffff;
  }
  local_48 = 0xf;
  uVar20 = 0;
  local_50 = 0;
  local_60 = 0;
  FUN_180001aa0((ulonglong *)&local_60,&DAT_18002d7f2,0);
  local_d0 = 0;
  local_f0 = (longlong *)0x0;
  plStack_e8 = (longlong *)0x0;
  local_e0 = 0;
  local_88 = 0xf;
  local_90 = 0;
  local_a0[0]._0_1_ = '\0';
  uVar17 = 0xffffffffffffffff;
  if (*param_1 != '\0') {
    uVar20 = 0xffffffffffffffff;
    do {
      uVar20 = uVar20 + 1;
    } while (param_1[uVar20] != '\0');
  }
  FUN_180001aa0(local_a0,param_1,uVar20);
  StringSplitVector(this,local_a0,&DAT_18002ec98,&local_f0);
  plVar10 = plStack_e8;
  plVar2 = local_f0;
  local_d8 = (uchar *)((longlong)plStack_e8 - (longlong)local_f0 >> 5);
  if (local_d8 < (uchar *)0x2) {
    cVar3 = HSlog_ShouldLog(4);
    if (cVar3 != '\0') {
      puVar8 = FUN_180001320();
      if (0xf < (ulonglong)puVar8[3]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Message parse fail, 4 != num[%d]",puVar8,
                     *(undefined4 *)(this + 0x24938));
    }
    iVar4 = -0x1ffffef7;
    plVar1 = plVar2;
    if (plVar2 != (longlong *)0x0) {
      for (; plVar1 != plVar10; plVar1 = plVar1 + 4) {
        if (0xf < (ulonglong)plVar1[3]) {
          operator_delete((void *)*plVar1);
        }
        plVar1[3] = 0xf;
        plVar1[2] = 0;
        *(undefined1 *)plVar1 = 0;
      }
      operator_delete(plVar2);
    }
  }
  else {
    local_138 = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
    p_Stack_130 = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
    local_128 = 0;
    local_88 = 0xf;
    local_90 = 0;
    local_a0[0]._0_1_ = '\0';
    FUN_180001ce0((longlong *)local_a0,local_f0,0,0xffffffffffffffff);
    StringSplitVector(this,local_a0,&DAT_180030adc,&local_138);
    p_Var16 = local_138;
    local_80 = p_Stack_130;
    if (((longlong)p_Stack_130 - (longlong)local_138 & 0xffffffffffffffe0U) == 0x40) {
      pUVar14 = (ULONG_PTR *)&local_138->EntryCount;
      lVar12._0_2_ = local_138[1].Type;
      lVar12._2_2_ = local_138[1].CreatorBackTraceIndex;
      lVar12._4_4_ = *(undefined4 *)&local_138[1].field_0x4;
      pUVar9 = pUVar14;
      if ((_RTL_CRITICAL_SECTION *)0xf < local_138[1].CriticalSection) {
        pUVar9 = (ULONG_PTR *)*pUVar14;
      }
      if ((ulonglong)(lVar12 != 0) == 0) {
        uVar7 = 0;
      }
      else {
        uVar7 = memcmp(pUVar9,&DAT_1800300f8,(ulonglong)(lVar12 != 0));
        lVar12._0_2_ = p_Var16[1].Type;
        lVar12._2_2_ = p_Var16[1].CreatorBackTraceIndex;
        lVar12._4_4_ = *(undefined4 *)&p_Var16[1].field_0x4;
      }
      if (uVar7 == 0) {
        if (lVar12 != 0) {
          uVar7 = (uint)(lVar12 != 1);
          goto LAB_18001b2f3;
        }
LAB_18001b2fb:
        local_118 = *(LPCRITICAL_SECTION *)(p_Var16 + 1);
        pUVar9 = pUVar14;
        if ((_RTL_CRITICAL_SECTION *)0xf < p_Var16[1].CriticalSection) {
          pUVar9 = (ULONG_PTR *)*pUVar14;
        }
        if ((ulonglong)(local_118 != (LPCRITICAL_SECTION)0x0) == 0) {
          uVar7 = 0;
        }
        else {
          uVar7 = memcmp(pUVar9,&DAT_180030b1c,(ulonglong)(local_118 != (LPCRITICAL_SECTION)0x0));
        }
        if (uVar7 == 0) {
          if (local_118 != (LPCRITICAL_SECTION)0x0) {
            uVar7 = (uint)(local_118 != (LPCRITICAL_SECTION)0x1);
            goto LAB_18001b350;
          }
        }
        else {
LAB_18001b350:
          if (uVar7 == 0) goto LAB_18001b8c4;
        }
        uVar17._0_2_ = p_Var16[1].Type;
        uVar17._2_2_ = p_Var16[1].CreatorBackTraceIndex;
        uVar17._4_4_ = *(undefined4 *)&p_Var16[1].field_0x4;
        uVar17 = FUN_180025820(pUVar14,local_118,uVar17,&DAT_18002ee34,1);
        if ((int)uVar17 != 0) {
          cVar3 = HSlog_ShouldLog(4);
          if (cVar3 != '\0') {
            puVar8 = FUN_180001320();
            puVar8 = FUN_180001bd0(puVar8);
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Message parse fail, [%s]",puVar8,
                           *(undefined4 *)(this + 0x24938));
          }
          iVar4 = -0x1ffffef7;
LAB_18001b82b:
          thunk_FUN_180025df0(&local_138);
          thunk_FUN_180025df0(&local_f0);
          FUN_180001a60((undefined8 *)&local_60);
          goto LAB_18001c196;
        }
        if (local_d8 == (uchar *)0x2) {
          local_100 = 0xf;
          local_108 = 0;
          local_118 = (LPCRITICAL_SECTION)((ulonglong)local_118 & 0xffffffffffffff00);
          FUN_180001ce0((longlong *)&local_118,plVar2 + 4,0,0xffffffffffffffff);
          StringSplitVector(this,&local_118,&DAT_180030adc,&local_138);
          if ((ulonglong)((longlong)p_Stack_130 - (longlong)local_138 >> 5) < 2) {
            cVar3 = HSlog_ShouldLog(4);
            if (cVar3 == '\0') goto LAB_18001b3d8;
            puVar8 = FUN_180001320();
            if (0xf < (ulonglong)puVar8[3]) {
              puVar8 = (undefined8 *)*puVar8;
            }
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Message parse fail, [%s]",puVar8,
                           *(undefined4 *)(this + 0x24938));
            iVar4 = -0x1ffffef7;
          }
          else {
            plVar10 = FUN_180002150(plVar2 + 4,0,10);
            local_88 = 0xf;
            local_90 = 0;
            local_a0[0]._0_1_ = '\0';
            FUN_180001ce0((longlong *)local_a0,plVar10,0,0xffffffffffffffff);
            iVar4 = local_d0;
            iVar5 = local_d0;
            iVar6 = local_d0;
            if (((longlong)p_Stack_130 - (longlong)local_138 & 0xffffffffffffffe0U) != 0xa0) {
LAB_18001b7d4:
              local_80 = (PRTL_CRITICAL_SECTION_DEBUG)(this + 0x259b8);
              p_Stack_78 = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
              if (local_80 != (PRTL_CRITICAL_SECTION_DEBUG)0x0) {
                FUN_18000c6f0(&local_80,(LPCRITICAL_SECTION)local_80);
              }
              pcVar11 = (char *)FUN_180001bd0(local_a0);
              iVar4 = ConvertFileImage(this,iVar4,iVar5,iVar6,pcVar11);
              if (iVar4 == 0) {
                FUN_18000c790(&local_80);
                FUN_180001a60(local_a0);
LAB_18001c205:
                thunk_FUN_180025df0(&local_138);
                thunk_FUN_180025df0(&local_f0);
                FUN_180001a60((undefined8 *)&local_60);
                return 0;
              }
              FUN_18000c790(&local_80);
              FUN_180001a60(local_a0);
              goto LAB_18001b82b;
            }
            FUN_180024da0(&local_138);
            local_100 = 0xf;
            local_108 = 0;
            local_118 = (LPCRITICAL_SECTION)((ulonglong)local_118 & 0xffffffffffffff00);
            FUN_180001ce0((longlong *)&local_118,plVar2 + 8,0,0xffffffffffffffff);
            StringSplitVector(this,&local_118,&DAT_180030adc,&local_138);
            if (((longlong)p_Stack_130 - (longlong)local_138 & 0xffffffffffffffe0U) == 0x40) {
              pUVar14 = (ULONG_PTR *)&local_138->EntryCount;
              if ((_RTL_CRITICAL_SECTION *)0xf < local_138[1].CriticalSection) {
                pUVar14 = (ULONG_PTR *)*pUVar14;
              }
              iVar4 = atoi((char *)pUVar14);
              *(int *)(this + 0x25a20) = iVar4;
              FUN_180024da0(&local_138);
              local_100 = 0xf;
              local_108 = 0;
              local_118 = (LPCRITICAL_SECTION)((ulonglong)local_118 & 0xffffffffffffff00);
              FUN_180001ce0((longlong *)&local_118,plVar2 + 0xc,0,0xffffffffffffffff);
              StringSplitVector(this,&local_118,&DAT_180030adc,&local_138);
              if (((longlong)p_Stack_130 - (longlong)local_138 & 0xffffffffffffffe0U) == 0x40) {
                pUVar14 = (ULONG_PTR *)&local_138->EntryCount;
                if ((_RTL_CRITICAL_SECTION *)0xf < local_138[1].CriticalSection) {
                  pUVar14 = (ULONG_PTR *)*pUVar14;
                }
                iVar5 = atoi((char *)pUVar14);
                *(int *)(this + 0x25a24) = iVar5;
                FUN_180024da0(&local_138);
                local_100 = 0xf;
                local_108 = 0;
                local_118 = (LPCRITICAL_SECTION)((ulonglong)local_118 & 0xffffffffffffff00);
                FUN_180001ce0((longlong *)&local_118,plVar2 + 0x10,0,0xffffffffffffffff);
                StringSplitVector(this,&local_118,&DAT_180030adc,&local_138);
                if (((longlong)p_Stack_130 - (longlong)local_138 & 0xffffffffffffffe0U) != 0x40) {
                  uVar13 = 4;
                  cVar3 = HSlog_ShouldLog();
                  if (cVar3 != '\0') {
                    puVar8 = FUN_180001320();
                    if (0xf < (ulonglong)puVar8[3]) {
                      puVar8 = (undefined8 *)*puVar8;
                    }
                    uVar13 = 4;
                    HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Message parse fail, 2 != num[%d]",
                                   puVar8,*(undefined4 *)(this + 0x24938));
                  }
                  iVar4 = -0x1ffffef7;
                  if (0xf < local_88) {
                    FUN_180002340(uVar13,(void *)CONCAT71(local_a0[0]._1_7_,(char)local_a0[0]));
                  }
                  local_88 = 0xf;
                  FUN_180001e10((longlong *)local_a0,0);
                  goto LAB_18001b82b;
                }
                puVar8 = (undefined8 *)FUN_180024cc0((longlong *)&local_138,1);
                pcVar11 = (char *)FUN_180001bd0(puVar8);
                iVar6 = atoi(pcVar11);
                goto LAB_18001b7d4;
              }
              cVar3 = HSlog_ShouldLog(4);
              if (cVar3 != '\0') {
                puVar8 = FUN_180001320();
                if (0xf < (ulonglong)puVar8[3]) {
                  puVar8 = (undefined8 *)*puVar8;
                }
                goto LAB_18001b584;
              }
            }
            else {
              cVar3 = HSlog_ShouldLog(4);
              if (cVar3 != '\0') {
                puVar8 = FUN_180001320();
                if (0xf < (ulonglong)puVar8[3]) {
                  puVar8 = (undefined8 *)*puVar8;
                }
LAB_18001b584:
                HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Message parse fail, 2 != num[%d]",puVar8,
                               *(undefined4 *)(this + 0x24938));
              }
            }
            iVar4 = -0x1ffffef7;
            if (0xf < local_88) {
              operator_delete((void *)CONCAT71(local_a0[0]._1_7_,(char)local_a0[0]));
            }
            local_88 = 0xf;
            local_90 = 0;
            local_a0[0]._0_1_ = '\0';
          }
        }
        else {
          cVar3 = HSlog_ShouldLog(4);
          if (cVar3 != '\0') {
            puVar8 = FUN_180001320();
            if (0xf < (ulonglong)puVar8[3]) {
              puVar8 = (undefined8 *)*puVar8;
            }
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Message parse fail, 2 != num[%d][%s]",puVar8,
                           *(undefined4 *)(this + 0x24938));
          }
LAB_18001b3d8:
          iVar4 = -0x1ffffef7;
        }
      }
      else {
LAB_18001b2f3:
        if (uVar7 != 0) goto LAB_18001b2fb;
LAB_18001b8c4:
        local_118 = *(LPCRITICAL_SECTION *)(p_Var16 + 1);
        if ((_RTL_CRITICAL_SECTION *)0xf < p_Var16[1].CriticalSection) {
          pUVar14 = (ULONG_PTR *)*pUVar14;
        }
        if ((ulonglong)(local_118 != (LPCRITICAL_SECTION)0x0) == 0) {
          uVar7 = 0;
        }
        else {
          uVar7 = memcmp(pUVar14,&DAT_180030b1c,(ulonglong)(local_118 != (LPCRITICAL_SECTION)0x0));
        }
        if (uVar7 == 0) {
          if (local_118 == (LPCRITICAL_SECTION)0x0) {
            uVar7 = 0xffffffff;
          }
          else {
            uVar7 = (uint)(local_118 != (LPCRITICAL_SECTION)0x1);
          }
        }
        local_120 = uVar7 == 0;
        if (local_d8 != (uchar *)0x5) {
          cVar3 = HSlog_ShouldLog(4);
          if (cVar3 != '\0') {
            puVar8 = FUN_180001320();
            if (0xf < (ulonglong)puVar8[3]) {
              puVar8 = (undefined8 *)*puVar8;
            }
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Message parse fail, 5 != num[%d][%s]",puVar8,
                           *(undefined4 *)(this + 0x24938));
          }
          p_Var15 = p_Stack_130;
          iVar4 = -0x1ffffef7;
          p_Var16 = local_138;
          if (local_138 != (PRTL_CRITICAL_SECTION_DEBUG)0x0) {
            for (; p_Var16 != p_Var15; p_Var16 = (PRTL_CRITICAL_SECTION_DEBUG)&p_Var16->EntryCount)
            {
              if ((_LIST_ENTRY *)0xf < (p_Var16->ProcessLocksList).Blink) {
                operator_delete(*(PRTL_CRITICAL_SECTION_DEBUG *)&p_Var16->Type);
              }
              (p_Var16->ProcessLocksList).Blink = (_LIST_ENTRY *)0xf;
              (p_Var16->ProcessLocksList).Flink = (_LIST_ENTRY *)0x0;
              *(undefined1 *)&p_Var16->Type = 0;
            }
            operator_delete(local_138);
            local_138 = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
            p_Stack_130 = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
            local_128 = 0;
          }
          plVar1 = plVar2;
          if (plVar2 != (longlong *)0x0) {
            for (; plVar1 != plVar10; plVar1 = plVar1 + 4) {
              if (0xf < (ulonglong)plVar1[3]) {
                operator_delete((void *)*plVar1);
              }
              plVar1[3] = 0xf;
              plVar1[2] = 0;
              *(undefined1 *)plVar1 = 0;
            }
            operator_delete(plVar2);
          }
          goto LAB_18001c185;
        }
        lpCriticalSection = (LPCRITICAL_SECTION)(this + 0x259b8);
        local_110 = 0;
        p_Var15 = p_Var16;
        local_118 = lpCriticalSection;
        p_Var18 = local_80;
        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(lpCriticalSection);
          p_Var16 = local_138;
          p_Var15 = local_138;
          p_Var18 = p_Stack_130;
        }
        for (; p_Var16 != p_Var18; p_Var16 = (PRTL_CRITICAL_SECTION_DEBUG)&p_Var16->EntryCount) {
          if ((_LIST_ENTRY *)0xf < (p_Var16->ProcessLocksList).Blink) {
            operator_delete(*(PRTL_CRITICAL_SECTION_DEBUG *)&p_Var16->Type);
          }
          (p_Var16->ProcessLocksList).Blink = (_LIST_ENTRY *)0xf;
          (p_Var16->ProcessLocksList).Flink = (_LIST_ENTRY *)0x0;
          *(undefined1 *)&p_Var16->Type = 0;
          p_Var15 = local_138;
        }
        local_68 = 0xf;
        local_70 = 0;
        local_80 = (PRTL_CRITICAL_SECTION_DEBUG)((ulonglong)local_80 & 0xffffffffffffff00);
        p_Stack_130 = p_Var15;
        FUN_180001ce0((longlong *)&local_80,plVar2 + 4,0,0xffffffffffffffff);
        StringSplitVector(this,&local_80,&DAT_180030adc,&local_138);
        if (((longlong)p_Stack_130 - (longlong)local_138 & 0xffffffffffffffe0U) == 0x40) {
          local_88 = 0xf;
          local_90 = 0;
          local_a0[0]._0_1_ = '\0';
          FUN_180001ce0((longlong *)local_a0,(longlong *)&local_138->EntryCount,0,0xffffffffffffffff
                       );
          std::_Container_base0::_Orphan_all((_Container_base0 *)&local_138);
          p_Var15 = p_Stack_130;
          for (p_Var16 = local_138; p_Var16 != p_Var15;
              p_Var16 = (PRTL_CRITICAL_SECTION_DEBUG)&p_Var16->EntryCount) {
            if ((_LIST_ENTRY *)0xf < (p_Var16->ProcessLocksList).Blink) {
              operator_delete(*(PRTL_CRITICAL_SECTION_DEBUG *)&p_Var16->Type);
            }
            (p_Var16->ProcessLocksList).Blink = (_LIST_ENTRY *)0xf;
            (p_Var16->ProcessLocksList).Flink = (_LIST_ENTRY *)0x0;
            *(undefined1 *)&p_Var16->Type = 0;
          }
          local_68 = 0xf;
          local_70 = 0;
          local_80 = (PRTL_CRITICAL_SECTION_DEBUG)((ulonglong)local_80 & 0xffffffffffffff00);
          p_Stack_130 = local_138;
          FUN_180001ce0((longlong *)&local_80,plVar2 + 8,0,0xffffffffffffffff);
          StringSplitVector(this,&local_80,&DAT_180030adc,&local_138);
          if (((longlong)p_Stack_130 - (longlong)local_138 & 0xffffffffffffffe0U) == 0x40) {
            pUVar14 = (ULONG_PTR *)&local_138->EntryCount;
            if ((_RTL_CRITICAL_SECTION *)0xf < local_138[1].CriticalSection) {
              pUVar14 = (ULONG_PTR *)*pUVar14;
            }
            iVar4 = atoi((char *)pUVar14);
            *(int *)(this + 0x25a20) = iVar4;
            local_f8 = iVar4;
            FUN_180024da0(&local_138);
            local_68 = 0xf;
            local_70 = 0;
            local_80 = (PRTL_CRITICAL_SECTION_DEBUG)((ulonglong)local_80 & 0xffffffffffffff00);
            FUN_180001ce0((longlong *)&local_80,plVar2 + 0xc,0,0xffffffffffffffff);
            StringSplitVector(this,&local_80,&DAT_180030adc,&local_138);
            if (((longlong)p_Stack_130 - (longlong)local_138 & 0xffffffffffffffe0U) != 0x40) {
              cVar3 = HSlog_ShouldLog(4);
              if (cVar3 != '\0') {
                puVar8 = FUN_180001320();
                if (0xf < (ulonglong)puVar8[3]) {
                  puVar8 = (undefined8 *)*puVar8;
                }
                goto LAB_18001bc61;
              }
              goto LAB_18001bc89;
            }
            pUVar14 = (ULONG_PTR *)&local_138->EntryCount;
            if ((_RTL_CRITICAL_SECTION *)0xf < local_138[1].CriticalSection) {
              pUVar14 = (ULONG_PTR *)*pUVar14;
            }
            iVar5 = atoi((char *)pUVar14);
            *(int *)(this + 0x25a24) = iVar5;
            local_11c = iVar5;
            FUN_180024da0(&local_138);
            local_68 = 0xf;
            local_70 = 0;
            local_80 = (PRTL_CRITICAL_SECTION_DEBUG)((ulonglong)local_80 & 0xffffffffffffff00);
            FUN_180001ce0((longlong *)&local_80,plVar2 + 0x10,0,0xffffffffffffffff);
            StringSplitVector(this,&local_80,&DAT_180030adc,&local_138);
            if (((longlong)p_Stack_130 - (longlong)local_138 & 0xffffffffffffffe0U) != 0x40) {
              cVar3 = HSlog_ShouldLog(4);
              if (cVar3 != '\0') {
                puVar8 = FUN_180001320();
                if (0xf < (ulonglong)puVar8[3]) {
                  puVar8 = (undefined8 *)*puVar8;
                }
                goto LAB_18001bc61;
              }
              goto LAB_18001bc89;
            }
            pUVar14 = (ULONG_PTR *)&local_138->EntryCount;
            if ((_RTL_CRITICAL_SECTION *)0xf < local_138[1].CriticalSection) {
              pUVar14 = (ULONG_PTR *)*pUVar14;
            }
            iVar6 = atoi((char *)pUVar14);
            if (local_120 == '\0') {
              pcVar11 = (char *)local_a0;
              if (0xf < local_88) {
                pcVar11 = (char *)CONCAT71(local_a0[0]._1_7_,(char)local_a0[0]);
              }
              local_68 = 0xf;
              local_70 = 0;
              local_80 = (PRTL_CRITICAL_SECTION_DEBUG)((ulonglong)local_80 & 0xffffffffffffff00);
              cVar3 = *pcVar11;
              uVar20 = 0;
              while (cVar3 != '\0') {
                uVar17 = uVar17 + 1;
                uVar20 = uVar17;
                cVar3 = pcVar11[uVar17];
              }
              FUN_180001aa0((ulonglong *)&local_80,pcVar11,uVar20);
              iVar4 = SharedMemory2Data(this,iVar4,iVar5,
                                        (basic_string<char,std::char_traits<char>,std::allocator<char>_>
                                         *)&local_80,*(uchar **)(this + 0x25a38),iVar6);
              if (0xf < local_68) {
                operator_delete(local_80);
              }
              if (iVar4 == 0) goto LAB_18001c1d2;
            }
            else {
              cVar3 = HSlog_ShouldLog(4);
              if (cVar3 != '\0') {
                puVar8 = FUN_180001320();
                if (0xf < (ulonglong)puVar8[3]) {
                  puVar8 = (undefined8 *)*puVar8;
                }
                HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] ThirdImageInfo datatype 2, address:[%s]",
                               puVar8,*(undefined4 *)(this + 0x24938));
              }
              local_80 = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
              p_Stack_78 = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
              local_70 = 0;
              FUN_180024da0(&local_80);
              pcVar11 = (char *)local_a0;
              if (0xf < local_88) {
                pcVar11 = (char *)CONCAT71(local_a0[0]._1_7_,(char)local_a0[0]);
              }
              local_b0 = 0xf;
              local_b8 = 0;
              local_c8[0]._0_1_ = 0;
              cVar3 = *pcVar11;
              uVar20 = 0;
              while (cVar3 != '\0') {
                uVar17 = uVar17 + 1;
                uVar20 = uVar17;
                cVar3 = pcVar11[uVar17];
              }
              FUN_180001aa0(local_c8,pcVar11,uVar20);
              iVar4 = StringSplitVector(this,local_c8,&DAT_180030ba4,&local_80);
              p_Var16 = local_80;
              if (((iVar4 != 0) || (local_80 == p_Stack_78)) ||
                 ((ulonglong)((longlong)p_Stack_78 - (longlong)local_80 >> 5) < 2)) {
                cVar3 = HSlog_ShouldLog(4);
                if (cVar3 != '\0') {
                  puVar8 = FUN_180001320();
                  if (0xf < (ulonglong)puVar8[3]) {
                    puVar8 = (undefined8 *)*puVar8;
                  }
                  HSlog_LogPrint(4,
                                 "[%s] [ModuId:%d] [%s@%d] ThirdImageInfo: [%s] split string fail.",
                                 puVar8,*(undefined4 *)(this + 0x24938));
                }
                local_11c = -0x1fffffe9;
                    /* WARNING: Subroutine does not return */
                _CxxThrowException(&local_11c,(ThrowInfo *)&DAT_180038fb8);
              }
              p_Var15 = local_80;
              if ((_LIST_ENTRY *)0xf < (local_80->ProcessLocksList).Blink) {
                p_Var15 = *(PRTL_CRITICAL_SECTION_DEBUG *)&local_80->Type;
              }
              iVar4 = atoi((char *)p_Var15);
              local_d8 = (uchar *)0x0;
              _Src = &p_Var16->EntryCount;
              if ((_RTL_CRITICAL_SECTION *)0xf < p_Var16[1].CriticalSection) {
                _Src = *(DWORD **)_Src;
              }
              sscanf_s((char *)_Src,"%p",&local_d8);
              iVar4 = ConvertDataImage(this,local_f8,local_11c,iVar6,local_d8,iVar4);
              if (iVar4 == 0) {
                cVar3 = HSlog_ShouldLog(4);
                if (cVar3 != '\0') {
                  puVar8 = FUN_180001320();
                  if (0xf < (ulonglong)puVar8[3]) {
                    puVar8 = (undefined8 *)*puVar8;
                  }
                  HSlog_LogPrint(4,
                                 "[%s] [ModuId:%d] [%s@%d] ThirdImageInfo datatype 2, ConvertDataImage succeed"
                                 ,puVar8,*(undefined4 *)(this + 0x24938));
                }
                FUN_180025df0(&local_80);
LAB_18001c1d2:
                if (0xf < local_88) {
                  operator_delete((void *)CONCAT71(local_a0[0]._1_7_,(char)local_a0[0]));
                }
                local_88 = 0xf;
                local_90 = 0;
                local_a0[0]._0_1_ = '\0';
                if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
                  LeaveCriticalSection(lpCriticalSection);
                }
                goto LAB_18001c205;
              }
              cVar3 = HSlog_ShouldLog(4);
              if (cVar3 != '\0') {
                puVar8 = FUN_180001320();
                if (0xf < (ulonglong)puVar8[3]) {
                  puVar8 = (undefined8 *)*puVar8;
                }
                HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] ConvertDataImage return [%x]",puVar8,
                               *(undefined4 *)(this + 0x24938));
              }
              FUN_180025df0(&local_80);
            }
            if (0xf < local_88) {
              operator_delete((void *)CONCAT71(local_a0[0]._1_7_,(char)local_a0[0]));
            }
          }
          else {
            cVar3 = HSlog_ShouldLog(4);
            if (cVar3 != '\0') {
              puVar8 = FUN_180001320();
              if (0xf < (ulonglong)puVar8[3]) {
                puVar8 = (undefined8 *)*puVar8;
              }
LAB_18001bc61:
              HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Message parse fail, 2 != num[%d]",puVar8,
                             *(undefined4 *)(this + 0x24938));
            }
LAB_18001bc89:
            iVar4 = -0x1ffffef7;
            if (0xf < local_88) {
              operator_delete((void *)CONCAT71(local_a0[0]._1_7_,(char)local_a0[0]));
            }
          }
          local_90 = 0;
          local_88 = 0xf;
          local_a0[0]._0_1_ = '\0';
        }
        else {
          cVar3 = HSlog_ShouldLog(4);
          if (cVar3 != '\0') {
            puVar8 = FUN_180001320();
            if (0xf < (ulonglong)puVar8[3]) {
              puVar8 = (undefined8 *)*puVar8;
            }
            HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Message parse fail, 2 != num[%d]",puVar8,
                           *(undefined4 *)(this + 0x24938));
          }
          iVar4 = -0x1ffffef7;
        }
        FUN_18000c790(&local_118);
      }
      FUN_180025df0(&local_138);
      FUN_180025df0(&local_f0);
    }
    else {
      cVar3 = HSlog_ShouldLog(4);
      if (cVar3 != '\0') {
        puVar8 = FUN_180001320();
        if (0xf < (ulonglong)puVar8[3]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Message parse fail, 2 != num[%d]",puVar8,
                       *(undefined4 *)(this + 0x24938));
      }
      p_Var15 = p_Stack_130;
      iVar4 = -0x1ffffef7;
      p_Var16 = local_138;
      if (local_138 != (PRTL_CRITICAL_SECTION_DEBUG)0x0) {
        for (; p_Var16 != p_Var15; p_Var16 = (PRTL_CRITICAL_SECTION_DEBUG)&p_Var16->EntryCount) {
          if ((_LIST_ENTRY *)0xf < (p_Var16->ProcessLocksList).Blink) {
            operator_delete(*(PRTL_CRITICAL_SECTION_DEBUG *)&p_Var16->Type);
          }
          (p_Var16->ProcessLocksList).Blink = (_LIST_ENTRY *)0xf;
          (p_Var16->ProcessLocksList).Flink = (_LIST_ENTRY *)0x0;
          *(undefined1 *)&p_Var16->Type = 0;
        }
        operator_delete(local_138);
        local_138 = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
        p_Stack_130 = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
        local_128 = 0;
      }
      plVar1 = plVar2;
      if (plVar2 != (longlong *)0x0) {
        for (; plVar1 != plVar10; plVar1 = plVar1 + 4) {
          if (0xf < (ulonglong)plVar1[3]) {
            operator_delete((void *)*plVar1);
          }
          plVar1[3] = 0xf;
          plVar1[2] = 0;
          *(undefined1 *)plVar1 = 0;
        }
        operator_delete(plVar2);
      }
    }
  }
LAB_18001c185:
  if (0xf < local_48) {
    operator_delete((void *)CONCAT71(uStack_5f,local_60));
  }
LAB_18001c196:
  *(undefined8 *)(this + 0x25a20) = 0;
  *(undefined8 *)(this + 0x25a28) = 0;
  *(undefined8 *)(this + 0x25a30) = 0;
  *(undefined8 *)(this + 0x25a38) = 0;
  *(undefined8 *)(this + 0x25a40) = 0;
  *(undefined8 *)(this + 0x25a48) = 0;
  *(undefined8 *)(this + 0x25a50) = 0;
  *(undefined8 *)(this + 0x25a58) = 0;
  return iVar4;
}

