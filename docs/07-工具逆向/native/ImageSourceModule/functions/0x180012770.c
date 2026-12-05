// rea decompile_all
// name: CMyAlgorithmManager::GetParam
// address: 0x180012770
// body: available
// range: 0x180012770-0x18001348a inclusive
// range: 0x180013490-0x180013c13 inclusive
// range: 0x180013c46-0x180013e1f inclusive
// range: 0x180013e38-0x1800145b8 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180012df1 with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x180012f43 with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x180013a8a to 0x180029aa4 MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: virtual int __cdecl CMyAlgorithmManager::GetParam(char const * __ptr64,char *
   __ptr64,int,int * __ptr64) __ptr64 */

int __thiscall
CMyAlgorithmManager::GetParam
          (CMyAlgorithmManager *this,char *param_1,char *param_2,int param_3,int *param_4)

{
  longlong lVar1;
  code *pcVar2;
  LPCRITICAL_SECTION lpCriticalSection;
  HANDLE pvVar3;
  char cVar4;
  int iVar5;
  _MVD_PIXEL_FORMAT_ _Var6;
  eCHANNEL_TYPE eVar7;
  uint uVar8;
  CMyAlgorithmManager *pCVar9;
  undefined8 *puVar10;
  void *pvVar11;
  longlong *plVar12;
  basic_ostream<char,std::char_traits<char>_> *pbVar13;
  longlong lVar14;
  CMyAlgorithmManager *pCVar15;
  uint uVar16;
  ulonglong uVar17;
  size_t _MaxCount;
  ulonglong uVar18;
  ulonglong uVar19;
  char *pcVar20;
  int iVar21;
  LPCRITICAL_SECTION p_Var22;
  rsize_t _SizeInBytes;
  ulonglong uVar23;
  undefined1 auStack_278 [32];
  CMyAlgorithmManager *local_258;
  undefined4 local_250;
  eCHANNEL_TYPE local_248;
  eCHANNEL_TYPE local_238 [2];
  char *local_230;
  LPCRITICAL_SECTION local_228;
  LPCRITICAL_SECTION local_220;
  int local_218 [2];
  undefined4 local_210;
  int *local_208;
  CMyAlgorithmManager *local_200;
  LPCRITICAL_SECTION local_1f8;
  HANDLE pvStack_1f0;
  LPCRITICAL_SECTION local_1e8;
  HANDLE pvStack_1e0;
  char *local_1d8;
  undefined4 local_1c8 [2];
  undefined8 local_1c0;
  undefined8 local_1b0;
  basic_iostream<char,std::char_traits<char>_> local_1a8 [16];
  basic_ostream<char,std::char_traits<char>_> local_198 [136];
  basic_ios<char,std::char_traits<char>_> local_110 [104];
  undefined1 local_a8;
  undefined7 uStack_a7;
  longlong local_98;
  ulonglong local_90;
  CMyAlgorithmManager local_88;
  undefined7 uStack_87;
  longlong local_78;
  ulonglong local_70;
  ulonglong local_68;
  
                    /* 0x12770  23  ?GetParam@CMyAlgorithmManager@@UEAAHPEBDPEADHPEAH@Z */
  local_1b0 = 0xfffffffffffffffe;
  local_68 = DAT_18003c000 ^ (ulonglong)auStack_278;
  _SizeInBytes = (rsize_t)param_3;
  local_208 = param_4;
  if (param_1 == (char *)0x0) {
    return -0x1fffffff;
  }
  if (param_2 == (char *)0x0) {
    return -0x1fffffff;
  }
  p_Var22 = (LPCRITICAL_SECTION)(this + 0x24898);
  uVar17 = 0;
  pvStack_1e0 = (HANDLE)0x0;
  local_230 = param_2;
  local_228 = p_Var22;
  local_218[0] = param_3;
  local_200 = this;
  local_1e8 = p_Var22;
  local_1d8 = param_2;
  if (p_Var22 != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(p_Var22);
  }
  local_220 = (LPCRITICAL_SECTION)(this + 0x248e8);
  pvStack_1f0 = (HANDLE)0x0;
  local_1f8 = local_220;
  if (local_220 != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(local_220);
  }
  local_90 = 0xf;
  local_98 = 0;
  local_a8 = 0;
  uVar23 = 0xffffffffffffffff;
  uVar19 = uVar17;
  if (*param_1 != '\0') {
    uVar19 = 0xffffffffffffffff;
    do {
      uVar19 = uVar19 + 1;
    } while (param_1[uVar19] != '\0');
  }
  FUN_180001aa0((ulonglong *)&local_a8,param_1,uVar19);
  iVar5 = strcmp("PictureNumber",param_1);
  if (iVar5 == 0) {
    _MaxCount = (size_t)(param_3 + -1);
    local_258 = (CMyAlgorithmManager *)CONCAT44(local_258._4_4_,*(undefined4 *)(this + 0xa0));
    pcVar20 = "%d";
    goto LAB_180012aee;
  }
  iVar5 = strcmp("IsSubscribeFolderMode",param_1);
  if (iVar5 == 0) {
    if (this[0x25c98] != (CMyAlgorithmManager)0x0) {
      builtin_strncpy(param_2,"True",5);
      goto LAB_180012b9a;
    }
  }
  else {
    iVar5 = strcmp("RefreshImage",param_1);
    if (iVar5 == 0) {
      if (this[0x25c99] != (CMyAlgorithmManager)0x0) {
        builtin_strncpy(param_2,"True",5);
        goto LAB_180012b9a;
      }
    }
    else {
      iVar5 = strcmp("TriggerProcessRun",param_1);
      if (iVar5 != 0) {
        iVar5 = strcmp("SubscribeFolderPath",param_1);
        if (iVar5 == 0) {
          local_258 = this + 0x25ca0;
          if (0xf < *(ulonglong *)(this + 0x25cb8)) {
            local_258 = *(CMyAlgorithmManager **)local_258;
          }
LAB_180012ae0:
          _MaxCount = (size_t)(param_3 + -1);
LAB_180012ae7:
          pcVar20 = "%s";
        }
        else {
          iVar5 = strcmp("ShowImageName",param_1);
          if (iVar5 == 0) {
            local_258 = this + 0x25b10;
            goto LAB_180012ae0;
          }
          iVar5 = strcmp("PathCache",param_1);
          if (iVar5 == 0) {
            _MaxCount = (size_t)(param_3 + -1);
            local_258 = (CMyAlgorithmManager *)
                        CONCAT44(local_258._4_4_,*(undefined4 *)(this + 0x25d68));
            pcVar20 = "%d";
            goto LAB_180012aee;
          }
          iVar5 = strcmp("StitchEnable",param_1);
          if (iVar5 == 0) {
            if (this[0x25c18] != (CMyAlgorithmManager)0x0) {
              builtin_strncpy(param_2,"True",5);
              goto LAB_180012b9a;
            }
            goto LAB_180014131;
          }
          iVar5 = strcmp("StitchStartHeight",param_1);
          if (iVar5 != 0) {
            iVar5 = strcmp("StitchHeight",param_1);
            if (iVar5 == 0) {
              _MaxCount = (size_t)(param_3 + -1);
              local_258 = (CMyAlgorithmManager *)
                          CONCAT44(local_258._4_4_,*(undefined4 *)(this + 0x25c64));
              pcVar20 = "%d";
              goto LAB_180012aee;
            }
            iVar5 = strcmp("ClearTrigger",param_1);
            if (iVar5 == 0) {
              if (this[0x25c71] != (CMyAlgorithmManager)0x0) {
                builtin_strncpy(param_2,"True",5);
                goto LAB_180012b9a;
              }
              goto LAB_180014131;
            }
            iVar5 = strcmp("AutoPlay",param_1);
            if (iVar5 == 0) {
              local_258 = this + 0xa4;
              goto LAB_180012ae0;
            }
            iVar5 = strcmp("SolSaveImageData",param_1);
            if (iVar5 == 0) {
              local_258 = this + 0x1a4;
              goto LAB_180012ae0;
            }
            iVar5 = strcmp("PixelFormat",param_1);
            uVar19 = uVar17;
            if (iVar5 == 0) {
              do {
                uVar23 = uVar19;
                if (this[uVar23 + 0x2a4] != *(CMyAlgorithmManager *)(&DAT_18002ec9c + uVar23))
                goto LAB_180012b50;
                uVar19 = uVar23 + 1;
              } while (uVar23 + 1 != 6);
              uVar17 = (ulonglong)((int)uVar23 - 4);
              goto LAB_18001405c;
            }
            iVar5 = strcmp("AddImage",param_1);
            if (iVar5 == 0) {
              if (*(longlong *)(this + 0x248d0) != *(longlong *)(this + 0x248d8)) {
                pCVar9 = (CMyAlgorithmManager *)
                         FUN_18000b430((longlong)(this + 0x248c0),*(int *)(this + 0x248c8));
                if (pCVar9 != (CMyAlgorithmManager *)0x0) {
                  local_258 = pCVar9;
                  _snprintf_s(param_2,(longlong)(param_3 + -1),(longlong)(param_3 + -1),"%s");
                }
                goto LAB_180012b9a;
              }
              goto LAB_180012b97;
            }
            iVar5 = strcmp("PictureWidth",param_1);
            if (iVar5 == 0) {
              uVar17 = (ulonglong)*(uint *)(this + 0x3a4);
LAB_18001405c:
              sprintf(param_2,"%d",uVar17);
              goto LAB_180012b9a;
            }
            iVar5 = strcmp("PictureHeight",param_1);
            if (iVar5 == 0) {
              uVar17 = (ulonglong)*(uint *)(this + 0x3a8);
              goto LAB_18001405c;
            }
            iVar5 = strcmp("Interval",param_1);
            if (iVar5 == 0) {
              uVar17 = (ulonglong)*(uint *)(this + 0x3ac);
              goto LAB_18001405c;
            }
            iVar5 = strcmp("InitialSN",param_1);
            if (iVar5 == 0) {
              if (100000 < *(int *)(this + 0x3b0)) {
                *(undefined4 *)(this + 0x3b0) = 100000;
              }
              local_258 = (CMyAlgorithmManager *)
                          CONCAT44(local_258._4_4_,*(undefined4 *)(this + 0x3b0));
              _snprintf_s(param_2,_SizeInBytes,(longlong)(param_3 + -1),"%d");
              goto LAB_180012b9a;
            }
            iVar5 = strcmp("TriggerStringEnable",param_1);
            if (iVar5 == 0) {
              if (this[1000] != (CMyAlgorithmManager)0x0) {
                builtin_strncpy(param_2,"True",5);
                goto LAB_180012b9a;
              }
              goto LAB_180014131;
            }
            iVar5 = strcmp("CurrentImagePath",param_1);
            if (iVar5 != 0) {
              iVar5 = strcmp(param_1,"GetAllExecutePic");
              if (iVar5 == 0) {
                local_70 = 0xf;
                local_78 = 0;
                local_88 = (CMyAlgorithmManager)0x0;
                FUN_180001aa0((ulonglong *)&local_88,&DAT_18002d7f2,0);
                iVar21 = (int)(*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880) >> 0x3f
                              );
                iVar5 = (int)((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880)) /
                             0x310) + iVar21;
                if (iVar5 != iVar21 && -1 < iVar5 - iVar21) {
                  do {
                    pcVar20 = (char *)FUN_18000b430((longlong)(this + 0x24870),(int)uVar19);
                    if (pcVar20 != (char *)0x0) {
                      uVar18 = uVar17;
                      if (*pcVar20 != '\0') {
                        uVar18 = 0xffffffffffffffff;
                        do {
                          uVar18 = uVar18 + 1;
                        } while (pcVar20[uVar18] != '\0');
                      }
                      FUN_180025030((ulonglong *)&local_88,pcVar20,uVar18);
                      FUN_180025030((ulonglong *)&local_88,&DAT_18002f7fc,1);
                    }
                    uVar16 = (int)uVar19 + 1;
                    uVar19 = (ulonglong)uVar16;
                    param_2 = local_230;
                  } while ((int)uVar16 <
                           (int)((*(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880)) /
                                0x310));
                }
                pCVar9 = &local_88;
                if (0xf < local_70) {
                  pCVar9 = (CMyAlgorithmManager *)CONCAT71(uStack_87,local_88);
                }
                do {
                  uVar23 = uVar23 + 1;
                } while (pCVar9[uVar23] != (CMyAlgorithmManager)0x0);
                *local_208 = (int)uVar23;
                local_258 = &local_88;
                if (0xf < local_70) {
                  local_258 = (CMyAlgorithmManager *)CONCAT71(uStack_87,local_88);
                }
                _snprintf_s(param_2,_SizeInBytes,(longlong)(param_3 + -1),"%s");
LAB_1800130b3:
                p_Var22 = local_228;
                if (0xf < local_70) {
                  operator_delete((void *)CONCAT71(uStack_87,local_88));
                  p_Var22 = local_228;
                }
                goto LAB_180012b9a;
              }
              iVar5 = strcmp(param_1,"ExecuteType");
              if (iVar5 == 0) {
                uVar17 = (ulonglong)*(uint *)(this + 0x25ad0);
              }
              else {
                iVar5 = strcmp("ImageNumber",param_1);
                if (iVar5 == 0) {
                  sprintf(param_2,"%d",
                          (*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) / 0x310);
                  cVar4 = HSlog_ShouldLog(4);
                  p_Var22 = local_228;
                  if (cVar4 != '\0') {
                    lVar14 = *(longlong *)(this + 0x248d8);
                    lVar1 = *(longlong *)(this + 0x248d0);
                    puVar10 = FUN_180001320();
                    if (0xf < (ulonglong)puVar10[3]) {
                      puVar10 = (undefined8 *)*puVar10;
                    }
                    local_250 = 0x6d5;
                    local_258 = (CMyAlgorithmManager *)0x18002f820;
                    local_248 = (eCHANNEL_TYPE)((lVar14 - lVar1) / 0x310);
                    HSlog_LogPrint(4,
                                   "[%s] [ModuId:%d] [%s@%d] m_ImitateCircleListTotal.GetSize() = %d"
                                   ,puVar10,*(undefined4 *)(this + 0x24938));
                    p_Var22 = local_228;
                  }
                  goto LAB_180012b9a;
                }
                iVar5 = strcmp("ImagePathList",param_1);
                if (iVar5 == 0) {
                  local_70 = 0xf;
                  local_78 = 0;
                  local_88 = (CMyAlgorithmManager)0x0;
                  FUN_180001aa0((ulonglong *)&local_88,&DAT_18002d7f2,0);
                  iVar21 = (int)(*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0) >>
                                0x3f);
                  iVar5 = (int)((*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) /
                               0x310) + iVar21;
                  uVar23 = uVar17;
                  if (iVar5 != iVar21 && -1 < iVar5 - iVar21) {
                    do {
                      pcVar20 = (char *)FUN_18000b430((longlong)(this + 0x248c0),(int)uVar23);
                      if (pcVar20 != (char *)0x0) {
                        uVar19 = uVar17;
                        if (*pcVar20 != '\0') {
                          uVar19 = 0xffffffffffffffff;
                          do {
                            uVar19 = uVar19 + 1;
                          } while (pcVar20[uVar19] != '\0');
                        }
                        FUN_180025030((ulonglong *)&local_88,pcVar20,uVar19);
                        FUN_180025030((ulonglong *)&local_88,&DAT_18002f7fc,1);
                      }
                      uVar16 = (int)uVar23 + 1;
                      uVar23 = (ulonglong)uVar16;
                      param_2 = local_230;
                    } while ((int)uVar16 <
                             (int)((*(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0)) /
                                  0x310));
                  }
                  iVar5 = (int)local_78 + 1;
                  *local_208 = iVar5;
                  if ((ulonglong)(longlong)iVar5 < local_78 + 1U) {
                    if (0xf < local_70) {
                      operator_delete((void *)CONCAT71(uStack_87,local_88));
                    }
                    local_70 = 0xf;
                    local_78 = 0;
                    local_88 = (CMyAlgorithmManager)0x0;
                    if (0xf < local_90) {
                      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                    }
                    local_90 = 0xf;
                    local_98 = 0;
                    local_a8 = 0;
                    if (local_220 != (LPCRITICAL_SECTION)0x0) {
                      LeaveCriticalSection(local_220);
                    }
                    if (local_228 != (LPCRITICAL_SECTION)0x0) {
                      LeaveCriticalSection(local_228);
                    }
                    return -0x1fffffee;
                  }
                  param_2[(longlong)iVar5 - 1] = '\0';
                  local_258 = &local_88;
                  if (0xf < local_70) {
                    local_258 = (CMyAlgorithmManager *)CONCAT71(uStack_87,local_88);
                  }
                  _snprintf_s(param_2,_SizeInBytes,(longlong)(param_3 + -1),"%s");
                  goto LAB_1800130b3;
                }
                iVar5 = strncmp("ImagePath",param_1,9);
                if (iVar5 == 0) {
                  uVar19 = 0xffffffffffffffff;
                  do {
                    uVar19 = uVar19 + 1;
                  } while (param_1[uVar19] != '\0');
                  if (9 < uVar19) {
                    pcVar20 = param_1 + 9;
                    local_70 = 0xf;
                    local_78 = 0;
                    local_88 = (CMyAlgorithmManager)0x0;
                    cVar4 = *pcVar20;
                    while (cVar4 != '\0') {
                      uVar23 = uVar23 + 1;
                      uVar17 = uVar23;
                      cVar4 = pcVar20[uVar23];
                    }
                    FUN_180001aa0((ulonglong *)&local_88,pcVar20,uVar17);
                    pCVar9 = &local_88;
                    if (0xf < local_70) {
                      pCVar9 = (CMyAlgorithmManager *)CONCAT71(uStack_87,local_88);
                    }
                    iVar5 = atoi((char *)pCVar9);
                    pCVar9 = (CMyAlgorithmManager *)FUN_18000b430((longlong)(this + 0x248c0),iVar5);
                    if (pCVar9 != (CMyAlgorithmManager *)0x0) {
                      local_258 = pCVar9;
                      _snprintf_s(param_2,_SizeInBytes,(longlong)(param_3 + -1),"%s");
                    }
                    if (0xf < local_70) {
                      operator_delete((void *)CONCAT71(uStack_87,local_88));
                    }
                    goto LAB_180012b9a;
                  }
LAB_180013404:
                  if (0xf < local_90) {
                    operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                  }
                  local_a8 = 0;
                  local_98 = 0;
                  local_90 = 0xf;
                  if (local_220 != (LPCRITICAL_SECTION)0x0) {
                    LeaveCriticalSection(local_220);
                  }
                  if (p_Var22 != (LPCRITICAL_SECTION)0x0) {
                    LeaveCriticalSection(p_Var22);
                  }
                  return -0x1fffffff;
                }
                uVar23 = FUN_180025730((undefined8 *)&local_a8,"GetThumbnail-",0,0xd);
                if (uVar23 != 0xffffffffffffffff) {
                  FUN_180002150((longlong *)&local_a8,0,0xd);
                  if (local_98 != 0) {
                    local_70 = 0xf;
                    local_78 = 0;
                    local_88 = (CMyAlgorithmManager)0x0;
                    FUN_180001ce0((longlong *)&local_88,(longlong *)&local_a8,0,0xffffffffffffffff);
                    pCVar9 = this + 0x25ac0;
                    if ((*(longlong *)pCVar9 == 0) &&
                       (iVar5 = CreateImageInstance(pCVar9), iVar5 != 0)) {
                      if (0xf < local_70) {
                        operator_delete((void *)CONCAT71(uStack_87,local_88));
                      }
                      local_70 = 0xf;
                      local_78 = 0;
                      local_88 = (CMyAlgorithmManager)0x0;
                      if (0xf < local_90) {
                        operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                      }
                      local_90 = 0xf;
                      local_98 = 0;
                      local_a8 = 0;
                      if (local_220 != (LPCRITICAL_SECTION)0x0) {
                        LeaveCriticalSection(local_220);
                      }
                      if (p_Var22 != (LPCRITICAL_SECTION)0x0) {
                        LeaveCriticalSection(p_Var22);
                        return iVar5;
                      }
                      return iVar5;
                    }
                    local_210 = 0;
                    pCVar15 = &local_88;
                    if (0xf < local_70) {
                      pCVar15 = (CMyAlgorithmManager *)CONCAT71(uStack_87,local_88);
                    }
                    (**(code **)(**(longlong **)pCVar9 + 0x38))(*(longlong **)pCVar9,pCVar15,0);
                    iVar5 = (**(code **)(**(longlong **)pCVar9 + 0x20))();
                    if ((iVar5 == 0xcb) ||
                       (iVar5 = (**(code **)(**(longlong **)pCVar9 + 0x20))(), iVar5 == 0xcd)) {
                      (**(code **)(**(longlong **)pCVar9 + 0x78))(*(longlong **)pCVar9,0xc9);
                    }
                    local_230 = (char *)((ulonglong)local_230 & 0xffffffff00000000);
                    _Var6 = (**(code **)(**(longlong **)pCVar9 + 0x20))();
                    eVar7 = ConvertPixelType(this,_Var6,(eSTEP_TYPE *)&local_230,local_238);
                    local_238[0] = eVar7;
                    if (eVar7 == 0) {
                      plVar12 = *(longlong **)pCVar9;
                      if ((int)local_230 == 1) {
                        (**(code **)(*plVar12 + 0x78))(plVar12,1);
                        if (*(void **)(this + 0x25ac8) != (void *)0x0) {
                          operator_delete__(*(void **)(this + 0x25ac8));
                          *(undefined8 *)(this + 0x25ac8) = 0;
                        }
                        local_1c0 = 0xea0;
                        pvVar11 = (void *)thunk_FUN_180029140(0xea0);
                        *(void **)(this + 0x25ac8) = pvVar11;
                        if (pvVar11 == (void *)0x0) {
                          if (0xf < local_70) {
                            operator_delete((void *)CONCAT71(uStack_87,local_88));
                          }
                          local_70 = 0xf;
                          local_78 = 0;
                          local_88 = (CMyAlgorithmManager)0x0;
                          if (0xf < local_90) {
                            operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                          }
                          local_90 = 0xf;
                          local_98 = 0;
                          local_a8 = 0;
                          if (local_220 != (LPCRITICAL_SECTION)0x0) {
                            LeaveCriticalSection(local_220);
                          }
                          local_1f8 = (LPCRITICAL_SECTION)0x0;
                          pvStack_1f0 = (HANDLE)0x0;
                          if (p_Var22 != (LPCRITICAL_SECTION)0x0) {
                            LeaveCriticalSection(p_Var22);
                          }
                          return -0x1ffffffe;
                        }
                        memset(pvVar11,0,0xea0);
                        local_210 = 0xea0;
                        uVar16 = (**(code **)(**(longlong **)pCVar9 + 0x10))();
                        uVar8 = (**(code **)(**(longlong **)pCVar9 + 0x18))();
                        if ((float)uVar16 / 72.0 <= (float)uVar8 / 52.0) {
                          local_230 = (char *)CONCAT44(local_230._4_4_,0x34);
                          uVar16 = (**(code **)(**(longlong **)pCVar9 + 0x10))();
                          iVar21 = (int)((float)uVar16 / ((float)uVar8 / 52.0));
                          iVar5 = 0x34;
                        }
                        else {
                          iVar21 = 0x48;
                          uVar8 = (**(code **)(**(longlong **)pCVar9 + 0x18))();
                          iVar5 = (int)((float)uVar8 / ((float)uVar16 / 72.0));
                          local_230 = (char *)CONCAT44(local_230._4_4_,iVar5);
                        }
                        (**(code **)(**(longlong **)pCVar9 + 0x70))
                                  (*(longlong **)pCVar9,iVar21,iVar5,1);
                        if ((int)local_230 < 0x34) {
                          iVar5 = 0x34 - (int)local_230;
                          lVar14 = (**(code **)(**(longlong **)pCVar9 + 0x28))();
                          puVar10 = (undefined8 *)(**(code **)(**(longlong **)pCVar9 + 0x28))();
                          memcpy((void *)((longlong)((iVar5 / 2) * iVar21) +
                                         *(longlong *)(this + 0x25ac8)),(void *)*puVar10,
                                 (ulonglong)*(uint *)(lVar14 + 0xc));
                        }
                        else {
                          while (iVar5 = (int)uVar17, iVar5 < 0x34) {
                            local_230 = (char *)CONCAT44(local_230._4_4_,(0x48 - iVar21) / 2);
                            plVar12 = (longlong *)(**(code **)(**(longlong **)pCVar9 + 0x28))();
                            memcpy((void *)((longlong)((int)local_230 + iVar5 * 0x48) +
                                           *(longlong *)(this + 0x25ac8)),
                                   (void *)((longlong)(iVar5 * iVar21) + *plVar12),(longlong)iVar21)
                            ;
                            uVar17 = (ulonglong)(iVar5 + 1);
                          }
                        }
                        (**(code **)(**(longlong **)pCVar9 + 0x20))();
                        *param_2 = '\0';
                      }
                      else {
                        (**(code **)(*plVar12 + 0x78))(plVar12,0xc9);
                        if (*(void **)(this + 0x25ac8) != (void *)0x0) {
                          operator_delete__(*(void **)(this + 0x25ac8));
                          *(undefined8 *)(this + 0x25ac8) = 0;
                        }
                        pvVar11 = (void *)thunk_FUN_180029140(0x2be0);
                        *(void **)(this + 0x25ac8) = pvVar11;
                        if (pvVar11 == (void *)0x0) {
                          local_1c8[0] = 0xe0000003;
                    /* WARNING: Subroutine does not return */
                          _CxxThrowException(local_1c8,(ThrowInfo *)&DAT_180038fb8);
                        }
                        memset(pvVar11,0,0x2be0);
                        local_1c0 = 0x2be0;
                        local_210 = 0x2be0;
                        uVar16 = (**(code **)(**(longlong **)pCVar9 + 0x10))();
                        uVar8 = (**(code **)(**(longlong **)pCVar9 + 0x18))();
                        if ((float)uVar16 / 72.0 <= (float)uVar8 / 52.0) {
                          local_230 = (char *)CONCAT44(local_230._4_4_,0x34);
                          uVar16 = (**(code **)(**(longlong **)pCVar9 + 0x10))();
                          iVar21 = (int)((float)uVar16 / ((float)uVar8 / 52.0));
                          iVar5 = 0x34;
                        }
                        else {
                          iVar21 = 0x48;
                          uVar8 = (**(code **)(**(longlong **)pCVar9 + 0x18))();
                          iVar5 = (int)((float)uVar8 / ((float)uVar16 / 72.0));
                          local_230 = (char *)CONCAT44(local_230._4_4_,iVar5);
                        }
                        (**(code **)(**(longlong **)pCVar9 + 0x70))
                                  (*(longlong **)pCVar9,iVar21,iVar5,1);
                        if ((int)local_230 < 0x34) {
                          iVar5 = 0x34 - (int)local_230;
                          lVar14 = (**(code **)(**(longlong **)pCVar9 + 0x28))();
                          puVar10 = (undefined8 *)(**(code **)(**(longlong **)pCVar9 + 0x28))();
                          memcpy((void *)((longlong)((iVar5 / 2) * iVar21 * 3) +
                                         *(longlong *)(this + 0x25ac8)),(void *)*puVar10,
                                 (ulonglong)*(uint *)(lVar14 + 0xc));
                        }
                        else {
                          while (iVar5 = (int)uVar17, iVar5 < 0x34) {
                            local_230 = (char *)CONCAT44(local_230._4_4_,(0x48 - iVar21) / 2);
                            plVar12 = (longlong *)(**(code **)(**(longlong **)pCVar9 + 0x28))();
                            memcpy((void *)((longlong)(((int)local_230 + iVar5 * 0x48) * 3) +
                                           *(longlong *)(this + 0x25ac8)),
                                   (void *)((longlong)(iVar5 * iVar21 * 3) + *plVar12),
                                   (longlong)(iVar21 * 3));
                            uVar17 = (ulonglong)(iVar5 + 1);
                          }
                        }
                        (**(code **)(**(longlong **)pCVar9 + 0x20))();
                        *param_2 = '\x01';
                      }
                      lpCriticalSection = local_220;
                      p_Var22 = local_228;
                      eVar7 = local_238[0];
                      if (local_238[0] == 0) {
                        iVar5 = (int)local_1c0;
                        if (iVar5 <= param_3) {
                          memcpy(param_2 + 1,*(void **)(this + 0x25ac8),(longlong)iVar5);
                          *local_208 = iVar5 + 1;
                          if (0xf < local_70) {
                            operator_delete((void *)CONCAT71(uStack_87,local_88));
                          }
                          local_70 = 0xf;
                          local_78 = 0;
                          local_88 = (CMyAlgorithmManager)0x0;
                          if (0xf < local_90) {
                            operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                          }
                          local_90 = 0xf;
                          local_98 = 0;
                          local_a8 = 0;
                          FUN_18000c790(&local_1f8);
                          FUN_18000c790(&local_1e8);
                          return 0;
                        }
                        cVar4 = HSlog_ShouldLog(4);
                        if (cVar4 != '\0') {
                          puVar10 = FUN_180001320();
                          if (0xf < (ulonglong)puVar10[3]) {
                            puVar10 = (undefined8 *)*puVar10;
                          }
                          local_250 = 0x7ba;
                          local_258 = (CMyAlgorithmManager *)0x18002f820;
                          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] nret = IMVS_EC_PARAM_BUF_LEN",
                                         puVar10,*(undefined4 *)(this + 0x24938));
                        }
                        if (0xf < local_70) {
                          operator_delete((void *)CONCAT71(uStack_87,local_88));
                        }
                        local_70 = 0xf;
                        local_78 = 0;
                        local_88 = (CMyAlgorithmManager)0x0;
                        if (0xf < local_90) {
                          operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                        }
                        local_90 = 0xf;
                        local_98 = 0;
                        local_a8 = 0;
                        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
                          LeaveCriticalSection(lpCriticalSection);
                        }
                        pvVar3 = pvStack_1f0;
                        if (pvStack_1f0 != (HANDLE)0x0) {
                          ReleaseMutex(pvStack_1f0);
                          CloseHandle(pvVar3);
                        }
                        if (p_Var22 != (LPCRITICAL_SECTION)0x0) {
                          LeaveCriticalSection(p_Var22);
                        }
                        pvVar3 = pvStack_1e0;
                        if (pvStack_1e0 == (HANDLE)0x0) {
                          return -0x1fffffee;
                        }
                        ReleaseMutex(pvStack_1e0);
                        CloseHandle(pvVar3);
                        return -0x1fffffee;
                      }
                      cVar4 = HSlog_ShouldLog(4);
                      if (cVar4 != '\0') {
                        puVar10 = FUN_180001320();
                        if (0xf < (ulonglong)puVar10[3]) {
                          puVar10 = (undefined8 *)*puVar10;
                        }
                        local_248 = eVar7;
                        local_250 = 0x7b5;
                        local_258 = (CMyAlgorithmManager *)0x18002f820;
                        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] nret = %x",puVar10,
                                       *(undefined4 *)(this + 0x24938));
                      }
                      if (0xf < local_70) {
                        operator_delete((void *)CONCAT71(uStack_87,local_88));
                      }
                      local_70 = 0xf;
                      local_78 = 0;
                      local_88 = (CMyAlgorithmManager)0x0;
                      if (0xf < local_90) {
                        operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                      }
                      local_90 = 0xf;
                      local_98 = 0;
                      local_a8 = 0;
                      if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
                        LeaveCriticalSection(lpCriticalSection);
                      }
                      pvVar3 = pvStack_1f0;
                      if (pvStack_1f0 != (HANDLE)0x0) {
                        ReleaseMutex(pvStack_1f0);
                        CloseHandle(pvVar3);
                      }
                      if (p_Var22 != (LPCRITICAL_SECTION)0x0) {
                        LeaveCriticalSection(p_Var22);
                      }
                      pvVar3 = pvStack_1e0;
                      if (pvStack_1e0 != (HANDLE)0x0) {
                        ReleaseMutex(pvStack_1e0);
                        CloseHandle(pvVar3);
                        return eVar7;
                      }
                      return eVar7;
                    }
                    cVar4 = HSlog_ShouldLog(4);
                    if (cVar4 != '\0') {
                      puVar10 = FUN_180001320();
                      if (0xf < (ulonglong)puVar10[3]) {
                        puVar10 = (undefined8 *)*puVar10;
                      }
                      local_250 = 0x725;
                      local_258 = (CMyAlgorithmManager *)0x18002f820;
                      local_248 = eVar7;
                      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] ConvertPixelType return [%x]",
                                     puVar10,*(undefined4 *)(this + 0x24938));
                    }
                    if (0xf < local_70) {
                      operator_delete((void *)CONCAT71(uStack_87,local_88));
                    }
                    local_70 = 0xf;
                    local_78 = 0;
                    local_88 = (CMyAlgorithmManager)0x0;
                    if (0xf < local_90) {
                      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                    }
                    local_90 = 0xf;
                    local_98 = 0;
                    local_a8 = 0;
                    if (local_220 != (LPCRITICAL_SECTION)0x0) {
                      LeaveCriticalSection(local_220);
                    }
                    local_1f8 = (LPCRITICAL_SECTION)0x0;
                    pvStack_1f0 = (HANDLE)0x0;
                    if (p_Var22 != (LPCRITICAL_SECTION)0x0) {
                      LeaveCriticalSection(p_Var22);
                      return eVar7;
                    }
                    return eVar7;
                  }
                  goto LAB_180013404;
                }
                iVar5 = strcmp("ImageWidth",param_1);
                if (iVar5 == 0) {
                  uVar17 = (ulonglong)*(uint *)(this + 0x3a4);
                }
                else {
                  iVar5 = strcmp("ImageHeight",param_1);
                  if (iVar5 != 0) {
                    iVar5 = strcmp("AlogrithmLibVer",param_1);
                    if (iVar5 != 0) {
                      iVar5 = strcmp("MvBaseArithVer",param_1);
                      uVar23 = uVar17;
                      if (iVar5 == 0) {
                        builtin_strncpy(param_2,"V1.0.0._Build20161128",0x16);
                        goto LAB_180012b9a;
                      }
                      do {
                        uVar19 = uVar23 + 1;
                        if ((&DAT_18002f9c0)[uVar23] != param_1[uVar23]) {
                          iVar5 = strcmp("ImageSourceType",param_1);
                          if (iVar5 == 0) {
                            uVar17 = (ulonglong)*(uint *)(this + 0x259a8);
                            goto LAB_18001405c;
                          }
                          iVar5 = strcmp("CameraID",param_1);
                          if (iVar5 == 0) {
                            uVar17 = (ulonglong)*(uint *)(this + 0x259ac);
                            goto LAB_18001405c;
                          }
                          iVar5 = strcmp("ExecuteOnce",param_1);
                          if ((((iVar5 == 0) || (iVar5 = strcmp("LastImage",param_1), iVar5 == 0))
                              || (iVar5 = strcmp("NextImage",param_1), iVar5 == 0)) ||
                             (iVar5 = strcmp("ClearImage",param_1), iVar5 == 0)) goto LAB_180012b97;
                          iVar5 = strcmp("AutoStop",param_1);
                          if (iVar5 == 0) {
                            if (this[0x25a64] == (CMyAlgorithmManager)0x0) goto LAB_180014131;
                            builtin_strncpy(param_2,"True",5);
                            goto LAB_180012b9a;
                          }
                          iVar5 = strcmp("OutMono8",param_1);
                          if (iVar5 == 0) {
                            if (this[0x25a65] == (CMyAlgorithmManager)0x0) goto LAB_180014131;
                            builtin_strncpy(param_2,"True",5);
                            goto LAB_180012b9a;
                          }
                          iVar5 = strcmp("GetModelData",param_1);
                          if (iVar5 == 0) {
                            iVar5 = (int)((*(longlong *)(this + 0x248d8) -
                                          *(longlong *)(this + 0x248d0)) / 0x310);
                            FUN_180024560(local_1a8);
                            if (0 < iVar5) {
                              do {
                                pcVar20 = (char *)FUN_18000b430((longlong)(this + 0x248c0),
                                                                (int)uVar17);
                                if (pcVar20 != (char *)0x0) {
                                  pbVar13 = FUN_180026a70(local_198,pcVar20);
                                  FUN_180026a70(pbVar13,"|");
                                }
                                uVar16 = (int)uVar17 + 1;
                                uVar17 = (ulonglong)uVar16;
                              } while ((int)uVar16 < iVar5);
                            }
                            puVar10 = FUN_1800246d0((longlong)local_1a8,(undefined8 *)&local_88);
                            iVar5 = (int)puVar10[2] + 1;
                            if (0xf < local_70) {
                              operator_delete((void *)CONCAT71(uStack_87,local_88));
                            }
                            *local_208 = iVar5;
                            if (iVar5 <= param_3) {
                              param_2[(longlong)iVar5 - 1] = '\0';
                              puVar10 = FUN_1800246d0((longlong)local_1a8,(undefined8 *)&local_88);
                              if (0xf < (ulonglong)puVar10[3]) {
                                puVar10 = (undefined8 *)*puVar10;
                              }
                              memcpy_s(param_2,_SizeInBytes,puVar10,(longlong)iVar5);
                              if (0xf < local_70) {
                                operator_delete((void *)CONCAT71(uStack_87,local_88));
                              }
                              FUN_180024620((longlong)local_110);
                              std::basic_ios<char,std::char_traits<char>_>::
                              ~basic_ios<char,std::char_traits<char>_>(local_110);
                              p_Var22 = local_228;
                              goto LAB_180012b9a;
                            }
                            FUN_180024620((longlong)local_110);
                            std::basic_ios<char,std::char_traits<char>_>::
                            ~basic_ios<char,std::char_traits<char>_>(local_110);
LAB_180014237:
                            if (0xf < local_90) {
                              operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                            }
                            local_90 = 0xf;
                            local_98 = 0;
                            local_a8 = 0;
                            FUN_18000c790(&local_1f8);
                            FUN_18000c790(&local_1e8);
                            return -0x1fffffee;
                          }
                          iVar5 = strcmp(param_1,"DynamicInData");
                          if (iVar5 == 0) {
                            if ((*(int *)(this + 0x25ae0) < 1) &&
                               (cVar4 = HSlog_ShouldLog(4), cVar4 != '\0')) {
                              puVar10 = FUN_180001320();
                              if (0xf < (ulonglong)puVar10[3]) {
                                puVar10 = (undefined8 *)*puVar10;
                              }
                              local_248 = *(eCHANNEL_TYPE *)(this + 0x25ae0);
                              local_250 = 0x81c;
                              local_258 = (CMyAlgorithmManager *)0x18002f820;
                              HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] m_pDynamicInDataLen = %d",
                                             puVar10,*(undefined4 *)(this + 0x24938));
                            }
                            iVar5 = *(int *)(this + 0x25ae0);
                            *local_208 = iVar5;
                            if (param_3 < iVar5) goto LAB_180014237;
                            memcpy(param_2,*(void **)(this + 0x25ad8),(longlong)iVar5);
                          }
                          else {
                            iVar5 = strcmp(param_1,"DynamicOutData");
                            if (iVar5 != 0) {
                              iVar5 = strcmp("SetCameraParamWaitTime",param_1);
                              if (iVar5 == 0) {
                                local_258 = (CMyAlgorithmManager *)
                                            CONCAT44(local_258._4_4_,*(undefined4 *)(this + 0x25d18)
                                                    );
                                _snprintf_s(param_2,_SizeInBytes,(longlong)(param_3 + -1),"%d");
                              }
                              else {
                                if ((*(int *)(this + 0x259a8) != 2) ||
                                   (*(int *)(this + 0x259ac) == -1)) {
                                  if (0xf < local_90) {
                                    operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                                  }
                                  local_90 = 0xf;
                                  local_98 = 0;
                                  local_a8 = 0;
                                  FUN_18000c790(&local_1f8);
                                  FUN_18000c790(&local_1e8);
                                  return -0x1fffffff;
                                }
                                local_218[0] = 0;
                                local_258 = (CMyAlgorithmManager *)local_218;
                                eVar7 = VM_M_GetBinayData(*(int *)(this + 0x259ac),param_1,param_2,
                                                          param_3);
                                if ((eVar7 != 0) && (cVar4 = HSlog_ShouldLog(4), cVar4 != '\0')) {
                                  puVar10 = FUN_180001320();
                                  if (0xf < (ulonglong)puVar10[3]) {
                                    puVar10 = (undefined8 *)*puVar10;
                                  }
                                  local_250 = 0x843;
                                  local_258 = (CMyAlgorithmManager *)0x18002f820;
                                  local_248 = eVar7;
                                  HSlog_LogPrint(4,
                                                 "[%s] [ModuId:%d] [%s@%d] VM_M_GetBinayData is error:[%x]"
                                                 ,puVar10,*(undefined4 *)(this + 0x24938));
                                }
                              }
                              goto LAB_180012b9a;
                            }
                            if ((*(int *)(this + 0x25af0) < 1) &&
                               (cVar4 = HSlog_ShouldLog(4), cVar4 != '\0')) {
                              puVar10 = FUN_180001320();
                              if (0xf < (ulonglong)puVar10[3]) {
                                puVar10 = (undefined8 *)*puVar10;
                              }
                              local_248 = *(eCHANNEL_TYPE *)(this + 0x25af0);
                              local_250 = 0x82a;
                              local_258 = (CMyAlgorithmManager *)0x18002f820;
                              HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] m_pDynamicOutDataLen = %d",
                                             puVar10,*(undefined4 *)(this + 0x24938));
                            }
                            iVar5 = *(int *)(this + 0x25af0);
                            *local_208 = iVar5;
                            if (param_3 < iVar5) goto LAB_180014237;
                            memcpy(param_2,*(void **)(this + 0x25ae8),(longlong)iVar5);
                          }
                          goto LAB_180012b9a;
                        }
                        uVar23 = uVar19;
                      } while (uVar19 != 7);
                    }
                    builtin_strncpy(param_2,"V1.0.0._Build20161130",0x16);
                    goto LAB_180012b9a;
                  }
                  uVar17 = (ulonglong)*(uint *)(this + 0x3a8);
                }
              }
              goto LAB_18001405c;
            }
            if (*(int *)(this + 0x25ad0) == 1) {
              if (*(longlong *)(this + 0x248d0) == *(longlong *)(this + 0x248d8)) {
LAB_180012b97:
                *param_2 = '\0';
                goto LAB_180012b9a;
              }
              pCVar9 = (CMyAlgorithmManager *)
                       FUN_18000b430((longlong)(this + 0x248c0),*(int *)(this + 0x248c8));
              if (pCVar9 == (CMyAlgorithmManager *)0x0) {
                if (*(longlong *)(this + 0x248d0) == *(longlong *)(this + 0x248d8)) {
LAB_180012e1f:
                  if (0xf < local_90) {
                    operator_delete((void *)CONCAT71(uStack_a7,local_a8));
                  }
                  local_a8 = 0;
                  local_98 = 0;
                  local_90 = 0xf;
                  if (local_220 != (LPCRITICAL_SECTION)0x0) {
                    LeaveCriticalSection(local_220);
                  }
                  if (p_Var22 != (LPCRITICAL_SECTION)0x0) {
                    LeaveCriticalSection(p_Var22);
                  }
                  return -0x1ffffdfd;
                }
                if ((*(longlong *)(this + 0x248d0) == *(longlong *)(this + 0x248d8)) ||
                   (lVar14 = *(longlong *)(this + 0x248d8) - *(longlong *)(this + 0x248d0),
                   iVar21 = (int)(lVar14 >> 0x3f), iVar5 = (int)(lVar14 / 0x310) + iVar21,
                   p_Var22 = local_228, iVar5 == iVar21 || iVar5 - iVar21 < 0)) goto LAB_180012b9a;
                pCVar9 = *(CMyAlgorithmManager **)(this + 0x248d0);
                lVar14 = *(longlong *)(this + 0x248d8) - (longlong)pCVar9 >> 0x3f;
                if ((*(longlong *)(this + 0x248d8) - (longlong)pCVar9) / 0x310 + lVar14 == lVar14) {
                  std::_Xout_of_range("invalid vector<T> subscript");
                  pcVar2 = (code *)swi(3);
                  iVar5 = (*pcVar2)();
                  return iVar5;
                }
LAB_180012df2:
                p_Var22 = local_228;
                if (pCVar9 != (CMyAlgorithmManager *)0x0) {
                  local_258 = pCVar9;
                  _snprintf_s(param_2,_SizeInBytes,(longlong)(param_3 + -1),"%s");
                  p_Var22 = local_228;
                }
                goto LAB_180012b9a;
              }
              _MaxCount = (size_t)(param_3 + -1);
              local_258 = pCVar9;
            }
            else {
              if (*(int *)(this + 0x25ad0) != 2) goto LAB_180012b9a;
              if (*(longlong *)(this + 0x24880) == *(longlong *)(this + 0x24888))
              goto LAB_180012b97;
              pCVar9 = (CMyAlgorithmManager *)
                       FUN_18000b430((longlong)(this + 0x24870),*(int *)(this + 0x24878));
              if (pCVar9 == (CMyAlgorithmManager *)0x0) {
                if (*(longlong *)(this + 0x24880) == *(longlong *)(this + 0x24888))
                goto LAB_180012e1f;
                if ((*(longlong *)(this + 0x24880) == *(longlong *)(this + 0x24888)) ||
                   (lVar14 = *(longlong *)(this + 0x24888) - *(longlong *)(this + 0x24880),
                   iVar21 = (int)(lVar14 >> 0x3f), iVar5 = (int)(lVar14 / 0x310) + iVar21,
                   p_Var22 = local_228, iVar5 == iVar21 || iVar5 - iVar21 < 0)) goto LAB_180012b9a;
                pCVar9 = *(CMyAlgorithmManager **)(this + 0x24880);
                lVar14 = *(longlong *)(this + 0x24888) - (longlong)pCVar9 >> 0x3f;
                if ((*(longlong *)(this + 0x24888) - (longlong)pCVar9) / 0x310 + lVar14 == lVar14) {
                  std::_Xout_of_range("invalid vector<T> subscript");
                  pcVar2 = (code *)swi(3);
                  iVar5 = (*pcVar2)();
                  return iVar5;
                }
                goto LAB_180012df2;
              }
              _MaxCount = (size_t)(param_3 + -1);
              local_258 = pCVar9;
            }
            goto LAB_180012ae7;
          }
          _MaxCount = (size_t)(param_3 + -1);
          local_258 = (CMyAlgorithmManager *)
                      CONCAT44(local_258._4_4_,*(undefined4 *)(this + 0x25c6c));
          pcVar20 = "%d";
        }
LAB_180012aee:
        _snprintf_s(param_2,_SizeInBytes,_MaxCount,pcVar20);
        goto LAB_180012b9a;
      }
      if (this[0x25c9b] != (CMyAlgorithmManager)0x0) {
        builtin_strncpy(param_2,"True",5);
        goto LAB_180012b9a;
      }
    }
  }
LAB_180014131:
  builtin_strncpy(param_2,"False",6);
LAB_180012b9a:
  if (0xf < local_90) {
    operator_delete((void *)CONCAT71(uStack_a7,local_a8));
  }
  local_a8 = 0;
  local_98 = 0;
  local_90 = 0xf;
  if (local_220 != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(local_220);
  }
  if (p_Var22 != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(p_Var22);
  }
  return 0;
  while (uVar17 = uVar23 + 1, uVar23 + 1 != 6) {
LAB_180012b50:
    uVar23 = uVar17;
    if (this[uVar23 + 0x2a4] != *(CMyAlgorithmManager *)(&DAT_18002f090 + uVar23))
    goto LAB_180012b9a;
  }
  uVar17 = (ulonglong)((int)uVar23 - 3);
  goto LAB_18001405c;
}

