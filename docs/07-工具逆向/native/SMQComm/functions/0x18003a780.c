// rea decompile_all
// name: FUN_18003a780
// address: 0x18003a780
// body: available
// range: 0x18003a780-0x18003aad7 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __chkstk replaced with injection: alloca_probe */
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

BOOL FUN_18003a780(void)

{
  BOOL BVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  ulonglong *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  uint uVar8;
  uint uVar9;
  ulonglong *puVar11;
  ulonglong uVar12;
  undefined8 **ppuVar13;
  undefined1 auStack_2068 [32];
  undefined8 *local_2048;
  HANDLE local_2040;
  undefined8 *local_2038;
  undefined1 local_2030 [8];
  undefined8 local_2028;
  ulonglong local_2018;
  undefined1 local_2010 [8184];
  ulonglong local_18;
  undefined8 local_10;
  ulonglong uVar10;
  
  local_10 = 0x18003a78c;
  local_2028 = 0xfffffffffffffffe;
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_2068;
  local_2040 = DAT_18005f2b0;
  if (DAT_18005f2b0 == (HANDLE)0x0) {
    return -1;
  }
  EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
  puVar3 = (undefined8 *)DAT_18005f470[1];
  local_2048 = DAT_18005f470;
  if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
    do {
      if ((HANDLE)puVar3[4] < local_2040) {
        puVar2 = (undefined8 *)puVar3[2];
      }
      else {
        puVar2 = (undefined8 *)*puVar3;
        local_2048 = puVar3;
      }
      puVar3 = puVar2;
    } while (*(char *)((longlong)puVar2 + 0x19) == '\0');
    if ((local_2048 != DAT_18005f470) && ((HANDLE)local_2048[4] <= local_2040)) goto LAB_18003a82e;
  }
  local_2048 = DAT_18005f470;
LAB_18003a82e:
  if (local_2048 == DAT_18005f470) {
    LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
    return -1;
  }
  puVar3 = (undefined8 *)FUN_18003ad80();
  puVar3 = (undefined8 *)*puVar3;
  if (puVar3 != (undefined8 *)0x0) {
    uVar12 = 0;
    uVar9 = 0;
    if (puVar3[2] != 0) {
      local_2018 = 0;
      memset(local_2010,0,0x1ff8);
      if (0 < *(int *)(puVar3 + 1)) {
        puVar11 = &local_2018;
        uVar10 = uVar12;
        do {
          uVar4 = FUN_18003ef84(0x60,&DAT_18005ec89);
          *puVar11 = uVar4;
          if (uVar4 == 0) {
            OutputDebugStringA("HPR_AsyncIO_DestroyQueueEx new IO_DATA_EX, EMERG!!!\n");
            return -1;
          }
          *(undefined4 *)(uVar4 + 0x20) = 9;
          *(undefined8 **)(*puVar11 + 0x48) = puVar3;
          *(int *)(*puVar11 + 0x58) = (int)uVar10;
          local_2038 = (undefined8 *)&DAT_18005f3e8;
          EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f3e8);
          puVar5 = (ulonglong *)FUN_18003afa0();
          *puVar5 = *puVar11;
          PostQueuedCompletionStatus((HANDLE)*puVar3,1,0,(LPOVERLAPPED)*puVar11);
          LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f3e8);
          uVar8 = (int)uVar10 + 1;
          uVar10 = (ulonglong)uVar8;
          puVar11 = puVar11 + 1;
        } while ((int)uVar8 < *(int *)(puVar3 + 1));
      }
      uVar10 = uVar12;
      uVar4 = uVar12;
      if (0 < *(int *)(puVar3 + 1)) {
        do {
          if (*(HANDLE *)(uVar4 + puVar3[2]) != (HANDLE)0x0) {
            CloseHandle(*(HANDLE *)(uVar4 + puVar3[2]));
            *(undefined8 *)(uVar4 + puVar3[2]) = 0;
          }
          uVar9 = (int)uVar10 + 1;
          uVar10 = (ulonglong)uVar9;
          uVar4 = uVar4 + 8;
        } while ((int)uVar9 < *(int *)(puVar3 + 1));
      }
      if (((int)uVar9 < *(int *)(puVar3 + 1)) &&
         (uVar10 = uVar12, uVar4 = uVar12, 0 < *(int *)(puVar3 + 1))) {
        do {
          if (*(HANDLE *)(uVar4 + puVar3[2]) != (HANDLE)0x0) {
            CloseHandle(*(HANDLE *)(uVar4 + puVar3[2]));
            *(undefined8 *)(uVar4 + puVar3[2]) = 0;
          }
          uVar9 = (int)uVar10 + 1;
          uVar10 = (ulonglong)uVar9;
          uVar4 = uVar4 + 8;
        } while ((int)uVar9 < *(int *)(puVar3 + 1));
      }
      operator_delete__((void *)puVar3[2]);
      puVar3[2] = 0;
      if (0 < *(int *)(puVar3 + 1)) {
        puVar11 = &local_2018;
        uVar10 = uVar12;
        do {
          EnterCriticalSection((LPCRITICAL_SECTION)&DAT_18005f3e8);
          puVar2 = DAT_18005f410;
          if (*(char *)((longlong)DAT_18005f410[1] + 0x19) == '\0') {
            puVar6 = (undefined8 *)DAT_18005f410[1];
            do {
              if ((ulonglong)puVar6[4] < *puVar11) {
                puVar7 = (undefined8 *)puVar6[2];
              }
              else {
                puVar7 = (undefined8 *)*puVar6;
                puVar2 = puVar6;
              }
              puVar6 = puVar7;
            } while (*(char *)((longlong)puVar7 + 0x19) == '\0');
            if ((puVar2 == DAT_18005f410) || (*puVar11 < (ulonglong)puVar2[4])) goto LAB_18003aa13;
            local_2048 = puVar2;
            ppuVar13 = &local_2048;
          }
          else {
LAB_18003aa13:
            local_2038 = DAT_18005f410;
            ppuVar13 = &local_2038;
          }
          if (*ppuVar13 != DAT_18005f410) {
            FUN_18003b030(puVar2,local_2030);
          }
          LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f3e8);
          uVar9 = (int)uVar10 + 1;
          uVar10 = (ulonglong)uVar9;
          puVar11 = puVar11 + 1;
        } while ((int)uVar9 < *(int *)(puVar3 + 1));
      }
    }
    if (puVar3[3] != 0) {
      uVar10 = uVar12;
      if (0 < *(int *)(puVar3 + 1)) {
        do {
          if ((undefined8 *)(puVar3[3] + uVar12) != (undefined8 *)0x0) {
            CloseHandle(*(HANDLE *)(puVar3[3] + uVar12));
          }
          uVar9 = (int)uVar10 + 1;
          uVar12 = uVar12 + 8;
          uVar10 = (ulonglong)uVar9;
        } while ((int)uVar9 < *(int *)(puVar3 + 1));
      }
      operator_delete__((void *)puVar3[3]);
      puVar3[3] = 0;
    }
    operator_delete(puVar3);
  }
  FUN_18003ae10();
  LeaveCriticalSection((LPCRITICAL_SECTION)&DAT_18005f4f8);
  BVar1 = CloseHandle(local_2040);
  return BVar1;
}

