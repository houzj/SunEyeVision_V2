// rea decompile_all
// name: CMyAlgorithmManager::Add_WatchSubFolder
// address: 0x1800215f0
// body: available
// range: 0x1800215f0-0x180021bf9 inclusive
// range: 0x180021c00-0x180021d51 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180021b3a with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: void __cdecl CMyAlgorithmManager::Add_WatchSubFolder(wchar_t const * __ptr64) __ptr64 */

void __thiscall CMyAlgorithmManager::Add_WatchSubFolder(CMyAlgorithmManager *this,wchar_t *param_1)

{
  CMyAlgorithmManager *pCVar1;
  short sVar2;
  short sVar3;
  undefined8 *puVar4;
  code *pcVar5;
  undefined8 *puVar6;
  char cVar7;
  int iVar8;
  BOOL BVar9;
  LPOVERLAPPED lpOverlapped;
  HANDLE pvVar10;
  ushort *puVar11;
  CMyAlgorithmManager *pCVar12;
  longlong *plVar13;
  CMyAlgorithmManager *pCVar14;
  short *psVar15;
  char *pcVar16;
  ushort *puVar17;
  ulonglong uVar18;
  uint uVar19;
  ulonglong uVar20;
  undefined8 *puVar21;
  longlong lVar22;
  undefined1 auStackY_b8 [32];
  CMyAlgorithmManager *local_78;
  undefined8 local_70;
  CMyAlgorithmManager *local_68;
  ushort local_60;
  undefined6 uStack_5e;
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
                    /* 0x215f0  7  ?Add_WatchSubFolder@CMyAlgorithmManager@@QEAAXPEB_W@Z */
  local_70 = 0xfffffffffffffffe;
  local_40 = DAT_18003c000 ^ (ulonglong)auStackY_b8;
  if (*(longlong *)(this + 0x25cf8) == -1) {
    cVar7 = HSlog_ShouldLog(4);
    if (cVar7 == '\0') {
      return;
    }
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    puVar21 = &DAT_18003cee0;
    if (0xf < DAT_18003cef8) {
      puVar21 = DAT_18003cee0;
    }
    HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] iocp handle invalid",puVar21,
                   *(undefined4 *)(this + 0x24938));
    return;
  }
  pCVar1 = this + 0x25d00;
  local_78 = pCVar1;
  iVar8 = _Mtx_lock(pCVar1);
  if (iVar8 != 0) {
    std::_Throw_C_error(iVar8);
  }
  puVar21 = (undefined8 *)**(undefined8 **)(this + 0x25d08);
  while (puVar21 != *(undefined8 **)(this + 0x25d08)) {
    psVar15 = (short *)(puVar21 + 4);
    if (7 < (ulonglong)puVar21[7]) {
      psVar15 = *(short **)psVar15;
    }
    lVar22 = (longlong)param_1 - (longlong)psVar15;
    do {
      sVar2 = *psVar15;
      sVar3 = *(short *)((longlong)psVar15 + lVar22);
      if (sVar2 != sVar3) break;
      psVar15 = psVar15 + 1;
    } while (sVar3 != 0);
    if (sVar2 == sVar3) {
      cVar7 = HSlog_ShouldLog(4);
      if (cVar7 != '\0') {
        if ((DAT_18003cf00 & 1) == 0) {
          DAT_18003cf00 = DAT_18003cf00 | 1;
          FUN_180001360();
          atexit(FUN_18002cbc0);
        }
        puVar21 = &DAT_18003cee0;
        if (0xf < DAT_18003cef8) {
          puVar21 = DAT_18003cee0;
        }
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] path already exist",puVar21,
                       *(undefined4 *)(this + 0x24938));
      }
      goto LAB_180021d16;
    }
    if (*(char *)((longlong)puVar21 + 0x19) == '\0') {
      puVar4 = (undefined8 *)puVar21[2];
      if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
        cVar7 = *(char *)((longlong)*puVar4 + 0x19);
        puVar21 = puVar4;
        puVar4 = (undefined8 *)*puVar4;
        while (cVar7 == '\0') {
          cVar7 = *(char *)((longlong)*puVar4 + 0x19);
          puVar21 = puVar4;
          puVar4 = (undefined8 *)*puVar4;
        }
      }
      else {
        cVar7 = *(char *)((longlong)puVar21[1] + 0x19);
        puVar6 = (undefined8 *)puVar21[1];
        puVar4 = puVar21;
        while ((puVar21 = puVar6, cVar7 == '\0' && (puVar4 == (undefined8 *)puVar21[2]))) {
          cVar7 = *(char *)((longlong)puVar21[1] + 0x19);
          puVar6 = (undefined8 *)puVar21[1];
          puVar4 = puVar21;
        }
      }
    }
  }
  iVar8 = _Mtx_unlock(pCVar1);
  if (iVar8 != 0) {
    std::_Throw_C_error(iVar8);
  }
  lpOverlapped = (LPOVERLAPPED)FUN_180029140(0x10240);
  if (lpOverlapped == (LPOVERLAPPED)0x0) {
    cVar7 = HSlog_ShouldLog(4);
    if (cVar7 == '\0') {
      return;
    }
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    puVar21 = &DAT_18003cee0;
    if (0xf < DAT_18003cef8) {
      puVar21 = DAT_18003cee0;
    }
    HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] create path ov fail",puVar21,
                   *(undefined4 *)(this + 0x24938));
    return;
  }
  memset(lpOverlapped,0,0x10240);
  wcscpy_s((wchar_t *)(lpOverlapped + 0x801),0x104,param_1);
  uVar18 = 0;
  pvVar10 = CreateFileW((LPCWSTR)(lpOverlapped + 0x801),1,7,(LPSECURITY_ATTRIBUTES)0x0,3,0x42000000,
                        (HANDLE)0x0);
  lpOverlapped[0x811].u.Pointer = pvVar10;
  if (pvVar10 == (HANDLE)0xffffffffffffffff) {
    cVar7 = HSlog_ShouldLog(4);
    if (cVar7 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar21 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar21 = DAT_18003cee0;
      }
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] create file fail",puVar21,
                     *(undefined4 *)(this + 0x24938));
    }
    operator_delete(lpOverlapped);
    return;
  }
  pvVar10 = CreateIoCompletionPort(pvVar10,*(HANDLE *)(this + 0x25cf8),0,0);
  if (pvVar10 == (HANDLE)0x0) {
    cVar7 = HSlog_ShouldLog(4);
    if (cVar7 == '\0') goto LAB_180021a38;
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    pcVar16 = "[%s] [ModuId:%d] [%s@%d] create io completion port error";
  }
  else {
    *(undefined4 *)&lpOverlapped[0x811].InternalHigh = 0x5b;
    BVar9 = ReadDirectoryChangesW
                      (lpOverlapped[0x811].u.Pointer,lpOverlapped + 1,0x10000,0,0x5b,(LPDWORD)0x0,
                       lpOverlapped,(LPOVERLAPPED_COMPLETION_ROUTINE)0x0);
    if (BVar9 != 0) {
      local_68 = pCVar1;
      iVar8 = _Mtx_lock(pCVar1);
      if (iVar8 != 0) {
        std::_Throw_C_error(iVar8);
      }
      local_48 = 7;
      local_50 = 0;
      local_60 = 0;
      if (*param_1 != L'\0') {
        uVar18 = 0xffffffffffffffff;
        do {
          uVar18 = uVar18 + 1;
        } while (param_1[uVar18] != L'\0');
      }
      if (0x7ffffffffffffffe < uVar18) {
        std::_Xlength_error("string too long");
        pcVar5 = (code *)swi(3);
        (*pcVar5)();
        return;
      }
      if (uVar18 < 8) {
        if (uVar18 == 0) {
          local_50 = 0;
          local_60 = 0;
          goto LAB_180021b64;
        }
LAB_180021b69:
        puVar17 = (ushort *)CONCAT62(uStack_5e,local_60);
        puVar11 = &local_60;
        if (7 < local_48) {
          puVar11 = puVar17;
        }
        if (uVar18 != 0) {
          memcpy(puVar11,param_1,uVar18 * 2);
          puVar17 = (ushort *)CONCAT62(uStack_5e,local_60);
        }
        puVar11 = &local_60;
        if (7 < local_48) {
          puVar11 = puVar17;
        }
        local_50 = uVar18;
        puVar11[uVar18] = 0;
      }
      else {
        FUN_180002560((undefined8 *)&local_60,uVar18,0);
LAB_180021b64:
        if (uVar18 != 0) goto LAB_180021b69;
      }
      puVar17 = &local_60;
      pCVar12 = (CMyAlgorithmManager *)FUN_1800262c0((longlong *)(this + 0x25d08),puVar17);
      if (pCVar12 != *(CMyAlgorithmManager **)(this + 0x25d08)) {
        pCVar14 = pCVar12 + 0x20;
        uVar18 = *(ulonglong *)(pCVar12 + 0x30);
        if (7 < *(ulonglong *)(pCVar12 + 0x38)) {
          pCVar14 = *(CMyAlgorithmManager **)pCVar14;
        }
        puVar17 = &local_60;
        if (7 < local_48) {
          puVar17 = (ushort *)CONCAT62(uStack_5e,local_60);
        }
        uVar20 = uVar18;
        if (local_50 < uVar18) {
          uVar20 = local_50;
        }
        for (; uVar20 != 0; uVar20 = uVar20 - 1) {
          if (*puVar17 != *(ushort *)pCVar14) {
            uVar19 = 1;
            if (*puVar17 < *(ushort *)pCVar14) {
              uVar19 = 0xffffffff;
            }
            goto LAB_180021c34;
          }
          puVar17 = puVar17 + 1;
          pCVar14 = pCVar14 + 2;
        }
        uVar19 = 0;
LAB_180021c34:
        if (uVar19 == 0) {
          if (local_50 < uVar18) {
            uVar19 = 0xffffffff;
          }
          else {
            uVar19 = (uint)(local_50 != uVar18);
          }
        }
        if (-1 < (int)uVar19) goto LAB_180021c88;
      }
      local_78 = (CMyAlgorithmManager *)&local_60;
      plVar13 = FUN_180027410((undefined8 *)(this + 0x25d08),puVar17,&local_78);
      FUN_180027460((longlong *)(this + 0x25d08),&local_78,(longlong *)pCVar12,
                    (ushort *)(plVar13 + 4),plVar13);
      pCVar12 = local_78;
LAB_180021c88:
      *(LPOVERLAPPED *)(pCVar12 + 0x40) = lpOverlapped;
      if (7 < local_48) {
        operator_delete((void *)CONCAT62(uStack_5e,local_60));
      }
      cVar7 = HSlog_ShouldLog(1);
      if (cVar7 != '\0') {
        if ((DAT_18003cf00 & 1) == 0) {
          DAT_18003cf00 = DAT_18003cf00 | 1;
          FUN_180001360();
          atexit(FUN_18002cbc0);
        }
        puVar21 = &DAT_18003cee0;
        if (0xf < DAT_18003cef8) {
          puVar21 = DAT_18003cee0;
        }
        HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] add watch",puVar21,
                       *(undefined4 *)(this + 0x24938));
      }
LAB_180021d16:
      iVar8 = _Mtx_unlock(pCVar1);
      if (iVar8 == 0) {
        return;
      }
      std::_Throw_C_error(iVar8);
      return;
    }
    cVar7 = HSlog_ShouldLog(4);
    if (cVar7 == '\0') goto LAB_180021a38;
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    pcVar16 = "[%s] [ModuId:%d] [%s@%d] ReadDirectoryChangesW fail";
  }
  puVar21 = &DAT_18003cee0;
  if (0xf < DAT_18003cef8) {
    puVar21 = DAT_18003cee0;
  }
  HSlog_LogPrint(4,pcVar16,puVar21,*(undefined4 *)(this + 0x24938));
LAB_180021a38:
  CloseHandle(lpOverlapped[0x811].u.Pointer);
  operator_delete(lpOverlapped);
  return;
}

