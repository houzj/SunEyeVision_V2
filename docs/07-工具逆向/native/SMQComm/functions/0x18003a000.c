// rea decompile_all
// name: FUN_18003a000
// address: 0x18003a000
// body: available
// range: 0x18003a000-0x18003a5ff inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

HANDLE FUN_18003a000(DWORD param_1)

{
  undefined8 *puVar1;
  char cVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  int iVar5;
  DWORD DVar6;
  undefined8 *puVar7;
  undefined8 uVar8;
  longlong lVar9;
  HANDLE pvVar10;
  HANDLE *ppvVar11;
  void *_Dst;
  uintptr_t uVar12;
  LPOVERLAPPED lpOverlapped;
  uint uVar13;
  HANDLE *ppvVar14;
  HANDLE *ppvVar15;
  void *_ArgList;
  void *pvVar17;
  uint uVar18;
  void *pvVar19;
  undefined1 auStackY_478 [32];
  HANDLE local_448;
  HANDLE *local_440;
  char local_438 [1024];
  ulonglong local_38;
  void *pvVar16;
  
  local_38 = DAT_18005c000 ^ (ulonglong)auStackY_478;
  EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f448);
  if (DAT_18005f328 == 0) {
    FUN_1800383d0(&DAT_18005f4f8);
    FUN_1800383d0(&DAT_18005f2f8);
    DAT_18005f328 = 1;
  }
  LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f448);
  pvVar17 = (void *)0x0;
  if ((int)param_1 < 0) {
    param_1 = 0;
  }
  local_448 = CreateIoCompletionPort((HANDLE)0xffffffffffffffff,(HANDLE)0x0,0,param_1);
  if (local_448 == (HANDLE)0x0) {
    memset(local_438,0,0x400);
    GetLastError();
    _snprintf(local_438,0x400,
              "[debug] HPR_AsyncIO_CreateQueueEx_New CreateIoCompletionPort error %d\n");
    OutputDebugStringA(local_438);
  }
  else {
    puVar7 = (undefined8 *)FUN_18003ef84(0x20);
    if (puVar7 == (undefined8 *)0x0) {
      memset(local_438,0,0x400);
      GetLastError();
      _snprintf(local_438,0x400,
                "[debug] HPR_AsyncIO_CreateQueueEx_New new (::std::nothrow) SHPR_IOCPINFO error %d\n"
               );
      OutputDebugStringA(local_438);
    }
    else {
      *puVar7 = 0;
      puVar7[1] = 0;
      puVar7[2] = 0;
      puVar7[3] = 0;
      *(DWORD *)(puVar7 + 1) = param_1;
      *puVar7 = local_448;
      auVar3._8_8_ = 0;
      auVar3._0_8_ = (longlong)(int)param_1;
      uVar8 = SUB168(ZEXT816(8) * auVar3,0);
      if (SUB168(ZEXT816(8) * auVar3,8) != 0) {
        uVar8 = 0xffffffffffffffff;
      }
      lVar9 = thunk_FUN_18003ef84(uVar8);
      puVar7[3] = lVar9;
      if (lVar9 == 0) {
        memset(local_438,0,0x400);
        GetLastError();
        _snprintf(local_438,0x400,
                  "[debug] HPR_AsyncIO_CreateQueueEx_New new (::std::nothrow) HPR_SEM_T error %d\n")
        ;
        OutputDebugStringA(local_438);
      }
      else {
        pvVar16 = pvVar17;
        pvVar19 = pvVar17;
        if (0 < *(int *)(puVar7 + 1)) {
          do {
            lVar9 = puVar7[3];
            pvVar10 = CreateSemaphoreA((LPSECURITY_ATTRIBUTES)0x0,1,0xffff,(LPCSTR)0x0);
            if (pvVar10 != (HANDLE)0x0) {
              *(HANDLE *)(lVar9 + (longlong)pvVar19) = pvVar10;
            }
            uVar18 = (int)pvVar16 + 1;
            pvVar16 = (void *)(ulonglong)uVar18;
            pvVar19 = (void *)((longlong)pvVar19 + 8);
          } while ((int)uVar18 < *(int *)(puVar7 + 1));
        }
        auVar4._8_8_ = 0;
        auVar4._0_8_ = (longlong)*(int *)(puVar7 + 1);
        uVar8 = SUB168(ZEXT816(8) * auVar4,0);
        if (SUB168(ZEXT816(8) * auVar4,8) != 0) {
          uVar8 = 0xffffffffffffffff;
        }
        lVar9 = thunk_FUN_18003ef84(uVar8);
        puVar7[2] = lVar9;
        if (lVar9 == 0) {
          memset(local_438,0,0x400);
          GetLastError();
          _snprintf(local_438,0x400,
                    "[debug] HPR_AsyncIO_CreateQueueEx_New new (::std::nothrow) HPR_HANDLE error %d\n"
                   );
          OutputDebugStringA(local_438);
        }
        else {
          EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
          cVar2 = *(char *)((longlong)DAT_18005f470[1] + 0x19);
          ppvVar11 = DAT_18005f470[1];
          ppvVar15 = DAT_18005f470;
          while (ppvVar14 = ppvVar11, cVar2 == '\0') {
            if (ppvVar14[4] < local_448) {
              ppvVar11 = ppvVar14[2];
              ppvVar14 = ppvVar15;
            }
            else {
              ppvVar11 = *ppvVar14;
            }
            cVar2 = *(char *)((longlong)ppvVar11 + 0x19);
            ppvVar15 = ppvVar14;
          }
          if ((ppvVar15 == DAT_18005f470) || (local_448 < ppvVar15[4])) {
            local_440 = &local_448;
            FUN_18003bec0(local_448,DAT_18005f470,&local_440);
            FUN_18003bf00();
            ppvVar15 = local_440;
          }
          ppvVar15[5] = puVar7;
          LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
          memset((void *)puVar7[2],0,(longlong)*(int *)(puVar7 + 1) << 3);
          pvVar16 = pvVar17;
          pvVar19 = pvVar17;
          if (*(int *)(puVar7 + 1) < 1) {
            return local_448;
          }
          while( true ) {
            if ((undefined8 *)(puVar7[3] + (longlong)pvVar16) != (undefined8 *)0x0) {
              WaitForSingleObject(*(HANDLE *)(puVar7[3] + (longlong)pvVar16),0xffffffff);
            }
            _Dst = operator_new(0xe0);
            _ArgList = pvVar17;
            if (_Dst != (void *)0x0) {
              memset(_Dst,0,0xe0);
              _ArgList = _Dst;
            }
            *(code **)((longlong)_ArgList + 200) = FUN_180039c50;
            *(undefined8 **)((longlong)_ArgList + 0xd0) = puVar7;
            *(undefined1 *)((longlong)_ArgList + 0xd8) = 0;
            if ((DAT_18005f490 != 0) && (iVar5 = FUN_18003dfb0(), iVar5 == 0)) {
              *(undefined1 *)((longlong)_ArgList + 0xd8) = 1;
            }
            uVar12 = _beginthreadex((void *)0x0,0,FUN_180039170,_ArgList,0,(uint *)0x0);
            *(uintptr_t *)((longlong)pvVar16 + puVar7[2]) = uVar12;
            if (*(longlong *)((longlong)pvVar16 + puVar7[2]) == 0) break;
            uVar18 = (int)pvVar19 + 1;
            pvVar16 = (void *)((longlong)pvVar16 + 8);
            pvVar19 = (void *)(ulonglong)uVar18;
            if (*(int *)(puVar7 + 1) <= (int)uVar18) {
              return local_448;
            }
          }
          memset(local_438,0,0x400);
          GetLastError();
          _snprintf(local_438,0x400,
                    "[debug] HPR_AsyncIO_CreateQueueEx_New HPR_Thread_Create error %d\n");
          OutputDebugStringA(local_438);
          puVar1 = (undefined8 *)(puVar7[3] + (longlong)(int)pvVar19 * 8);
          if (puVar1 != (undefined8 *)0x0) {
            ReleaseSemaphore((HANDLE)*puVar1,1,(LPLONG)0x0);
          }
          EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
          FUN_18003ae10();
          LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
        }
      }
      uVar18 = 0;
      if (puVar7[2] != 0) {
        pvVar16 = pvVar17;
        if (0 < *(int *)(puVar7 + 1)) {
          do {
            if (DAT_18005f32c == 0) {
              lpOverlapped = (LPOVERLAPPED)FUN_18003ef84(0x60,&DAT_18005ec89);
            }
            else {
              lpOverlapped = (LPOVERLAPPED)FUN_1800399b0();
            }
            if (lpOverlapped != (LPOVERLAPPED)0x0) {
              *(undefined4 *)&lpOverlapped[1].Internal = 9;
              lpOverlapped[2].InternalHigh = (ULONG_PTR)puVar7;
              *(int *)&lpOverlapped[2].hEvent = (int)pvVar16;
              PostQueuedCompletionStatus((HANDLE)*puVar7,1,0,lpOverlapped);
            }
            uVar13 = (int)pvVar16 + 1;
            pvVar16 = (void *)(ulonglong)uVar13;
          } while ((int)uVar13 < *(int *)(puVar7 + 1));
        }
        pvVar16 = pvVar17;
        pvVar19 = pvVar17;
        if (0 < *(int *)(puVar7 + 1)) {
          do {
            uVar18 = (uint)pvVar19;
            if (*(longlong *)((longlong)pvVar16 + puVar7[2]) != 0) {
              if (((undefined8 *)(puVar7[3] + (longlong)pvVar16) == (undefined8 *)0x0) ||
                 (DVar6 = WaitForSingleObject(*(HANDLE *)(puVar7[3] + (longlong)pvVar16),3000),
                 DVar6 != 0)) break;
              CloseHandle(*(HANDLE *)((longlong)pvVar16 + puVar7[2]));
              *(undefined8 *)((longlong)pvVar16 + puVar7[2]) = 0;
            }
            uVar18 = uVar18 + 1;
            pvVar16 = (void *)((longlong)pvVar16 + 8);
            pvVar19 = (void *)(ulonglong)uVar18;
          } while ((int)uVar18 < *(int *)(puVar7 + 1));
        }
        if (((int)uVar18 < *(int *)(puVar7 + 1)) &&
           (pvVar16 = pvVar17, pvVar19 = pvVar17, 0 < *(int *)(puVar7 + 1))) {
          do {
            if (*(HANDLE *)((longlong)pvVar16 + puVar7[2]) != (HANDLE)0x0) {
              CloseHandle(*(HANDLE *)((longlong)pvVar16 + puVar7[2]));
              *(undefined8 *)((longlong)pvVar16 + puVar7[2]) = 0;
            }
            uVar18 = (int)pvVar19 + 1;
            pvVar16 = (void *)((longlong)pvVar16 + 8);
            pvVar19 = (void *)(ulonglong)uVar18;
          } while ((int)uVar18 < *(int *)(puVar7 + 1));
        }
        operator_delete__((void *)puVar7[2]);
        puVar7[2] = 0;
      }
      if (puVar7[3] != 0) {
        pvVar16 = pvVar17;
        if (0 < *(int *)(puVar7 + 1)) {
          do {
            if ((undefined8 *)(puVar7[3] + (longlong)pvVar16) != (undefined8 *)0x0) {
              CloseHandle(*(HANDLE *)(puVar7[3] + (longlong)pvVar16));
            }
            uVar18 = (int)pvVar17 + 1;
            pvVar17 = (void *)(ulonglong)uVar18;
            pvVar16 = (void *)((longlong)pvVar16 + 8);
          } while ((int)uVar18 < *(int *)(puVar7 + 1));
        }
        operator_delete__((void *)puVar7[3]);
        puVar7[3] = 0;
      }
      operator_delete(puVar7);
    }
  }
  if (local_448 != (HANDLE)0x0) {
    CloseHandle(local_448);
  }
  return (HANDLE)0x0;
}

