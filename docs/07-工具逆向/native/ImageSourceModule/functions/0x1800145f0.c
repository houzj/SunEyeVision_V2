// rea decompile_all
// name: CMyAlgorithmManager::SetParam
// address: 0x1800145f0
// body: available
// range: 0x1800145f0-0x180016f36 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */
/* public: virtual int __cdecl CMyAlgorithmManager::SetParam(char const * __ptr64,char const *
   __ptr64,int) __ptr64 */

int __thiscall
CMyAlgorithmManager::SetParam(CMyAlgorithmManager *this,char *param_1,char *param_2,int param_3)

{
  LPCRITICAL_SECTION p_Var1;
  char cVar2;
  undefined8 uVar3;
  char cVar4;
  undefined2 uVar5;
  int iVar6;
  errno_t eVar7;
  uint uVar8;
  wchar_t *pwVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  char *pcVar12;
  LPCWSTR lpFileName;
  uintptr_t uVar13;
  HANDLE pvVar14;
  void *pvVar15;
  ulonglong *puVar16;
  CMyAlgorithmManager *pCVar17;
  CMyAlgorithmManager *pCVar18;
  char *pcVar19;
  longlong lVar20;
  longlong *plVar21;
  int iVar22;
  longlong lVar23;
  ulonglong uVar24;
  longlong lVar25;
  LPCRITICAL_SECTION p_Var26;
  int iVar27;
  int iVar28;
  PRTL_CRITICAL_SECTION_DEBUG p_Var29;
  PRTL_CRITICAL_SECTION_DEBUG p_Var30;
  __uint64 _Size;
  CMyAlgorithmManager CVar31;
  undefined1 auStackY_1e8 [32];
  undefined1 local_1a0 [32];
  LPCRITICAL_SECTION local_180;
  undefined8 local_178;
  ulonglong local_168;
  undefined8 local_160;
  undefined8 uStack_158;
  char local_148;
  undefined1 local_147 [255];
  ulonglong local_48;
  
                    /* 0x145f0  41  ?SetParam@CMyAlgorithmManager@@UEAAHPEBD0H@Z */
  local_48 = DAT_18003c000 ^ (ulonglong)auStackY_1e8;
  _Size = (__uint64)param_3;
  if (param_1 == (char *)0x0) {
    return -0x1fffffff;
  }
  if (param_2 == (char *)0x0) {
    return -0x1fffffff;
  }
  iVar6 = strcmp("PictureNumber",param_1);
  if (iVar6 == 0) {
LAB_180015042:
    sscanf(param_2,"%d");
    return 0;
  }
  iVar6 = strcmp("IsSubscribeFolderMode",param_1);
  if (iVar6 == 0) {
    lVar25 = 0;
    do {
      lVar23 = lVar25 + 1;
      if (param_2[lVar25] != *(char *)((longlong)&DAT_18002dacc + lVar25)) {
        this[0x25c98] = (CMyAlgorithmManager)0x0;
        return 0;
      }
      lVar25 = lVar23;
    } while (lVar23 != 5);
    this[0x25c98] = (CMyAlgorithmManager)0x1;
    pCVar18 = this + 0x25ca0;
    if (0xf < *(ulonglong *)(this + 0x25cb8)) {
      pCVar18 = *(CMyAlgorithmManager **)pCVar18;
    }
    pwVar9 = (wchar_t *)FUN_18000aca0(local_1a0,(LPCSTR)pCVar18);
    if (7 < *(ulonglong *)(pwVar9 + 0xc)) {
      pwVar9 = *(wchar_t **)pwVar9;
    }
    eVar7 = _waccess_s(pwVar9,0);
    if ((_LIST_ENTRY *)0x7 < (ulonglong)local_1a0._24_8_) {
      operator_delete((void *)local_1a0._0_8_);
    }
    if (eVar7 == 0) {
      *(undefined4 *)(this + 0x25cc0) = 5;
      return 0;
    }
    cVar4 = HSlog_ShouldLog(4);
    if (cVar4 == '\0') {
      return 0;
    }
    puVar10 = FUN_180001320();
    if (0xf < (ulonglong)puVar10[3]) {
      puVar10 = (undefined8 *)*puVar10;
    }
  }
  else {
    iVar6 = strcmp("RefreshImage",param_1);
    if (iVar6 == 0) {
      lVar25 = 0;
      do {
        lVar23 = lVar25;
        CVar31 = (CMyAlgorithmManager)
                 (param_2[lVar23] == *(char *)((longlong)&DAT_18002dacc + lVar23));
        if (!(bool)CVar31) goto LAB_1800147a8;
        lVar25 = lVar23 + 1;
      } while (lVar23 + 1 != 5);
      CVar31 = (CMyAlgorithmManager)
               (param_2[lVar23] == *(char *)((longlong)&DAT_18002dacc + lVar23));
LAB_1800147a8:
      this[0x25c99] = CVar31;
      return 0;
    }
    iVar6 = strcmp("TriggerProcessRun",param_1);
    if (iVar6 == 0) {
      lVar25 = 0;
      do {
        lVar23 = lVar25;
        CVar31 = (CMyAlgorithmManager)
                 (param_2[lVar23] == *(char *)((longlong)&DAT_18002dacc + lVar23));
        if (!(bool)CVar31) goto LAB_1800147ea;
        lVar25 = lVar23 + 1;
      } while (lVar23 + 1 != 5);
      CVar31 = (CMyAlgorithmManager)
               (param_2[lVar23] == *(char *)((longlong)&DAT_18002dacc + lVar23));
LAB_1800147ea:
      this[0x25c9b] = CVar31;
      return 0;
    }
    iVar6 = strcmp("SubscribeFolderPath",param_1);
    if (iVar6 != 0) {
      iVar6 = strcmp("ShowImageName",param_1);
      if (iVar6 == 0) {
        lVar23 = 0;
        lVar25 = lVar23;
        do {
          lVar20 = lVar25 + 1;
          if (param_2[lVar25] != *(char *)((longlong)&DAT_18002dacc + lVar25)) goto LAB_180014bb0;
          lVar25 = lVar20;
        } while (lVar20 != 5);
        goto LAB_180014bc8;
      }
      iVar6 = strcmp("PathCache",param_1);
      if (iVar6 == 0) {
        sscanf_s(param_2,"%d");
        return 0;
      }
      iVar6 = strcmp("StitchEnable",param_1);
      if (iVar6 == 0) {
        lVar23 = 0;
        lVar25 = lVar23;
        do {
          lVar20 = lVar25 + 1;
          if (param_2[lVar25] != *(char *)((longlong)&DAT_18002dacc + lVar25)) {
            do {
              lVar25 = lVar23 + 1;
              if (param_2[lVar23] != "False"[lVar23]) {
                return 0;
              }
              lVar23 = lVar25;
            } while (lVar25 != 6);
            this[0x25c18] = (CMyAlgorithmManager)0x0;
            return 0;
          }
          lVar25 = lVar20;
        } while (lVar20 != 5);
        this[0x25c18] = (CMyAlgorithmManager)0x1;
        return 0;
      }
      iVar6 = strcmp("StitchStartHeight",param_1);
      if (iVar6 == 0) {
        uVar8 = atoi(param_2);
        if (uVar8 < 0x4e21) {
          *(uint *)(this + 0x25c6c) = uVar8;
          return 0;
        }
        return -0x1ffffcf2;
      }
      iVar6 = strcmp("StitchHeight",param_1);
      if (iVar6 == 0) {
        uVar8 = atoi(param_2);
        if (uVar8 < 0x4e21) {
          *(uint *)(this + 0x25c64) = uVar8;
          return 0;
        }
        return -0x1ffffcf2;
      }
      iVar6 = strcmp("ClearTrigger",param_1);
      if (iVar6 == 0) {
        lVar23 = 0;
        lVar25 = lVar23;
        do {
          lVar20 = lVar25 + 1;
          if (param_2[lVar25] != *(char *)((longlong)&DAT_18002dacc + lVar25)) {
            do {
              lVar25 = lVar23 + 1;
              if (param_2[lVar23] != "False"[lVar23]) {
                return 0;
              }
              lVar23 = lVar25;
            } while (lVar25 != 6);
            this[0x25c71] = (CMyAlgorithmManager)0x0;
            return 0;
          }
          lVar25 = lVar20;
        } while (lVar20 != 5);
        this[0x25c71] = (CMyAlgorithmManager)0x1;
        return 0;
      }
      iVar6 = strcmp("AutoPlay",param_1);
      if (iVar6 == 0) {
        lVar23 = 0;
        lVar25 = lVar23;
        do {
          lVar20 = lVar25 + 1;
          if (param_2[lVar25] != *(char *)((longlong)&DAT_18002dacc + lVar25)) goto LAB_180014dc0;
          lVar25 = lVar20;
        } while (lVar20 != 5);
        goto LAB_180014dd4;
      }
      iVar6 = strcmp("SolSaveImageData",param_1);
      if (iVar6 == 0) {
        lVar23 = 0;
        lVar25 = lVar23;
        do {
          lVar20 = lVar25 + 1;
          if (param_2[lVar25] != *(char *)((longlong)&DAT_18002dacc + lVar25)) goto LAB_180014e60;
          lVar25 = lVar20;
        } while (lVar20 != 5);
        goto LAB_180014e74;
      }
      iVar6 = strcmp("TriggerStringEnable",param_1);
      if (iVar6 == 0) {
        lVar25 = 0;
        do {
          lVar20 = lVar25 + 1;
          lVar23 = 0;
          if (param_2[lVar25] != *(char *)((longlong)&DAT_18002dacc + lVar25)) goto LAB_180014f10;
          lVar25 = lVar20;
        } while (lVar20 != 5);
LAB_180014ef4:
        this[1000] = (CMyAlgorithmManager)0x1;
        return 0;
      }
      iVar6 = strcmp("PixelFormat",param_1);
      if (iVar6 == 0) {
        p_Var26 = (LPCRITICAL_SECTION)(this + 0x24910);
        if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(p_Var26);
        }
        iVar6 = atoi(param_2);
        if (iVar6 == 1) {
          *(undefined4 *)(this + 0x2a4) = 0x4f4e4f4d;
          uVar5 = 0x38;
        }
        else {
          if (iVar6 != 2) goto joined_r0x0001800151a9;
          *(undefined4 *)(this + 0x2a4) = 0x32424752;
          uVar5 = 0x34;
        }
        *(undefined2 *)(this + 0x2a8) = uVar5;
        goto joined_r0x0001800151a9;
      }
      iVar6 = strcmp("PictureWidth",param_1);
      if ((iVar6 == 0) || (iVar6 = strcmp("PictureHeight",param_1), iVar6 == 0)) goto LAB_180015042;
      iVar6 = strcmp("Interval",param_1);
      if (iVar6 == 0) {
        local_160 = (LPCRITICAL_SECTION)((ulonglong)local_160 & 0xffffffff00000000);
        sscanf(param_2,"%d");
        if ((uint)local_160 < 0x3e9) {
          *(uint *)(this + 0x3ac) = (uint)local_160;
          return 0;
        }
        return -0x1ffffcf2;
      }
      iVar6 = strcmp("InitialSN",param_1);
      if (iVar6 == 0) {
        local_160 = (LPCRITICAL_SECTION)CONCAT44(local_160._4_4_,1);
        sscanf_s(param_2,"%d");
        if ((uint)local_160 < 0x186a1) {
          *(uint *)(this + 0x3b0) = (uint)local_160;
          return 0;
        }
        return -0x1ffffcf2;
      }
      iVar6 = strcmp("FirstImage",param_1);
      if (iVar6 == 0) {
        if ((LPCRITICAL_SECTION)(this + 0x24898) != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection((LPCRITICAL_SECTION)(this + 0x24898));
        }
        p_Var26 = (LPCRITICAL_SECTION)(this + 0x248e8);
        if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(p_Var26);
        }
        if (*(int *)(this + 0x25ad0) == 1) {
          iVar6 = (int)(*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0) >> 0x3f);
          if ((int)((*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) / 0x310) + iVar6
              != iVar6) {
            *(undefined4 *)(this + 0x248c8) = 0;
          }
        }
        else if ((*(int *)(this + 0x25ad0) == 2) &&
                (iVar6 = (int)(*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880) >> 0x3f
                              ),
                (int)((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880)) / 0x310) +
                iVar6 != iVar6)) {
          *(undefined4 *)(this + 0x24878) = 0;
        }
        if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection(p_Var26);
        }
        goto LAB_1800151a6;
      }
      iVar6 = strcmp("NextImage",param_1);
      if (iVar6 == 0) {
        if ((LPCRITICAL_SECTION)(this + 0x24898) != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection((LPCRITICAL_SECTION)(this + 0x24898));
        }
        if ((LPCRITICAL_SECTION)(this + 0x248e8) != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection((LPCRITICAL_SECTION)(this + 0x248e8));
        }
        if (*(int *)(this + 0x25ad0) == 1) {
          iVar6 = (int)(*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0) >> 0x3f);
          if ((int)((*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) / 0x310) + iVar6
              != iVar6) {
            pCVar18 = this + 0x248c0;
LAB_1800152ab:
            FUN_18000b4c0((longlong)pCVar18);
            goto LAB_18001537d;
          }
        }
        else {
          if (*(int *)(this + 0x25ad0) != 2) goto LAB_180015384;
          iVar6 = (int)(*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880) >> 0x3f);
          if ((int)((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880)) / 0x310) + iVar6
              != iVar6) {
            pCVar18 = this + 0x24870;
            goto LAB_1800152ab;
          }
        }
LAB_18001527d:
        if ((LPCRITICAL_SECTION)(this + 0x248e8) != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection((LPCRITICAL_SECTION)(this + 0x248e8));
        }
        if (this == (CMyAlgorithmManager *)0xfffffffffffdb768) {
          return 0;
        }
LAB_180015297:
        LeaveCriticalSection((LPCRITICAL_SECTION)(this + 0x24898));
        return 0;
      }
      iVar6 = strcmp("LastImage",param_1);
      if (iVar6 == 0) {
        if ((LPCRITICAL_SECTION)(this + 0x24898) != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection((LPCRITICAL_SECTION)(this + 0x24898));
        }
        if ((LPCRITICAL_SECTION)(this + 0x248e8) != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection((LPCRITICAL_SECTION)(this + 0x248e8));
        }
        if (*(int *)(this + 0x25ad0) == 1) {
          iVar6 = (int)(*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0) >> 0x3f);
          if ((int)((*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) / 0x310) + iVar6
              == iVar6) goto LAB_18001527d;
          pCVar18 = this + 0x248c0;
        }
        else {
          if (*(int *)(this + 0x25ad0) != 2) goto LAB_180015384;
          iVar6 = (int)(*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880) >> 0x3f);
          if ((int)((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880)) / 0x310) + iVar6
              == iVar6) goto LAB_18001527d;
          pCVar18 = this + 0x24870;
        }
        FUN_18000b510((longlong)pCVar18);
LAB_18001537d:
        this[0x25a66] = (CMyAlgorithmManager)0x1;
LAB_180015384:
        p_Var26 = (LPCRITICAL_SECTION)(this + 0x24898);
        if (this == (CMyAlgorithmManager *)0xfffffffffffdb718) goto joined_r0x0001800151a9;
LAB_1800162d6:
        p_Var26 = (LPCRITICAL_SECTION)(this + 0x24898);
        LeaveCriticalSection((LPCRITICAL_SECTION)(this + 0x248e8));
        goto joined_r0x0001800151a9;
      }
      iVar6 = strcmp("AddImage",param_1);
      if (iVar6 == 0) {
        uVar24 = 0xffffffffffffffff;
        do {
          uVar24 = uVar24 + 1;
        } while (param_2[uVar24] != '\0');
        if (0x30b < uVar24) {
          cVar4 = HSlog_ShouldLog(4);
          if (cVar4 == '\0') {
            return -0x1ffffdf7;
          }
          puVar10 = FUN_180001320();
          if (0xf < (ulonglong)puVar10[3]) {
            puVar10 = (undefined8 *)*puVar10;
          }
LAB_1800153ee:
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Image file path too long, [%s]",puVar10,
                         *(undefined4 *)(this + 0x24938));
          return -0x1ffffdf7;
        }
        pwVar9 = (wchar_t *)FUN_18000aca0(local_1a0,param_2);
        if (7 < *(ulonglong *)(pwVar9 + 0xc)) {
          pwVar9 = *(wchar_t **)pwVar9;
        }
        eVar7 = _waccess_s(pwVar9,0);
        if ((_LIST_ENTRY *)0x7 < (ulonglong)local_1a0._24_8_) {
          operator_delete((void *)local_1a0._0_8_);
        }
        if (eVar7 == 0) {
LAB_18001568e:
          AddImage2CircleList(this,param_2);
          return 0;
        }
        cVar4 = HSlog_ShouldLog(4);
        if (cVar4 == '\0') {
          return -0x1fffffff;
        }
        puVar10 = FUN_180001320();
        if (0xf < (ulonglong)puVar10[3]) {
          puVar10 = (undefined8 *)*puVar10;
        }
LAB_180015491:
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Image file not exist, path=%s",puVar10,
                       *(undefined4 *)(this + 0x24938));
        return -0x1fffffff;
      }
      iVar6 = strcmp("AddImageCheck",param_1);
      if (iVar6 == 0) {
        uVar24 = 0xffffffffffffffff;
        do {
          uVar24 = uVar24 + 1;
        } while (param_2[uVar24] != '\0');
        if (0x30b < uVar24) {
          cVar4 = HSlog_ShouldLog(4);
          if (cVar4 == '\0') {
            return -0x1ffffdf7;
          }
          puVar10 = FUN_180001320();
          if (0xf < (ulonglong)puVar10[3]) {
            puVar10 = (undefined8 *)*puVar10;
          }
          goto LAB_1800153ee;
        }
        iVar22 = 0;
        iVar28 = (int)(*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0) >> 0x3f);
        iVar6 = (int)((*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) / 0x310) +
                iVar28;
        if (iVar6 != iVar28 && -1 < iVar6 - iVar28) {
          do {
            pcVar19 = (char *)FUN_18000b430((longlong)(this + 0x248c0),iVar22);
            if (pcVar19 != (char *)0x0) {
              lVar25 = (longlong)param_2 - (longlong)pcVar19;
              do {
                cVar4 = *pcVar19;
                cVar2 = pcVar19[lVar25];
                if (cVar4 != cVar2) break;
                pcVar19 = pcVar19 + 1;
              } while (cVar2 != '\0');
              if (cVar4 == cVar2) {
                cVar4 = HSlog_ShouldLog(4);
                if (cVar4 == '\0') {
                  return 0;
                }
                puVar10 = FUN_180001320();
                if (0xf < (ulonglong)puVar10[3]) {
                  puVar10 = (undefined8 *)*puVar10;
                }
                HSlog_LogPrint(4,
                               "[%s] [ModuId:%d] [%s@%d] 0 == strcmp(pNode->chFilePath, strValue), nIndex = %d"
                               ,puVar10,*(undefined4 *)(this + 0x24938));
                return 0;
              }
            }
            iVar22 = iVar22 + 1;
          } while (iVar22 < (int)((*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) /
                                 0x310));
        }
        pwVar9 = (wchar_t *)FUN_18000aca0(local_1a0,param_2);
        if (7 < *(ulonglong *)(pwVar9 + 0xc)) {
          pwVar9 = *(wchar_t **)pwVar9;
        }
        eVar7 = _waccess_s(pwVar9,0);
        if ((_LIST_ENTRY *)0x7 < (ulonglong)local_1a0._24_8_) {
          operator_delete((void *)local_1a0._0_8_);
        }
        if (eVar7 == 0) goto LAB_18001568e;
        cVar4 = HSlog_ShouldLog(4);
        if (cVar4 == '\0') {
          return -0x1fffffff;
        }
        puVar10 = FUN_180001320();
        if (0xf < (ulonglong)puVar10[3]) {
          puVar10 = (undefined8 *)*puVar10;
        }
        goto LAB_180015491;
      }
      iVar6 = strcmp("AddImageList",param_1);
      if (iVar6 == 0) {
        iVar6 = 0;
        pcVar19 = (char *)thunk_FUN_180029140(_Size);
        if (pcVar19 == (char *)0x0) {
          return -0x1ffffffe;
        }
        memset(pcVar19,0,_Size);
        _snprintf_s(pcVar19,_Size,(longlong)(param_3 + -1),"%s");
        pcVar12 = strtok(pcVar19,"|");
        while (pcVar12 != (char *)0x0) {
          lVar25 = -1;
          do {
            lVar25 = lVar25 + 1;
          } while (pcVar12[lVar25] != '\0');
          iVar6 = (**(code **)(*(longlong *)this + 0x18))(this,"AddImage",pcVar12);
          if (iVar6 != 0) break;
          pcVar12 = strtok((char *)0x0,"|");
        }
        operator_delete__(pcVar19);
        return iVar6;
      }
      iVar6 = strcmp("CurrentImagePath",param_1);
      if (iVar6 == 0) {
        p_Var26 = (LPCRITICAL_SECTION)(this + 0x24898);
        uStack_158 = 0;
        local_160 = p_Var26;
        if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(p_Var26);
        }
        p_Var1 = (LPCRITICAL_SECTION)(this + 0x248e8);
        local_178._0_4_ = 0;
        local_178._4_2_ = 0;
        local_178._6_2_ = 0;
        local_180 = p_Var1;
        if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(p_Var1);
        }
        iVar6 = (int)(*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0) >> 0x3f);
        if (((int)((*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) / 0x310) + iVar6
             == iVar6) ||
           (FUN_18000b550((longlong)(this + 0x248c0),(longlong)param_2),
           iVar6 = (int)(*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880) >> 0x3f),
           (int)((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880)) / 0x310) + iVar6 ==
           iVar6)) {
          if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
            LeaveCriticalSection(p_Var1);
          }
          if (p_Var26 == (LPCRITICAL_SECTION)0x0) {
            return 0;
          }
          goto LAB_180015297;
        }
        FUN_18000b550((longlong)(this + 0x24870),(longlong)param_2);
        if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection(p_Var1);
        }
        goto LAB_1800151a6;
      }
      iVar6 = strcmp("ClearImage",param_1);
      if (iVar6 == 0) {
        p_Var26 = (LPCRITICAL_SECTION)(this + 0x24898);
        local_178._0_4_ = 0;
        local_178._4_2_ = 0;
        local_178._6_2_ = 0;
        local_180 = p_Var26;
        if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(p_Var26);
        }
        p_Var1 = (LPCRITICAL_SECTION)(this + 0x248e8);
        uStack_158 = 0;
        local_160 = p_Var1;
        if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(p_Var1);
        }
        *(undefined4 *)(this + 0x24878) = 0xffffffff;
        *(undefined8 *)(this + 0x24888) = *(undefined8 *)(this + 0x24880);
        *(undefined4 *)(this + 0x248c8) = 0xffffffff;
        *(undefined8 *)(this + 0x248d8) = *(undefined8 *)(this + 0x248d0);
        local_148 = '\0';
        memset(local_147,0,0xff);
        sprintf(&local_148,"ClearImage %d");
        *(undefined8 *)(this + 0x3a4) = 0;
        cVar4 = HSlog_ShouldLog(2);
        if (cVar4 != '\0') {
          puVar10 = FUN_180001320();
          if (0xf < (ulonglong)puVar10[3]) {
            puVar10 = (undefined8 *)*puVar10;
          }
          HSlog_LogPrint(2,"[%s] [ModuId:%d] [%s@%d] %s",puVar10,*(undefined4 *)(this + 0x24938));
        }
        if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection(p_Var1);
        }
        goto joined_r0x0001800151a9;
      }
      iVar6 = strcmp("DeleteImage",param_1);
      if (iVar6 == 0) {
        local_180 = (LPCRITICAL_SECTION)(this + 0x24898);
        iVar6 = 0;
        local_178._0_4_ = 0;
        local_178._4_2_ = 0;
        local_178._6_2_ = 0;
        if (local_180 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(local_180);
        }
        p_Var26 = (LPCRITICAL_SECTION)(this + 0x248e8);
        uStack_158 = 0;
        local_160 = p_Var26;
        if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(p_Var26);
        }
        FUN_18000b680((longlong)(this + 0x248c0),param_2);
        FUN_18000b920((longlong)(this + 0x248c0));
        FUN_18000b680((longlong)(this + 0x24870),param_2);
        if (0 < (int)((*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) / 0x310)) {
          do {
            lVar25 = FUN_18000b430((longlong)(this + 0x248c0),iVar6);
            if (lVar25 != 0) {
              pcVar19 = *(char **)(this + 0x24880);
              if (pcVar19 != *(char **)(this + 0x24888)) {
                do {
                  pcVar12 = pcVar19;
                  do {
                    cVar4 = *pcVar12;
                    cVar2 = pcVar12[lVar25 - (longlong)pcVar19];
                    if (cVar4 != cVar2) break;
                    pcVar12 = pcVar12 + 1;
                  } while (cVar2 != '\0');
                  if (cVar4 == cVar2) {
                    if (pcVar19 != (char *)0x0) {
                      *(undefined4 *)(pcVar19 + 0x30c) = *(undefined4 *)(lVar25 + 0x30c);
                    }
                    break;
                  }
                  pcVar19 = pcVar19 + 0x310;
                } while (pcVar19 != *(char **)(this + 0x24888));
              }
            }
            iVar6 = iVar6 + 1;
          } while (iVar6 < (int)((*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) /
                                0x310));
        }
        if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection(p_Var26);
        }
      }
      else {
        iVar6 = strcmp(param_1,"destruction");
        if (iVar6 == 0) {
          plVar11 = (longlong *)**(longlong **)(this + 0x3b8);
          if (plVar11 != *(longlong **)(this + 0x3b8)) {
            do {
              plVar21 = plVar11 + 2;
              if (0xf < (ulonglong)plVar11[5]) {
                plVar21 = (longlong *)*plVar21;
              }
              lpFileName = (LPCWSTR)FUN_18000aca0(local_1a0,(LPCSTR)plVar21);
              if (7 < *(ulonglong *)(lpFileName + 0xc)) {
                lpFileName = *(LPCWSTR *)lpFileName;
              }
              DeleteFileW(lpFileName);
              if ((_LIST_ENTRY *)0x7 < (ulonglong)local_1a0._24_8_) {
                operator_delete((void *)local_1a0._0_8_);
              }
              plVar11 = (longlong *)*plVar11;
            } while (plVar11 != (longlong *)*(longlong *)(this + 0x3b8));
          }
          cVar4 = HSlog_ShouldLog(4);
          if (cVar4 == '\0') {
            return 0;
          }
          puVar10 = FUN_180001320();
          if (0xf < (ulonglong)puVar10[3]) {
            puVar10 = (undefined8 *)*puVar10;
          }
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Delete imagelist by destruction",puVar10,
                         *(undefined4 *)(this + 0x24938));
          return 0;
        }
        iVar6 = strcmp(param_1,"useLocalPic");
        if (iVar6 == 0) {
          if (*param_2 == '\0') {
            uVar24 = 0;
          }
          else {
            uVar24 = 0xffffffffffffffff;
            do {
              uVar24 = uVar24 + 1;
            } while (param_2[uVar24] != '\0');
          }
          FUN_180001aa0((ulonglong *)(this + 0x25988),param_2,uVar24);
          cVar4 = HSlog_ShouldLog(4);
          if (cVar4 == '\0') {
            return 0;
          }
          puVar10 = FUN_180001320();
          if (0xf < (ulonglong)puVar10[3]) {
            puVar10 = (undefined8 *)*puVar10;
          }
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] useLocalPic:%s",puVar10,
                         *(undefined4 *)(this + 0x24938));
          return 0;
        }
        iVar6 = strcmp(param_1,"useCamPic");
        if (iVar6 == 0) {
          FUN_180001aa0((ulonglong *)(this + 0x25988),&DAT_18002d7f2,0);
          cVar4 = HSlog_ShouldLog(4);
          if (cVar4 == '\0') {
            return 0;
          }
          puVar10 = FUN_180001320();
          if (0xf < (ulonglong)puVar10[3]) {
            puVar10 = (undefined8 *)*puVar10;
          }
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] useCamPic:",puVar10,
                         *(undefined4 *)(this + 0x24938));
          return 0;
        }
        iVar6 = strcmp(param_1,"ImageSourceType");
        if (iVar6 == 0) {
          sscanf(param_2,"%d");
          cVar4 = HSlog_ShouldLog(2);
          if (cVar4 != '\0') {
            puVar10 = FUN_180001320();
            if (0xf < (ulonglong)puVar10[3]) {
              puVar10 = (undefined8 *)*puVar10;
            }
            HSlog_LogPrint(2,"[%s] [ModuId:%d] [%s@%d] Set ImageSourceType : %d",puVar10,
                           *(undefined4 *)(this + 0x24938));
          }
          *(undefined4 *)(this + 0x25a60) = 0;
          if (*(int *)(this + 0x259a8) != 2) {
            if (-1 < *(int *)(this + 0x259ac)) {
              FUN_18000c940((ulonglong *)local_1a0);
              p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0;
              if ((_LIST_ENTRY *)0xf < (ulonglong)local_1a0._24_8_) {
                p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0._0_8_;
              }
              VM_M_SetBinayData(*(undefined4 *)(this + 0x259ac),"DelRelateProc",p_Var29,
                                local_1a0._16_8_ & 0xffffffff);
              if ((_LIST_ENTRY *)0xf < (ulonglong)local_1a0._24_8_) {
                operator_delete((void *)local_1a0._0_8_);
              }
            }
            *(undefined4 *)(this + 0x259ac) = 0xffffffff;
            return 0;
          }
          if (*(int *)(this + 0x259ac) < 0) {
            return 0;
          }
          FUN_18000c940((ulonglong *)local_1a0);
          p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0;
          if ((_LIST_ENTRY *)0xf < (ulonglong)local_1a0._24_8_) {
            p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0._0_8_;
          }
          VM_M_SetBinayData(*(undefined4 *)(this + 0x259ac),"AddRelateProc",p_Var29,
                            local_1a0._16_8_ & 0xffffffff);
          if ((ulonglong)local_1a0._24_8_ < (_LIST_ENTRY *)0x10) {
            return 0;
          }
          operator_delete((void *)local_1a0._0_8_);
          return 0;
        }
        iVar6 = strcmp(param_1,"ExecuteType");
        if (iVar6 != 0) {
          iVar6 = strcmp(param_1,"SelectExecutePic");
          if (iVar6 == 0) {
            p_Var26 = (LPCRITICAL_SECTION)(this + 0x24898);
            iVar6 = 0;
            local_178._0_4_ = 0;
            local_178._4_2_ = 0;
            local_178._6_2_ = 0;
            local_180 = p_Var26;
            if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
              EnterCriticalSection(p_Var26);
            }
            p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)(this + 0x248e8);
            local_1a0._8_8_ = (_RTL_CRITICAL_SECTION *)0x0;
            local_1a0._0_8_ = p_Var29;
            if (p_Var29 != (PRTL_CRITICAL_SECTION_DEBUG)0x0) {
              EnterCriticalSection((LPCRITICAL_SECTION)p_Var29);
            }
            local_160 = (LPCRITICAL_SECTION)
                        ((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880)) / 0x310);
            pcVar19 = FUN_18000b9f0((longlong)(this + 0x248c0),(longlong)param_2);
            if (pcVar19 == (char *)0x0) {
              if (p_Var29 != (PRTL_CRITICAL_SECTION_DEBUG)0x0) {
                LeaveCriticalSection((LPCRITICAL_SECTION)p_Var29);
              }
              if (p_Var26 == (LPCRITICAL_SECTION)0x0) {
                return 0;
              }
              goto LAB_180015297;
            }
            iVar22 = (int)(*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880) >> 0x3f);
            iVar28 = (int)((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880)) / 0x310)
                     + iVar22;
            if (iVar28 != iVar22 && -1 < iVar28 - iVar22) {
              do {
                lVar25 = FUN_18000b430((longlong)(this + 0x24870),iVar6);
                if (lVar25 == 0) {
                  cVar4 = HSlog_ShouldLog(2);
                  if (cVar4 != '\0') {
                    puVar10 = FUN_180001320();
                    if (0xf < (ulonglong)puVar10[3]) {
                      puVar10 = (undefined8 *)*puVar10;
                    }
                    HSlog_LogPrint(2,
                                   "[%s] [ModuId:%d] [%s@%d] m_ImitateCircleListExecute get node is NULL : [%d]"
                                   ,puVar10,*(undefined4 *)(this + 0x24938));
                  }
                }
                else if (*(int *)(pcVar19 + 0x30c) < *(int *)(lVar25 + 0x30c)) goto LAB_1800161d3;
                iVar6 = iVar6 + 1;
              } while (iVar6 < (int)((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880))
                                    / 0x310));
            }
            iVar6 = (int)local_160;
LAB_1800161d3:
            FUN_18000ba40((longlong)(this + 0x24870),pcVar19,iVar6);
            if (p_Var29 != (PRTL_CRITICAL_SECTION_DEBUG)0x0) {
              LeaveCriticalSection((LPCRITICAL_SECTION)p_Var29);
            }
          }
          else {
            iVar6 = strcmp(param_1,"CancelExecutePic");
            if (iVar6 != 0) {
              iVar6 = strcmp(param_1,"DelAllExecutePic");
              if (iVar6 == 0) {
                p_Var26 = (LPCRITICAL_SECTION)(this + 0x24898);
                if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
                  EnterCriticalSection(p_Var26);
                }
                p_Var1 = (LPCRITICAL_SECTION)(this + 0x248e8);
                if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
                  EnterCriticalSection(p_Var1);
                }
                *(undefined4 *)(this + 0x24878) = 0xffffffff;
                *(undefined8 *)(this + 0x24888) = *(undefined8 *)(this + 0x24880);
                *(undefined4 *)(this + 0x24878) = 0xffffffff;
                if (p_Var1 == (LPCRITICAL_SECTION)0x0) goto joined_r0x0001800151a9;
                goto LAB_1800162d6;
              }
              iVar6 = strcmp(param_1,"CameraID");
              if (iVar6 == 0) {
                pCVar18 = this + 0x259ac;
                if (-1 < *(int *)pCVar18) {
                  FUN_18000c940((ulonglong *)local_1a0);
                  p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0;
                  if ((_LIST_ENTRY *)0xf < (ulonglong)local_1a0._24_8_) {
                    p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0._0_8_;
                  }
                  VM_M_SetBinayData(*(int *)pCVar18,"DelRelateProc",p_Var29,
                                    local_1a0._16_8_ & 0xffffffff);
                  if ((_LIST_ENTRY *)0xf < (ulonglong)local_1a0._24_8_) {
                    operator_delete((void *)local_1a0._0_8_);
                  }
                }
                sscanf(param_2,"%d");
                if (-1 < *(int *)pCVar18) {
                  FUN_18000c940((ulonglong *)local_1a0);
                  p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0;
                  if ((_LIST_ENTRY *)0xf < (ulonglong)local_1a0._24_8_) {
                    p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0._0_8_;
                  }
                  VM_M_SetBinayData(*(int *)pCVar18,"AddRelateProc",p_Var29,
                                    local_1a0._16_8_ & 0xffffffff);
                  if ((_LIST_ENTRY *)0xf < (ulonglong)local_1a0._24_8_) {
                    operator_delete((void *)local_1a0._0_8_);
                  }
                }
                *(undefined4 *)(this + 0x25a60) = 0;
                cVar4 = HSlog_ShouldLog(4);
                if (cVar4 == '\0') {
                  return 0;
                }
                puVar10 = FUN_180001320();
                if (0xf < (ulonglong)puVar10[3]) {
                  puVar10 = (undefined8 *)*puVar10;
                }
                HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Set camera id : %d",puVar10,
                               *(undefined4 *)(this + 0x24938));
                return 0;
              }
              iVar6 = strcmp(param_1,"ThirdImageInfo");
              if (iVar6 != 0) {
                iVar6 = strcmp("AutoStop",param_1);
                if (iVar6 == 0) {
                  lVar25 = 0;
                  do {
                    lVar23 = lVar25;
                    CVar31 = (CMyAlgorithmManager)
                             (param_2[lVar23] == *(char *)((longlong)&DAT_18002dacc + lVar23));
                    if (!(bool)CVar31) goto LAB_180016808;
                    lVar25 = lVar23 + 1;
                  } while (lVar23 + 1 != 5);
                  CVar31 = (CMyAlgorithmManager)
                           (param_2[lVar23] == *(char *)((longlong)&DAT_18002dacc + lVar23));
LAB_180016808:
                  this[0x25a64] = CVar31;
                  return 0;
                }
                iVar6 = strcmp("OutMono8",param_1);
                if (iVar6 == 0) {
                  lVar25 = 0;
                  do {
                    lVar23 = lVar25;
                    CVar31 = (CMyAlgorithmManager)
                             (param_2[lVar23] == *(char *)((longlong)&DAT_18002dacc + lVar23));
                    if (!(bool)CVar31) goto LAB_18001684a;
                    lVar25 = lVar23 + 1;
                  } while (lVar23 + 1 != 5);
                  CVar31 = (CMyAlgorithmManager)
                           (param_2[lVar23] == *(char *)((longlong)&DAT_18002dacc + lVar23));
LAB_18001684a:
                  this[0x25a65] = CVar31;
                  return 0;
                }
                iVar6 = strcmp("SetModelData",param_1);
                if (iVar6 == 0) {
                  local_1a0._0_8_ = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
                  local_1a0._8_8_ = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
                  local_1a0._16_8_ = (_LIST_ENTRY *)0x0;
                  puVar16 = FUN_1800019a0((ulonglong *)&local_180,param_2);
                  StringSplitVector(this,puVar16,&DAT_18002f7fc,local_1a0);
                  (**(code **)(*(longlong *)this + 0x18))(this,"ClearImage",&DAT_1800300f8,1);
                  uVar3 = local_1a0._8_8_;
                  for (p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0._0_8_;
                      p_Var29 != (PRTL_CRITICAL_SECTION_DEBUG)uVar3;
                      p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)&p_Var29->EntryCount) {
                    p_Var30 = p_Var29;
                    if ((_LIST_ENTRY *)0xf < (p_Var29->ProcessLocksList).Blink) {
                      p_Var30 = *(PRTL_CRITICAL_SECTION_DEBUG *)p_Var29;
                    }
                    (**(code **)(*(longlong *)this + 0x18))
                              (this,"AddImage",p_Var30,(int)(p_Var29->ProcessLocksList).Flink + 1);
                  }
                  FUN_180025df0((undefined8 *)local_1a0);
                  return 0;
                }
                iVar6 = strcmp("DeleteModel",param_1);
                if (iVar6 == 0) {
                  (**(code **)(*(longlong *)this + 0x18))(this,"ClearImage",&DAT_1800300f8,1);
                  return 0;
                }
                iVar6 = strcmp("UseModel",param_1);
                if (iVar6 == 0) {
                  return 0;
                }
                iVar6 = strcmp(param_1,"DynamicInData");
                if (iVar6 != 0) {
                  iVar6 = strcmp(param_1,"DynamicOutData");
                  if (iVar6 == 0) {
                    if (*(void **)(this + 0x25ae8) != (void *)0x0) {
                      operator_delete__(*(void **)(this + 0x25ae8));
                      *(undefined8 *)(this + 0x25ae8) = 0;
                    }
                    if (*(longlong *)(this + 0x25ae8) == 0) {
                      lVar25 = thunk_FUN_180029140(_Size);
                      *(longlong *)(this + 0x25ae8) = lVar25;
                      if (lVar25 == 0) {
                        cVar4 = HSlog_ShouldLog(4);
                        if (cVar4 != '\0') {
                          puVar10 = FUN_180001320();
                          if (0xf < (ulonglong)puVar10[3]) {
                            puVar10 = (undefined8 *)*puVar10;
                          }
                          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] NULL == m_pDynamicOutData",
                                         puVar10,*(undefined4 *)(this + 0x24938));
                        }
                        *(undefined4 *)(this + 0x25af0) = 0;
                        return -0x1ffffffe;
                      }
                    }
                    memset(*(void **)(this + 0x25ae8),0,_Size);
                    memcpy(*(void **)(this + 0x25ae8),param_2,_Size);
                    *(int *)(this + 0x25af0) = param_3;
                    if ((param_3 < 1) && (cVar4 = HSlog_ShouldLog(4), cVar4 != '\0')) {
                      puVar10 = FUN_180001320();
                      if (0xf < (ulonglong)puVar10[3]) {
                        puVar10 = (undefined8 *)*puVar10;
                      }
                      HSlog_LogPrint(4,
                                     "[%s] [ModuId:%d] [%s@%d] m_pDynamicOutDataLen error, m_pDynamicOutDataLen = %d"
                                     ,puVar10,*(undefined4 *)(this + 0x24938));
                    }
                    AnalyzeExtraIO(this);
                    return 0;
                  }
                  iVar6 = strcmp(param_1,"LogLevel");
                  if (iVar6 == 0) {
                    cVar4 = HSlog_ShouldLog(4);
                    if (cVar4 != '\0') {
                      puVar10 = FUN_180001320();
                      if (0xf < (ulonglong)puVar10[3]) {
                        puVar10 = (undefined8 *)*puVar10;
                      }
                      HSlog_GetCurrentLevel();
                      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] log level from %d change to %s",
                                     puVar10,*(undefined4 *)(this + 0x24938));
                    }
                    local_160 = (LPCRITICAL_SECTION)((ulonglong)local_160._4_4_ << 0x20);
                    sscanf(param_2,"%d");
                    HSlog_ResetLevel((ulonglong)local_160 & 0xffffffff);
                    return 0;
                  }
                  iVar6 = strcmp(param_1,"BuffNodeNum");
                  if (iVar6 == 0) {
                    iVar6 = (**(code **)(*(longlong *)(this + 0x10) + 0x18))
                                      (this + 0x10,param_2,param_3);
                    if ((iVar6 != 0) && (cVar4 = HSlog_ShouldLog(4), cVar4 != '\0')) {
                      puVar10 = FUN_180001320();
                      if (0xf < (ulonglong)puVar10[3]) {
                        puVar10 = (undefined8 *)*puVar10;
                      }
                      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] SetNodeNum[%s] fail",puVar10,
                                     *(undefined4 *)(this + 0x24938));
                    }
                    iVar6 = SetImageBuffNum(this,(IMvdImage **)(this + 0x25aa8));
                    if ((iVar6 != 0) && (cVar4 = HSlog_ShouldLog(4), cVar4 != '\0')) {
                      puVar10 = FUN_180001320();
                      if (0xf < (ulonglong)puVar10[3]) {
                        puVar10 = (undefined8 *)*puVar10;
                      }
                      HSlog_LogPrint(4,
                                     "[%s] [ModuId:%d] [%s@%d] m_pImageConvertTool SetImageBuffNum[%s] fail"
                                     ,puVar10,*(undefined4 *)(this + 0x24938));
                    }
                    iVar6 = SetImageBuffNum(this,(IMvdImage **)(this + 0x25ab0));
                    if ((iVar6 != 0) && (cVar4 = HSlog_ShouldLog(4), cVar4 != '\0')) {
                      puVar10 = FUN_180001320();
                      if (0xf < (ulonglong)puVar10[3]) {
                        puVar10 = (undefined8 *)*puVar10;
                      }
                      HSlog_LogPrint(4,
                                     "[%s] [ModuId:%d] [%s@%d] m_pImageTool SetImageBuffNum[%s] fail"
                                     ,puVar10,*(undefined4 *)(this + 0x24938));
                    }
                    iVar6 = SetImageBuffNum(this,(IMvdImage **)(this + 0x25ab8));
                    if ((iVar6 != 0) && (cVar4 = HSlog_ShouldLog(4), cVar4 != '\0')) {
                      puVar10 = FUN_180001320();
                      if (0xf < (ulonglong)puVar10[3]) {
                        puVar10 = (undefined8 *)*puVar10;
                      }
                      HSlog_LogPrint(4,
                                     "[%s] [ModuId:%d] [%s@%d] m_pMono8ImageTool SetImageBuffNum[%s] fail"
                                     ,puVar10,*(undefined4 *)(this + 0x24938));
                    }
                    (**(code **)(*(longlong *)(this + 0x10) + 0x20))(this + 0x10,&local_160,0);
                    sscanf_s((char *)local_160,"%d");
                    return 0;
                  }
                  iVar6 = strcmp("ForceDeepCopyFlag",param_1);
                  if (iVar6 == 0) {
                    this[0x25c84] = (CMyAlgorithmManager)0x0;
                    lVar25 = 0;
                    do {
                      lVar23 = lVar25 + 1;
                      if (*(char *)((longlong)&DAT_18002dacc + lVar25) != param_2[lVar25]) {
                        return 0;
                      }
                      lVar25 = lVar23;
                    } while (lVar23 != 5);
                    this[0x25c84] = (CMyAlgorithmManager)0x1;
                    return 0;
                  }
                  iVar6 = strcmp("ClearCameraImage",param_1);
                  if (iVar6 == 0) {
                    FUN_180023ef0((longlong *)(this + 0x25c88));
                    return 0;
                  }
                  iVar6 = strcmp(param_1,"SetCameraParamWaitTime");
                  if (iVar6 != 0) {
                    return -0x1fffffff;
                  }
                  cVar4 = HSlog_ShouldLog(4);
                  if (cVar4 != '\0') {
                    puVar10 = FUN_180001320();
                    if (0xf < (ulonglong)puVar10[3]) {
                      puVar10 = (undefined8 *)*puVar10;
                    }
                    HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Set CameraParamWaitTime %s",puVar10,
                                   *(undefined4 *)(this + 0x24938));
                  }
                  goto LAB_180015042;
                }
                if (*(void **)(this + 0x25ad8) != (void *)0x0) {
                  operator_delete__(*(void **)(this + 0x25ad8));
                  *(undefined8 *)(this + 0x25ad8) = 0;
                }
                if (*(longlong *)(this + 0x25ad8) == 0) {
                  lVar25 = thunk_FUN_180029140(_Size);
                  *(longlong *)(this + 0x25ad8) = lVar25;
                  if (lVar25 == 0) {
                    *(undefined4 *)(this + 0x25ae0) = 0;
                    cVar4 = HSlog_ShouldLog(4);
                    if (cVar4 == '\0') {
                      return -0x1ffffffe;
                    }
                    puVar10 = FUN_180001320();
                    if (0xf < (ulonglong)puVar10[3]) {
                      puVar10 = (undefined8 *)*puVar10;
                    }
                    pcVar19 = "[%s] [ModuId:%d] [%s@%d] NULL == m_pDynamicInData";
                    goto LAB_180016490;
                  }
                }
                memset(*(void **)(this + 0x25ad8),0,_Size);
                memcpy(*(void **)(this + 0x25ad8),param_2,_Size);
                *(int *)(this + 0x25ae0) = param_3;
                if (0 < param_3) {
                  return 0;
                }
                cVar4 = HSlog_ShouldLog(4);
                if (cVar4 == '\0') {
                  return 0;
                }
                puVar10 = FUN_180001320();
                if (0xf < (ulonglong)puVar10[3]) {
                  puVar10 = (undefined8 *)*puVar10;
                }
                HSlog_LogPrint(4,
                               "[%s] [ModuId:%d] [%s@%d] m_pDynamicInDataLen error, m_pDynamicInDataLen = %d"
                               ,puVar10,*(undefined4 *)(this + 0x24938));
                return 0;
              }
              uVar24 = 0;
              iVar6 = 0;
              if (*(longlong *)(this + 0x25d20) == 0) {
                uVar13 = _beginthreadex((void *)0x0,0,FUN_18000c9f0,this,0,(uint *)0x0);
                *(uintptr_t *)(this + 0x25d20) = uVar13;
                if (uVar13 == 0) {
                  cVar4 = HSlog_ShouldLog(4);
                  if (cVar4 == '\0') {
                    return -0x1ffffffe;
                  }
                  puVar10 = FUN_180001320();
                  if (0xf < (ulonglong)puVar10[3]) {
                    puVar10 = (undefined8 *)*puVar10;
                  }
                  pcVar19 = "[%s] [ModuId:%d] [%s@%d] Create thread failed";
                  goto LAB_180016490;
                }
              }
              if (*(longlong *)(this + 0x25d38) == 0) {
                pvVar14 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCWSTR)0x0);
                *(HANDLE *)(this + 0x25d38) = pvVar14;
                if (pvVar14 != (HANDLE)0x0) goto LAB_18001650d;
                cVar4 = HSlog_ShouldLog(4);
                if (cVar4 == '\0') {
                  return -0x1ffffffe;
                }
                puVar10 = FUN_180001320();
                if (0xf < (ulonglong)puVar10[3]) {
                  puVar10 = (undefined8 *)*puVar10;
                }
LAB_180016504:
                pcVar19 = "[%s] [ModuId:%d] [%s@%d] Create event failed";
LAB_180016490:
                HSlog_LogPrint(4,pcVar19,puVar10,*(undefined4 *)(this + 0x24938));
                return -0x1ffffffe;
              }
LAB_18001650d:
              if (*(longlong *)(this + 0x25d48) == 0) {
                pvVar14 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCWSTR)0x0);
                *(HANDLE *)(this + 0x25d48) = pvVar14;
                if (pvVar14 == (HANDLE)0x0) {
                  cVar4 = HSlog_ShouldLog(4);
                  if (cVar4 == '\0') {
                    return -0x1ffffffe;
                  }
                  puVar10 = FUN_180001320();
                  if (0xf < (ulonglong)puVar10[3]) {
                    puVar10 = (undefined8 *)*puVar10;
                  }
                  goto LAB_180016504;
                }
              }
              this[0x25d40] = (CMyAlgorithmManager)0x1;
              iVar28 = param_3 + 1;
              if (*(int *)(this + 0x25d30) < iVar28) {
                if (*(void **)(this + 0x25d28) != (void *)0x0) {
                  free(*(void **)(this + 0x25d28));
                  *(undefined8 *)(this + 0x25d28) = 0;
                }
                *(undefined4 *)(this + 0x25d30) = 0;
                pvVar15 = malloc((longlong)iVar28);
                *(void **)(this + 0x25d28) = pvVar15;
                if (pvVar15 == (void *)0x0) {
                  cVar4 = HSlog_ShouldLog(4);
                  if (cVar4 == '\0') {
                    return -0x1ffffffe;
                  }
                  puVar10 = FUN_180001320();
                  if (0xf < (ulonglong)puVar10[3]) {
                    puVar10 = (undefined8 *)*puVar10;
                  }
                  pcVar19 = "[%s] [ModuId:%d] [%s@%d] Create m_strThirdImageInfo failed";
                  goto LAB_180016490;
                }
                *(int *)(this + 0x25d30) = iVar28;
              }
              memset(*(void **)(this + 0x25d28),0,(longlong)*(int *)(this + 0x25d30));
              local_1a0._24_8_ = (_LIST_ENTRY *)0xf;
              local_1a0._16_8_ = (_LIST_ENTRY *)0x0;
              local_1a0._0_8_ = local_1a0._0_8_ & 0xffffffffffffff00;
              FUN_180001aa0((ulonglong *)local_1a0,&DAT_18002d7f2,0);
              if (*param_2 != '\0') {
                uVar24 = 0xffffffffffffffff;
                do {
                  uVar24 = uVar24 + 1;
                } while (param_2[uVar24] != '\0');
              }
              FUN_180001aa0((ulonglong *)local_1a0,param_2,uVar24);
              uVar24 = FUN_180025730((undefined8 *)local_1a0,"*IsWaitCopy:1",0,0xd);
              if (uVar24 == 0xffffffffffffffff) {
                memcpy_s(*(void **)(this + 0x25d28),(longlong)*(int *)(this + 0x25d30),param_2,_Size
                        );
                if (*(HANDLE *)(this + 0x25d38) != (HANDLE)0x0) {
                  SetEvent(*(HANDLE *)(this + 0x25d38));
                }
              }
              else {
                plVar11 = FUN_180023c50((longlong *)local_1a0,(longlong *)&local_180,0,uVar24);
                if ((longlong *)local_1a0 != plVar11) {
                  if ((_LIST_ENTRY *)0xf < (ulonglong)local_1a0._24_8_) {
                    operator_delete((void *)local_1a0._0_8_);
                  }
                  local_1a0._24_8_ = (_LIST_ENTRY *)0xf;
                  local_1a0._16_8_ = (_LIST_ENTRY *)0x0;
                  local_1a0._0_8_ = local_1a0._0_8_ & 0xffffffffffffff00;
                  FUN_180001c70((undefined8 *)local_1a0,plVar11);
                }
                if (0xf < local_168) {
                  operator_delete(local_180);
                }
                p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0;
                if ((_LIST_ENTRY *)0xf < (ulonglong)local_1a0._24_8_) {
                  p_Var29 = (PRTL_CRITICAL_SECTION_DEBUG)local_1a0._0_8_;
                }
                memcpy_s(*(void **)(this + 0x25d28),(longlong)*(int *)(this + 0x25d30),p_Var29,
                         local_1a0._16_8_);
                iVar28 = AddShareMemoryImgToList(this,*(char **)(this + 0x25d28));
                if (*(HANDLE *)(this + 0x25d48) != (HANDLE)0x0) {
                  SetEvent(*(HANDLE *)(this + 0x25d48));
                }
                if ((iVar28 != 0) && (cVar4 = HSlog_ShouldLog(4), iVar6 = iVar28, cVar4 != '\0')) {
                  puVar10 = FUN_180001320();
                  if (0xf < (ulonglong)puVar10[3]) {
                    puVar10 = (undefined8 *)*puVar10;
                  }
                  HSlog_LogPrint(4,
                                 "[%s] [ModuId:%d] [%s@%d] AddShareMemoryImgToList return erro [%x]"
                                 ,puVar10,*(undefined4 *)(this + 0x24938));
                }
              }
              if ((_LIST_ENTRY *)0xf < (ulonglong)local_1a0._24_8_) {
                operator_delete((void *)local_1a0._0_8_);
                return iVar6;
              }
              return iVar6;
            }
            local_1a0._0_8_ = this + 0x24898;
            local_1a0._8_8_ = (_RTL_CRITICAL_SECTION *)0x0;
            if ((PRTL_CRITICAL_SECTION_DEBUG)local_1a0._0_8_ != (PRTL_CRITICAL_SECTION_DEBUG)0x0) {
              EnterCriticalSection((LPCRITICAL_SECTION)local_1a0._0_8_);
            }
            p_Var26 = (LPCRITICAL_SECTION)(this + 0x248e8);
            local_178._0_4_ = 0;
            local_178._4_2_ = 0;
            local_178._6_2_ = 0;
            local_180 = p_Var26;
            if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
              EnterCriticalSection(p_Var26);
            }
            FUN_18000b680((longlong)(this + 0x24870),param_2);
            if (p_Var26 != (LPCRITICAL_SECTION)0x0) {
              LeaveCriticalSection(p_Var26);
            }
          }
LAB_1800151a6:
          p_Var26 = (LPCRITICAL_SECTION)(this + 0x24898);
          goto joined_r0x0001800151a9;
        }
        local_180 = (LPCRITICAL_SECTION)(this + 0x24898);
        iVar6 = 0;
        local_178._0_4_ = 0;
        local_178._4_2_ = 0;
        local_178._6_2_ = 0;
        if (local_180 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(local_180);
        }
        local_160 = (LPCRITICAL_SECTION)(this + 0x248e8);
        uStack_158 = 0;
        if (local_160 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(local_160);
        }
        sscanf(param_2,"%d");
        if (*(int *)(this + 0x25ad0) == 1) {
          lVar25 = FUN_18000b430((longlong)(this + 0x24870),*(int *)(this + 0x24878));
          FUN_18000b550((longlong)(this + 0x248c0),lVar25);
        }
        else if (*(int *)(this + 0x25ad0) == 2) {
          iVar22 = (int)(*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880) >> 0x3f);
          iVar28 = (int)((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880)) / 0x310) +
                   iVar22;
          iVar27 = -1;
          if (iVar28 != iVar22 && -1 < iVar28 - iVar22) {
            do {
              lVar25 = FUN_18000b430((longlong)(this + 0x24870),iVar6);
              if (lVar25 == 0) {
                cVar4 = HSlog_ShouldLog(2);
                if (cVar4 != '\0') {
                  puVar10 = FUN_180001320();
                  if (0xf < (ulonglong)puVar10[3]) {
                    puVar10 = (undefined8 *)*puVar10;
                  }
                  HSlog_LogPrint(2,
                                 "[%s] [ModuId:%d] [%s@%d] m_ImitateCircleListExecute get node is NULL : [%d]"
                                 ,puVar10,*(undefined4 *)(this + 0x24938));
                }
              }
              else {
                iVar27 = iVar6;
                if (*(int *)(lVar25 + 0x30c) == *(int *)(this + 0x248c8)) break;
                if (*(int *)(this + 0x248c8) <= *(int *)(lVar25 + 0x30c)) {
                  iVar27 = iVar6 + -1;
                  break;
                }
              }
              iVar6 = iVar6 + 1;
              iVar27 = -1;
            } while (iVar6 < (int)((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880)) /
                                  0x310));
          }
          *(int *)(this + 0x24878) = iVar27;
        }
        if ((LPCRITICAL_SECTION)(this + 0x248e8) != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection((LPCRITICAL_SECTION)(this + 0x248e8));
        }
      }
      p_Var26 = (LPCRITICAL_SECTION)(this + 0x24898);
joined_r0x0001800151a9:
      if (p_Var26 == (LPCRITICAL_SECTION)0x0) {
        return 0;
      }
      LeaveCriticalSection(p_Var26);
      return 0;
    }
    cVar4 = HSlog_ShouldLog(2);
    if (cVar4 != '\0') {
      puVar10 = FUN_180001320();
      if (0xf < (ulonglong)puVar10[3]) {
        puVar10 = (undefined8 *)*puVar10;
      }
      HSlog_LogPrint(2,"[%s] [ModuId:%d] [%s@%d] SubscribeFolderPath",puVar10,
                     *(undefined4 *)(this + 0x24938));
    }
    pwVar9 = (wchar_t *)FUN_18000aca0(local_1a0,param_2);
    if (7 < *(ulonglong *)(pwVar9 + 0xc)) {
      pwVar9 = *(wchar_t **)pwVar9;
    }
    eVar7 = _waccess_s(pwVar9,0);
    if ((_LIST_ENTRY *)0x7 < (ulonglong)local_1a0._24_8_) {
      operator_delete((void *)local_1a0._0_8_);
    }
    if (eVar7 == 0) {
      pCVar18 = this + 0x25ca0;
      pCVar17 = pCVar18;
      if (0xf < *(ulonglong *)(this + 0x25cb8)) {
        pCVar17 = *(CMyAlgorithmManager **)pCVar18;
      }
      if (*pCVar17 == (CMyAlgorithmManager)0x0) {
        if (*param_2 == '\0') {
          uVar24 = 0;
        }
        else {
          uVar24 = 0xffffffffffffffff;
          do {
            uVar24 = uVar24 + 1;
          } while (param_2[uVar24] != '\0');
        }
        FUN_180001aa0((ulonglong *)pCVar18,param_2,uVar24);
        pwVar9 = (wchar_t *)FUN_18000aca0(local_1a0,param_2);
        if (7 < *(ulonglong *)(pwVar9 + 0xc)) {
          pwVar9 = *(wchar_t **)pwVar9;
        }
        Add_WatchSubFolder(this,pwVar9);
        if ((_LIST_ENTRY *)0x7 < (ulonglong)local_1a0._24_8_) {
          operator_delete((void *)local_1a0._0_8_);
        }
        *(undefined4 *)(this + 0x25cc0) = 1;
        return 0;
      }
      pCVar17 = pCVar18;
      if (0xf < *(ulonglong *)(this + 0x25cb8)) {
        pCVar17 = *(CMyAlgorithmManager **)pCVar18;
      }
      pcVar19 = param_2;
      do {
        cVar4 = *pcVar19;
        cVar2 = pcVar19[(longlong)pCVar17 - (longlong)param_2];
        if (cVar4 != cVar2) break;
        pcVar19 = pcVar19 + 1;
      } while (cVar2 != '\0');
      if (cVar4 == cVar2) {
        return 0;
      }
      pCVar17 = pCVar18;
      if (0xf < *(ulonglong *)(this + 0x25cb8)) {
        pCVar17 = *(CMyAlgorithmManager **)pCVar18;
      }
      pwVar9 = (wchar_t *)FUN_18000aca0(local_1a0,(LPCSTR)pCVar17);
      if (7 < *(ulonglong *)(pwVar9 + 0xc)) {
        pwVar9 = *(wchar_t **)pwVar9;
      }
      Del_WatchSubFolder(this,pwVar9);
      if ((_LIST_ENTRY *)0x7 < (ulonglong)local_1a0._24_8_) {
        operator_delete((void *)local_1a0._0_8_);
      }
      if (*param_2 == '\0') {
        uVar24 = 0;
      }
      else {
        uVar24 = 0xffffffffffffffff;
        do {
          uVar24 = uVar24 + 1;
        } while (param_2[uVar24] != '\0');
      }
      FUN_180001aa0((ulonglong *)pCVar18,param_2,uVar24);
      pwVar9 = (wchar_t *)FUN_18000aca0(local_1a0,param_2);
      if (7 < *(ulonglong *)(pwVar9 + 0xc)) {
        pwVar9 = *(wchar_t **)pwVar9;
      }
      Add_WatchSubFolder(this,pwVar9);
      if ((_LIST_ENTRY *)0x7 < (ulonglong)local_1a0._24_8_) {
        operator_delete((void *)local_1a0._0_8_);
      }
      cVar4 = HSlog_ShouldLog(2);
      if (cVar4 != '\0') {
        puVar10 = FUN_180001320();
        if (0xf < (ulonglong)puVar10[3]) {
          puVar10 = (undefined8 *)*puVar10;
        }
        HSlog_LogPrint(2,
                       "[%s] [ModuId:%d] [%s@%d] SubscribeFolderPath: Image path changed begin, path=%s"
                       ,puVar10,*(undefined4 *)(this + 0x24938));
      }
      plVar11 = FUN_180023b40((longlong *)local_1a0,(longlong *)pCVar18);
      iVar6 = UpdateImageFilesListFromDir(this,plVar11);
      if ((iVar6 != 0) && (cVar4 = HSlog_ShouldLog(4), cVar4 != '\0')) {
        puVar10 = FUN_180001320();
        if (0xf < (ulonglong)puVar10[3]) {
          puVar10 = (undefined8 *)*puVar10;
        }
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] UpdateImageFilesListFromDir failed",puVar10,
                       *(undefined4 *)(this + 0x24938));
      }
      *(undefined4 *)(this + 0x25cc0) = 5;
      cVar4 = HSlog_ShouldLog(2);
      if (cVar4 == '\0') {
        return 0;
      }
      puVar10 = FUN_180001320();
      if (0xf < (ulonglong)puVar10[3]) {
        puVar10 = (undefined8 *)*puVar10;
      }
      HSlog_LogPrint(2,
                     "[%s] [ModuId:%d] [%s@%d] SubscribeFolderPath: Image path changed end, path=%s"
                     ,puVar10,*(undefined4 *)(this + 0x24938));
      return 0;
    }
    cVar4 = HSlog_ShouldLog(4);
    if (cVar4 == '\0') {
      return 0;
    }
    puVar10 = FUN_180001320();
    if (0xf < (ulonglong)puVar10[3]) {
      puVar10 = (undefined8 *)*puVar10;
    }
  }
  pcVar19 = "[%s] [ModuId:%d] [%s@%d] SubscribeFolderPath: Image file not exist, path=%s";
LAB_180014747:
  HSlog_LogPrint(4,pcVar19,puVar10,*(undefined4 *)(this + 0x24938));
  return 0;
  while (lVar23 = lVar25 + 1, lVar25 + 1 != 6) {
LAB_180014f10:
    lVar25 = lVar23;
    if (param_2[lVar25] != "False"[lVar25]) goto LAB_180014ef4;
  }
  this[1000] = (CMyAlgorithmManager)0x0;
  local_160 = (LPCRITICAL_SECTION)0x0;
  uStack_158 = 0;
  iVar6 = VM_M_SetBinayData(*(undefined4 *)(this + 0x259ac),"ClearCacheImage",&local_160,
                            (int)lVar25 + 0xb);
  if (iVar6 == 0) {
    return 0;
  }
  cVar4 = HSlog_ShouldLog(4);
  if (cVar4 == '\0') {
    return 0;
  }
  puVar10 = FUN_180001320();
  if (0xf < (ulonglong)puVar10[3]) {
    puVar10 = (undefined8 *)*puVar10;
  }
  pcVar19 = "[%s] [ModuId:%d] [%s@%d] ClearCacheImage return [%x]";
  goto LAB_180014747;
LAB_180014e60:
  do {
    lVar25 = lVar23 + 1;
    if (param_2[lVar23] != "False"[lVar23]) {
      *(undefined4 *)(this + 0x1a4) = 0x65757254;
      this[0x1a8] = (CMyAlgorithmManager)0x0;
      return 0;
    }
    lVar23 = lVar25;
  } while (lVar25 != 6);
LAB_180014e74:
  pcVar19 = param_2;
  do {
    cVar4 = *pcVar19;
    pcVar19[(longlong)(this + (0x1a4 - (longlong)param_2))] = cVar4;
    pcVar19 = pcVar19 + 1;
  } while (cVar4 != '\0');
  return 0;
LAB_180014dc0:
  do {
    lVar25 = lVar23 + 1;
    if (param_2[lVar23] != "False"[lVar23]) {
      *(undefined4 *)(this + 0xa4) = 0x65757254;
      this[0xa8] = (CMyAlgorithmManager)0x0;
      return 0;
    }
    lVar23 = lVar25;
  } while (lVar25 != 6);
LAB_180014dd4:
  pcVar19 = param_2;
  do {
    cVar4 = *pcVar19;
    pcVar19[(longlong)(this + (0xa4 - (longlong)param_2))] = cVar4;
    pcVar19 = pcVar19 + 1;
  } while (cVar4 != '\0');
  return 0;
LAB_180014bb0:
  do {
    lVar25 = lVar23 + 1;
    if (param_2[lVar23] != "False"[lVar23]) {
      return 0;
    }
    lVar23 = lVar25;
  } while (lVar25 != 6);
LAB_180014bc8:
  pcVar19 = param_2;
  do {
    cVar4 = *pcVar19;
    pcVar19[(longlong)(this + (0x25b10 - (longlong)param_2))] = cVar4;
    pcVar19 = pcVar19 + 1;
  } while (cVar4 != '\0');
  return 0;
}

