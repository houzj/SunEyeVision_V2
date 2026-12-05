// rea decompile_all
// name: FUN_180039c50
// address: 0x180039c50
// body: available
// range: 0x180039c50-0x180039ff9 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180039c50(undefined8 *param_1)

{
  int iVar1;
  HANDLE CompletionPort;
  LPOVERLAPPED p_Var2;
  BOOL BVar3;
  DWORD DVar4;
  _union_540 _Var5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined4 uVar8;
  undefined8 *puVar9;
  ULONG_PTR UVar10;
  undefined1 auStackY_288 [32];
  LPOVERLAPPED local_258;
  DWORD local_250 [2];
  ulonglong local_248;
  undefined4 local_240;
  undefined4 uStack_23c;
  undefined4 uStack_238;
  undefined4 uStack_234;
  undefined8 local_230;
  undefined8 uStack_228;
  char local_218 [256];
  char local_118 [256];
  ulonglong local_18;
  
  local_18 = DAT_18005c000 ^ (ulonglong)auStackY_288;
  local_240 = *(undefined4 *)param_1;
  uStack_23c = *(undefined4 *)((longlong)param_1 + 4);
  CompletionPort = (HANDLE)*param_1;
  uStack_238 = *(undefined4 *)(param_1 + 1);
  uStack_234 = *(undefined4 *)((longlong)param_1 + 0xc);
  local_230 = param_1[2];
  uStack_228 = param_1[3];
  local_248 = 0;
  local_250[0] = 0;
  do {
    local_258 = (LPOVERLAPPED)0x0;
LAB_180039cb0:
    do {
      EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
      puVar6 = (undefined8 *)DAT_18005f470[1];
      puVar9 = DAT_18005f470;
      if (*(char *)((longlong)DAT_18005f470[1] + 0x19) != '\0') {
LAB_180039f7e:
        memset(local_218,0,0x100);
        GetCurrentThreadId();
        _snprintf(local_218,0x100,"hIOCP{%p} destroyed! tid{%u}");
        OutputDebugStringA(local_218);
        LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
        return 0;
      }
      do {
        if ((HANDLE)puVar6[4] < CompletionPort) {
          puVar7 = (undefined8 *)puVar6[2];
        }
        else {
          puVar7 = (undefined8 *)*puVar6;
          puVar9 = puVar6;
        }
        puVar6 = puVar7;
      } while (*(char *)((longlong)puVar7 + 0x19) == '\0');
      if ((puVar9 == DAT_18005f470) || (CompletionPort < (HANDLE)puVar9[4])) goto LAB_180039f7e;
      LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
      BVar3 = GetQueuedCompletionStatus(CompletionPort,local_250,&local_248,&local_258,0xffffffff);
      if (BVar3 == 0) {
        if (local_258 == (LPOVERLAPPED)0x0) {
          memset(local_218,0,0x100);
          GetLastError();
          _snprintf(local_218,0x100,
                    "AysncIO_WorkRoutine_LocalGetQueuedCompletionStatus pIOData == NULL %d, errno = %d ,sockfd = %d\n"
                   );
          OutputDebugStringA(local_218);
        }
        else {
          if ((int)local_258[1].Internal == 5) {
            closesocket((SOCKET)local_258[1].u);
            local_258[1].u = (_union_540)0xffffffffffffffff;
          }
          p_Var2 = local_258;
          if (local_258[2].u.Pointer != (PVOID)0x0) {
            DVar4 = GetLastError();
            (*(code *)p_Var2[2].u)(DVar4,0,local_258[1].InternalHigh);
          }
          if ((int)local_258[1].Internal == 9) {
            EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f3e8);
            puVar6 = (undefined8 *)DAT_18005f410[1];
            puVar9 = DAT_18005f410;
            if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
              do {
                if ((LPOVERLAPPED)puVar6[4] < local_258) {
                  puVar7 = (undefined8 *)puVar6[2];
                }
                else {
                  puVar7 = (undefined8 *)*puVar6;
                  puVar9 = puVar6;
                }
                puVar6 = puVar7;
              } while (*(char *)((longlong)puVar7 + 0x19) == '\0');
              if (((puVar9 != DAT_18005f410) && ((LPOVERLAPPED)puVar9[4] <= local_258)) &&
                 (puVar6 = (undefined8 *)
                           (*(longlong *)(local_258[2].InternalHigh + 0x18) +
                           (longlong)*(int *)&local_258[2].hEvent * 8), puVar6 != (undefined8 *)0x0)
                 ) {
                ReleaseSemaphore((HANDLE)*puVar6,1,(LPLONG)0x0);
              }
            }
            operator_delete(local_258);
            local_258 = (LPOVERLAPPED)0x0;
            LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f3e8);
          }
          if (local_258 != (LPOVERLAPPED)0x0) {
            if (DAT_18005f32c == 0) {
              operator_delete(local_258);
            }
            else {
              FUN_180039ae0();
            }
          }
        }
        goto LAB_180039cb0;
      }
      if (local_258 == (LPOVERLAPPED)0x0) {
        memset(local_118,0,0x100);
        GetLastError();
        _snprintf(local_118,0x100,
                  "AysncIO_WorkRoutine_LocalGetQueuedCompletionStatus pIOData == NULL %d, errno = %d ,sockfd = %d\n"
                 );
        OutputDebugStringA(local_118);
        goto LAB_180039cb0;
      }
      iVar1 = (int)local_258[1].Internal;
      if (iVar1 == 9) {
        operator_delete(local_258);
        return 0;
      }
      DVar4 = local_250[0];
      if (iVar1 == 8) {
        _Var5 = local_258[2].u;
        if (_Var5.Pointer != (code *)0x0) {
          UVar10 = local_258[1].InternalHigh;
          uVar8 = *(undefined4 *)((longlong)&local_258[2].Internal + 4);
          goto LAB_180039de0;
        }
      }
      else if (iVar1 == 5) {
        _Var5 = local_258[2].u;
        if (_Var5.Pointer != (code *)0x0) {
          UVar10 = local_258[1].InternalHigh;
          uVar8 = 0;
          DVar4 = local_258[1].u.s.Offset;
LAB_180039de0:
          (*(code *)_Var5)(uVar8,DVar4,UVar10);
        }
      }
      else {
        _Var5 = local_258[2].u;
        if (_Var5.Pointer != (code *)0x0) {
          UVar10 = local_258[1].InternalHigh;
          uVar8 = 0;
          goto LAB_180039de0;
        }
      }
    } while (local_258 == (LPOVERLAPPED)0x0);
    if (DAT_18005f32c == 0) {
      operator_delete(local_258);
    }
    else {
      FUN_180039ae0();
    }
  } while( true );
}

