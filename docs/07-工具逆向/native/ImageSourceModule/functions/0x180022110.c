// rea decompile_all
// name: CMyAlgorithmManager::MonitoringSubFolderChanges
// address: 0x180022110
// body: available
// range: 0x180022110-0x180022749 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: int __cdecl CMyAlgorithmManager::MonitoringSubFolderChanges(void) __ptr64 */

int __thiscall CMyAlgorithmManager::MonitoringSubFolderChanges(CMyAlgorithmManager *this)

{
  int iVar1;
  uint uVar2;
  char cVar3;
  errno_t eVar4;
  BOOL BVar5;
  wchar_t *_Filename;
  undefined8 *puVar6;
  CMyAlgorithmManager *pCVar7;
  LPOVERLAPPED p_Var8;
  undefined1 auStackY_a8 [32];
  DWORD local_68 [2];
  LPOVERLAPPED local_60;
  undefined4 local_58 [2];
  undefined8 local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x22110  27  ?MonitoringSubFolderChanges@CMyAlgorithmManager@@QEAAHXZ */
  local_50 = 0xfffffffffffffffe;
  local_28 = DAT_18003c000 ^ (ulonglong)auStackY_a8;
  cVar3 = HSlog_ShouldLog(2);
  if (cVar3 != '\0') {
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    puVar6 = &DAT_18003cee0;
    if (0xf < DAT_18003cef8) {
      puVar6 = DAT_18003cee0;
    }
    HSlog_LogPrint(2,"[%s] [ModuId:%d] [%s@%d] MonitoringSubFolderChanges start imageDir:%s",puVar6,
                   *(undefined4 *)(this + 0x24938));
  }
  local_68[0] = 0;
  local_58[0] = 0;
  local_60 = (LPOVERLAPPED)0x0;
LAB_1800221f0:
  while( true ) {
    if ((this[0x25c98] == (CMyAlgorithmManager)0x0) || (*(int *)(this + 0x259a8) != 1))
    goto LAB_180022695;
    if (this[0x25cc4] != (CMyAlgorithmManager)0x0) break;
    pCVar7 = this + 0x25ca0;
    if (0xf < *(ulonglong *)(this + 0x25cb8)) {
      pCVar7 = *(CMyAlgorithmManager **)pCVar7;
    }
    _Filename = (wchar_t *)FUN_18000aca0(local_48,(LPCSTR)pCVar7);
    if (7 < *(ulonglong *)(_Filename + 0xc)) {
      _Filename = *(wchar_t **)_Filename;
    }
    eVar4 = _waccess_s(_Filename,0);
    if (7 < local_30) {
      operator_delete(local_48[0]);
    }
    if (eVar4 != 0) {
      cVar3 = HSlog_ShouldLog(4);
      if (cVar3 != '\0') {
        if ((DAT_18003cf00 & 1) == 0) {
          DAT_18003cf00 = DAT_18003cf00 | 1;
          FUN_180001360();
          atexit(FUN_18002cbc0);
        }
        puVar6 = &DAT_18003cee0;
        if (0xf < DAT_18003cef8) {
          puVar6 = DAT_18003cee0;
        }
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Image file not exist, path=%s",puVar6,
                       *(undefined4 *)(this + 0x24938));
      }
      Sleep(10);
      goto LAB_180022695;
    }
    BVar5 = GetQueuedCompletionStatus
                      (*(HANDLE *)(this + 0x25cf8),local_68,(PULONG_PTR)local_58,&local_60,
                       0xffffffff);
    cVar3 = HSlog_ShouldLog(4);
    if (cVar3 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar6 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar6 = DAT_18003cee0;
      }
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] receive io ret:%d, bytes:%d",puVar6,
                     *(undefined4 *)(this + 0x24938));
    }
    if (BVar5 != 0) {
      if (local_60 == (LPOVERLAPPED)0x0) break;
      if (*(char *)&local_60[0x811].hEvent == '\0') {
        p_Var8 = local_60 + 1;
        do {
          iVar1 = *(int *)((longlong)&p_Var8->Internal + 4);
          if (iVar1 == 1) {
            cVar3 = HSlog_ShouldLog(1);
            if (cVar3 != '\0') {
              puVar6 = FUN_180001320();
              if (0xf < (ulonglong)puVar6[3]) {
                puVar6 = (undefined8 *)*puVar6;
              }
              HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] MonitoringSubFolderChanges Create file",
                             puVar6,*(undefined4 *)(this + 0x24938));
            }
            *(undefined4 *)(this + 0x25cc0) = 1;
LAB_1800225c8:
            if (((this[0x25c98] != (CMyAlgorithmManager)0x0) && (*(int *)(this + 0x259a8) == 1)) &&
               (this[0x25c9b] != (CMyAlgorithmManager)0x0)) {
              VM_M_TryRunProcedureOnce(*(undefined8 *)(this + 8),0,0);
            }
          }
          else {
            if (iVar1 == 2) {
              cVar3 = HSlog_ShouldLog();
              if (cVar3 != '\0') {
                puVar6 = FUN_180001320();
                if (0xf < (ulonglong)puVar6[3]) {
                  puVar6 = (undefined8 *)*puVar6;
                }
                HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] MonitoringSubFolderChanges Remove file",
                               puVar6,*(undefined4 *)(this + 0x24938));
              }
              *(undefined4 *)(this + 0x25cc0) = 2;
              goto LAB_1800225c8;
            }
            if (iVar1 == 3) {
              cVar3 = HSlog_ShouldLog();
              if (cVar3 != '\0') {
                puVar6 = FUN_180001320();
                if (0xf < (ulonglong)puVar6[3]) {
                  puVar6 = (undefined8 *)*puVar6;
                }
                HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] MonitoringSubFolderChanges Modify file",
                               puVar6,*(undefined4 *)(this + 0x24938));
              }
              *(undefined4 *)(this + 0x25cc0) = 3;
            }
            else if (iVar1 == 4) {
              cVar3 = HSlog_ShouldLog();
              if (cVar3 != '\0') {
                puVar6 = FUN_180001320();
                if (0xf < (ulonglong)puVar6[3]) {
                  puVar6 = (undefined8 *)*puVar6;
                }
                HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] MonitoringSubFolderChanges name change",
                               puVar6,*(undefined4 *)(this + 0x24938));
              }
            }
            else if (iVar1 == 5) {
              cVar3 = HSlog_ShouldLog();
              if (cVar3 != '\0') {
                puVar6 = FUN_180001320();
                if (0xf < (ulonglong)puVar6[3]) {
                  puVar6 = (undefined8 *)*puVar6;
                }
                HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] MonitoringSubFolderChanges new name",
                               puVar6,*(undefined4 *)(this + 0x24938));
              }
            }
            else {
              cVar3 = HSlog_ShouldLog();
              if (cVar3 != '\0') {
                puVar6 = FUN_180001320();
                if (0xf < (ulonglong)puVar6[3]) {
                  puVar6 = (undefined8 *)*puVar6;
                }
                HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] MonitoringSubFolderChanges other Action",
                               puVar6,*(undefined4 *)(this + 0x24938));
              }
            }
          }
          uVar2 = (uint)p_Var8->Internal;
          if (uVar2 == 0) goto LAB_180022600;
          p_Var8 = (LPOVERLAPPED)((longlong)&p_Var8->Internal + (ulonglong)uVar2);
        } while( true );
      }
    }
  }
LAB_1800226ae:
  cVar3 = HSlog_ShouldLog(1);
  if (cVar3 != '\0') {
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    puVar6 = &DAT_18003cee0;
    if (0xf < DAT_18003cef8) {
      puVar6 = DAT_18003cee0;
    }
    HSlog_LogPrint(1,
                   "[%s] [ModuId:%d] [%s@%d] MonitoringSubFolderChanges file watcher work thread exit."
                   ,puVar6,*(undefined4 *)(this + 0x24938));
  }
  return 0;
LAB_180022600:
  memset(local_60 + 1,0,0x10000);
  ReadDirectoryChangesW
            (local_60[0x811].u.Pointer,local_60 + 1,0x10000,0,(DWORD)local_60[0x811].InternalHigh,
             (LPDWORD)0x0,local_60,(LPOVERLAPPED_COMPLETION_ROUTINE)0x0);
  cVar3 = HSlog_ShouldLog(1);
  if (cVar3 != '\0') {
    puVar6 = FUN_180001320();
    if (0xf < (ulonglong)puVar6[3]) {
      puVar6 = (undefined8 *)*puVar6;
    }
    HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] MonitoringSubFolderChanges refresh watch path",puVar6
                   ,*(undefined4 *)(this + 0x24938));
  }
LAB_180022695:
  if (this[0x25cc4] != (CMyAlgorithmManager)0x0) goto LAB_1800226ae;
  Sleep(10);
  goto LAB_1800221f0;
}

