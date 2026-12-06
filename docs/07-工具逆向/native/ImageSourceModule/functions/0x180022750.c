// rea decompile_all
// name: CMyAlgorithmManager::GetImageFilesPathNameFromDir
// address: 0x180022750
// body: available
// range: 0x180022750-0x180023157 inclusive
// range: 0x18002316a-0x18002318c inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800230e7 to 0x180029aa4 MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180022abc) */
/* WARNING: Removing unreachable block (ram,0x000180022a48) */
/* WARNING: Removing unreachable block (ram,0x000180022b78) */
/* WARNING: Type propagation algorithm not settling */
/* public: class std::vector<class std::basic_string<char,struct std::char_traits<char>,class
   std::allocator<char> >,class std::allocator<class std::basic_string<char,struct
   std::char_traits<char>,class std::allocator<char> > > > __cdecl
   CMyAlgorithmManager::GetImageFilesPathNameFromDir(class std::basic_string<char,struct
   std::char_traits<char>,class std::allocator<char> >) __ptr64 */

undefined8 * __thiscall
CMyAlgorithmManager::GetImageFilesPathNameFromDir
          (CMyAlgorithmManager *this,undefined8 *param_2,undefined8 *param_3)

{
  char cVar1;
  uint uVar2;
  BOOL BVar3;
  DWORD DVar4;
  ulonglong *puVar5;
  CHAR *pCVar6;
  HANDLE hFindFile;
  void *pvVar7;
  char *pcVar8;
  undefined1 *puVar9;
  undefined1 *puVar10;
  LPCSTR lpFileName;
  longlong lVar11;
  char *pcVar12;
  longlong lVar13;
  ulonglong uVar14;
  longlong *plVar15;
  ulonglong uVar16;
  longlong lVar17;
  CMyAlgorithmManager *this_00;
  size_t sVar18;
  undefined8 *puVar19;
  longlong *plVar20;
  longlong *plVar21;
  ulonglong uVar22;
  ulonglong uVar23;
  undefined1 auStack_2c8 [32];
  char *local_2a8;
  undefined4 local_2a0;
  longlong *local_298;
  longlong *plStack_290;
  longlong *local_288;
  HANDLE local_280;
  CMyAlgorithmManager *local_278;
  int local_270 [2];
  undefined8 *local_268;
  undefined4 local_260;
  undefined8 *local_258;
  longlong *local_250;
  CMyAlgorithmManager *local_248;
  longlong *local_240;
  undefined8 local_238;
  undefined8 *local_230;
  ulonglong local_228 [2];
  longlong local_218;
  ulonglong local_210;
  CHAR local_208;
  undefined7 uStack_207;
  undefined8 local_1f8;
  ulonglong local_1f0;
  longlong local_1e8 [2];
  ulonglong local_1d8;
  ulonglong local_1d0;
  longlong local_1c8 [2];
  undefined8 local_1b8;
  ulonglong local_1b0;
  undefined1 local_1a8;
  undefined7 uStack_1a7;
  undefined8 local_198;
  ulonglong local_190;
  _WIN32_FIND_DATAA local_188;
  ulonglong local_48;
  
                    /* 0x22750  22
                       ?GetImageFilesPathNameFromDir@CMyAlgorithmManager@@QEAA?AV?$vector@V?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@V?$allocator@V?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@@2@@std@@V?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@3@@Z
                        */
  local_238 = 0xfffffffffffffffe;
  local_48 = DAT_18003c000 ^ (ulonglong)auStack_2c8;
  plVar21 = (longlong *)0x0;
  local_260 = 0;
  local_298 = (longlong *)0x0;
  plStack_290 = (longlong *)0x0;
  local_288 = (longlong *)0x0;
  local_1f0 = 0xf;
  local_1f8 = 0;
  local_208 = '\0';
  local_278 = this;
  local_268 = param_2;
  local_258 = param_2;
  local_248 = this;
  local_230 = param_3;
  puVar5 = FUN_180026d60((ulonglong *)&local_1a8,param_3);
  pCVar6 = (CHAR *)FUN_180026e20(local_1c8,puVar5);
  if (&local_208 != pCVar6) {
    if (0xf < local_1f0) {
      operator_delete((void *)CONCAT71(uStack_207,local_208));
    }
    local_1f0 = 0xf;
    local_1f8 = 0;
    local_208 = '\0';
    FUN_180001c70((undefined8 *)&local_208,(undefined8 *)pCVar6);
  }
  if (0xf < local_1b0) {
    operator_delete((void *)CONCAT71(local_1c8[0]._1_7_,(undefined1)local_1c8[0]));
  }
  local_1b0 = 0xf;
  local_1b8 = 0;
  local_1c8[0]._0_1_ = 0;
  if (0xf < local_190) {
    operator_delete((void *)CONCAT71(uStack_1a7,local_1a8));
  }
  lpFileName = &local_208;
  if (0xf < local_1f0) {
    lpFileName = (LPCSTR)CONCAT71(uStack_207,local_208);
  }
  hFindFile = FindFirstFileA(lpFileName,&local_188);
  plVar15 = plStack_290;
  plVar20 = local_298;
  local_280 = hFindFile;
  if (hFindFile == (HANDLE)0xffffffffffffffff) {
    cVar1 = HSlog_ShouldLog(4);
    if (cVar1 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar19 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar19 = DAT_18003cee0;
      }
      local_2a0 = 0x1756;
      local_2a8 = "CMyAlgorithmManager::GetImageFilesPathNameFromDir";
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] FindFirstFileA: Get file name error.",puVar19,
                     *(undefined4 *)(this + 0x24938));
    }
    *param_2 = 0;
    param_2[1] = 0;
    param_2[2] = 0;
    if (0xf < local_1f0) {
      operator_delete((void *)CONCAT71(uStack_207,local_208));
    }
    local_1f0 = 0xf;
    local_1f8 = 0;
    local_208 = '\0';
    if (0xf < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
    param_3[3] = 0xf;
    param_3[2] = 0;
    *(undefined1 *)param_3 = 0;
  }
  else {
    do {
      uVar23 = 0;
      if (((byte)local_188.dwFileAttributes & 0x10) == 0) {
        local_210 = 0xf;
        local_218 = 0;
        local_228[0]._0_1_ = 0;
        if (local_188.cFileName[0] != '\0') {
          uVar16 = 0xffffffffffffffff;
          do {
            uVar23 = uVar16 + 1;
            lVar11 = uVar16 + 1;
            uVar16 = uVar23;
          } while (local_188.cFileName[lVar11] != '\0');
        }
        FUN_180001aa0(local_228,local_188.cFileName,uVar23);
        if (local_218 != 0) {
          puVar10 = (undefined1 *)local_228;
          if (0xf < local_210) {
            puVar10 = (undefined1 *)CONCAT71(local_228[0]._1_7_,(undefined1)local_228[0]);
          }
          for (pcVar12 = puVar10 + local_218 + -1;
              (pvVar7 = memchr(&DAT_180031960,(int)*pcVar12,1), pvVar7 == (void *)0x0 &&
              (pcVar8 = (char *)FUN_180001bd0(local_228), pcVar12 != pcVar8));
              pcVar12 = pcVar12 + -1) {
          }
        }
        lVar11 = local_218;
        if (local_218 == 0) {
LAB_180022b59:
          lVar17 = -1;
          puVar10 = (undefined1 *)CONCAT71(local_228[0]._1_7_,(undefined1)local_228[0]);
        }
        else {
          puVar10 = (undefined1 *)local_228;
          if (0xf < local_210) {
            puVar10 = (undefined1 *)CONCAT71(local_228[0]._1_7_,(undefined1)local_228[0]);
          }
          pcVar12 = puVar10 + local_218 + -1;
          while (pvVar7 = memchr(&DAT_180031960,(int)*pcVar12,1), pvVar7 == (void *)0x0) {
            pcVar8 = (char *)FUN_180001bd0(local_228);
            if (pcVar12 == pcVar8) goto LAB_180022b59;
            pcVar12 = pcVar12 + -1;
          }
          puVar10 = (undefined1 *)CONCAT71(local_228[0]._1_7_,(undefined1)local_228[0]);
          puVar9 = (undefined1 *)local_228;
          if (0xf < local_210) {
            puVar9 = puVar10;
          }
          lVar17 = (longlong)pcVar12 - (longlong)puVar9;
        }
        if (local_218 == 0) {
LAB_180022bf1:
          lVar13 = -1;
        }
        else {
          puVar9 = (undefined1 *)local_228;
          if (0xf < local_210) {
            puVar9 = puVar10;
          }
          pcVar12 = puVar9 + local_218 + -1;
          while (pvVar7 = memchr(&DAT_180031960,(int)*pcVar12,1), pvVar7 == (void *)0x0) {
            pcVar8 = (char *)FUN_180001bd0(local_228);
            if (pcVar12 == pcVar8) goto LAB_180022bf1;
            pcVar12 = pcVar12 + -1;
          }
          puVar10 = (undefined1 *)local_228;
          if (0xf < local_210) {
            puVar10 = (undefined1 *)CONCAT71(local_228[0]._1_7_,(undefined1)local_228[0]);
          }
          lVar13 = (longlong)pcVar12 - (longlong)puVar10;
        }
        FUN_180023c50((longlong *)local_228,local_1e8,lVar13 + 1,(lVar11 - lVar17) - 1);
        uVar16 = local_1d0;
        uVar23 = local_1d8;
        puVar10 = (undefined1 *)CONCAT71(local_1e8[0]._1_7_,(undefined1)local_1e8[0]);
        puVar9 = (undefined1 *)local_1e8;
        if (0xf < local_1d0) {
          puVar9 = puVar10;
        }
        sVar18 = 3;
        if (local_1d8 < 3) {
          sVar18 = local_1d8;
        }
        if (sVar18 == 0) {
          uVar2 = 0;
        }
        else {
          uVar2 = memcmp(puVar9,&DAT_180031964,sVar18);
        }
        if (uVar2 == 0) {
          if (uVar23 < 3) {
            uVar2 = 0xffffffff;
          }
          else {
            uVar2 = (uint)(uVar23 != 3);
          }
        }
        if (uVar2 == 0) {
LAB_180022d7e:
          puVar5 = FUN_180026d60((ulonglong *)&local_1a8,param_3);
          FUN_180026e60(local_1c8,(longlong *)puVar5,local_228);
          if (0xf < local_190) {
            operator_delete((void *)CONCAT71(uStack_1a7,local_1a8));
          }
          local_190 = 0xf;
          uVar23 = 0;
          local_198 = 0;
          local_1a8 = 0;
          if ((local_1c8 < plVar15) && (plVar20 <= local_1c8)) {
            uVar16 = (longlong)local_1c8 - (longlong)plVar20;
            if ((plVar15 == plVar21) && ((longlong)plVar21 - (longlong)plVar15 >> 5 == 0)) {
              lVar17 = (longlong)plVar15 - (longlong)plVar20 >> 5;
              lVar11 = 0x7ffffffffffffff;
              if (lVar17 == 0x7ffffffffffffff) {
                std::_Xlength_error("vector<T> too long");
              }
              uVar14 = lVar17 + 1;
              uVar22 = (longlong)plVar21 - (longlong)plVar20 >> 5;
              if (uVar22 <= lVar11 - (uVar22 >> 1)) {
                uVar23 = uVar22 + (uVar22 >> 1);
              }
              if (uVar23 < uVar14) {
                uVar23 = uVar14;
              }
              FUN_180026460(&local_298,uVar23);
              plVar15 = plStack_290;
              plVar20 = local_298;
              plVar21 = local_288;
            }
            local_250 = plVar15;
            local_240 = plVar15;
            if (plVar15 != (longlong *)0x0) {
              plVar15[3] = 0xf;
              plVar15[2] = 0;
              *(undefined1 *)plVar15 = 0;
              FUN_180001ce0(plVar15,(longlong *)((longlong)plVar20 + (uVar16 & 0xffffffffffffffe0)),
                            0,0xffffffffffffffff);
            }
          }
          else {
            if ((plVar15 == plVar21) && ((longlong)plVar21 - (longlong)plVar15 >> 5 == 0)) {
              lVar17 = (longlong)plVar15 - (longlong)plVar20 >> 5;
              lVar11 = 0x7ffffffffffffff;
              if (lVar17 == 0x7ffffffffffffff) {
                std::_Xlength_error("vector<T> too long");
              }
              uVar16 = lVar17 + 1;
              uVar14 = (longlong)plVar21 - (longlong)plVar20 >> 5;
              if (uVar14 <= lVar11 - (uVar14 >> 1)) {
                uVar23 = uVar14 + (uVar14 >> 1);
              }
              if (uVar23 < uVar16) {
                uVar23 = uVar16;
              }
              FUN_180026460(&local_298,uVar23);
              plVar15 = plStack_290;
              plVar20 = local_298;
              plVar21 = local_288;
            }
            local_250 = plVar15;
            local_240 = plVar15;
            if (plVar15 != (longlong *)0x0) {
              plVar15[3] = 0xf;
              plVar15[2] = 0;
              *(undefined1 *)plVar15 = 0;
              FUN_180001ce0(plVar15,local_1c8,0,0xffffffffffffffff);
            }
          }
          plVar15 = plVar15 + 4;
          plStack_290 = plVar15;
          if (0xf < local_1b0) {
            operator_delete((void *)CONCAT71(local_1c8[0]._1_7_,(undefined1)local_1c8[0]));
          }
          puVar10 = (undefined1 *)CONCAT71(local_1e8[0]._1_7_,(undefined1)local_1e8[0]);
          uVar16 = local_1d0;
        }
        else {
          puVar9 = (undefined1 *)local_1e8;
          if (0xf < uVar16) {
            puVar9 = puVar10;
          }
          sVar18 = 3;
          if (uVar23 < 3) {
            sVar18 = uVar23;
          }
          if (sVar18 == 0) {
            uVar2 = 0;
          }
          else {
            uVar2 = memcmp(puVar9,&DAT_180031968,sVar18);
          }
          if (uVar2 == 0) {
            if (uVar23 < 3) {
              uVar2 = 0xffffffff;
            }
            else {
              uVar2 = (uint)(uVar23 != 3);
            }
          }
          if (uVar2 == 0) goto LAB_180022d7e;
          puVar9 = (undefined1 *)local_1e8;
          if (0xf < uVar16) {
            puVar9 = puVar10;
          }
          sVar18 = 3;
          if (uVar23 < 3) {
            sVar18 = uVar23;
          }
          if (sVar18 == 0) {
            uVar2 = 0;
          }
          else {
            uVar2 = memcmp(puVar9,&DAT_18003196c,sVar18);
          }
          if (uVar2 == 0) {
            if (uVar23 < 3) {
              uVar2 = 0xffffffff;
            }
            else {
              uVar2 = (uint)(uVar23 != 3);
            }
          }
          if (uVar2 == 0) goto LAB_180022d7e;
          puVar9 = (undefined1 *)local_1e8;
          if (0xf < uVar16) {
            puVar9 = puVar10;
          }
          sVar18 = 3;
          if (uVar23 < 3) {
            sVar18 = uVar23;
          }
          if (sVar18 == 0) {
            uVar2 = 0;
          }
          else {
            uVar2 = memcmp(puVar9,&DAT_180031970,sVar18);
          }
          if (uVar2 == 0) {
            if (uVar23 < 3) {
              uVar2 = 0xffffffff;
            }
            else {
              uVar2 = (uint)(uVar23 != 3);
            }
          }
          if (uVar2 == 0) goto LAB_180022d7e;
        }
        if (0xf < uVar16) {
          operator_delete(puVar10);
        }
        local_1d0 = 0xf;
        local_1d8 = 0;
        local_1e8[0]._0_1_ = 0;
        hFindFile = local_280;
        if (0xf < local_210) {
          operator_delete((void *)CONCAT71(local_228[0]._1_7_,(undefined1)local_228[0]));
          hFindFile = local_280;
        }
      }
      BVar3 = FindNextFileA(hFindFile,&local_188);
    } while (BVar3 != 0);
    DVar4 = GetLastError();
    this_00 = local_278;
    if ((DVar4 != 0x12) && (cVar1 = HSlog_ShouldLog(4), this_00 = local_278, cVar1 != '\0')) {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      this_00 = local_278;
      puVar19 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar19 = DAT_18003cee0;
      }
      local_2a0 = 0x176c;
      local_2a8 = "CMyAlgorithmManager::GetImageFilesPathNameFromDir";
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] FindFirstFile error.",puVar19,
                     *(undefined4 *)(local_278 + 0x24938));
    }
    FindClose(hFindFile);
    local_270[0] = SortImageNameInFolder
                             (this_00,(vector<std::basic_string<char,std::char_traits<char>,std::allocator<char>_>,std::allocator<std::basic_string<char,std::char_traits<char>,std::allocator<char>_>_>_>
                                       *)&local_298);
    param_2 = local_258;
    if (local_270[0] != 0) {
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_270,(ThrowInfo *)&DAT_180038fb8);
    }
    *local_258 = plVar20;
    local_258[1] = plVar15;
    local_258[2] = plVar21;
    if (0xf < local_1f0) {
      operator_delete((void *)CONCAT71(uStack_207,local_208));
    }
    local_1f0 = 0xf;
    local_1f8 = 0;
    local_208 = '\0';
    if (0xf < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
    param_3[3] = 0xf;
    param_3[2] = 0;
    *(undefined1 *)param_3 = 0;
  }
  return param_2;
}

