// rea decompile_all
// name: CMyAlgorithmManager::Del_WatchSubFolder
// address: 0x180021d60
// body: available
// range: 0x180021d60-0x180021edc inclusive
// range: 0x180021ee0-0x180022106 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180021e09 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: void __cdecl CMyAlgorithmManager::Del_WatchSubFolder(wchar_t const * __ptr64) __ptr64 */

void __thiscall CMyAlgorithmManager::Del_WatchSubFolder(CMyAlgorithmManager *this,wchar_t *param_1)

{
  longlong *plVar1;
  code *pcVar2;
  char cVar3;
  int iVar4;
  ushort *puVar5;
  ushort *puVar6;
  ulonglong uVar7;
  longlong *plVar8;
  uint uVar9;
  ushort *puVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  longlong *plVar13;
  undefined1 auStack_a8 [32];
  char *local_88;
  undefined4 local_80;
  longlong *local_78;
  undefined8 local_70;
  CMyAlgorithmManager *local_68;
  ushort local_60;
  undefined6 uStack_5e;
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
                    /* 0x21d60  18  ?Del_WatchSubFolder@CMyAlgorithmManager@@QEAAXPEB_W@Z */
  local_70 = 0xfffffffffffffffe;
  local_40 = DAT_18003c000 ^ (ulonglong)auStack_a8;
  local_68 = this + 0x25d00;
  iVar4 = _Mtx_lock(local_68);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  local_48 = 7;
  uVar7 = 0;
  local_50 = 0;
  local_60 = 0;
  if (*param_1 != L'\0') {
    uVar7 = 0xffffffffffffffff;
    do {
      uVar7 = uVar7 + 1;
    } while (param_1[uVar7] != L'\0');
  }
  if (0x7ffffffffffffffe < uVar7) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  if (uVar7 < 8) {
    if (uVar7 == 0) {
      local_50 = 0;
      local_60 = 0;
      goto LAB_180021e39;
    }
LAB_180021e3e:
    puVar6 = (ushort *)CONCAT62(uStack_5e,local_60);
    puVar5 = &local_60;
    if (7 < local_48) {
      puVar5 = puVar6;
    }
    if (uVar7 != 0) {
      memcpy(puVar5,param_1,uVar7 * 2);
      puVar6 = (ushort *)CONCAT62(uStack_5e,local_60);
    }
    local_50 = uVar7;
    puVar5 = &local_60;
    if (7 < local_48) {
      puVar5 = puVar6;
    }
    puVar5[uVar7] = 0;
  }
  else {
    FUN_180002560((undefined8 *)&local_60,uVar7,0);
LAB_180021e39:
    if (uVar7 != 0) goto LAB_180021e3e;
  }
  plVar1 = *(longlong **)(this + 0x25d08);
  puVar6 = (ushort *)CONCAT62(uStack_5e,local_60);
  cVar3 = *(char *)(plVar1[1] + 0x19);
  local_78 = plVar1;
  plVar8 = (longlong *)plVar1[1];
  while (cVar3 == '\0') {
    puVar5 = (ushort *)(plVar8 + 4);
    puVar10 = &local_60;
    if (7 < local_48) {
      puVar10 = puVar6;
    }
    uVar7 = plVar8[6];
    if (7 < (ulonglong)plVar8[7]) {
      puVar5 = *(ushort **)puVar5;
    }
    uVar12 = local_50;
    if (uVar7 < local_50) {
      uVar12 = uVar7;
    }
    for (; uVar9 = 0, uVar12 != 0; uVar12 = uVar12 - 1) {
      if (*puVar5 != *puVar10) {
        uVar9 = 1;
        if (*puVar5 < *puVar10) {
          uVar9 = 0xffffffff;
        }
        break;
      }
      puVar5 = puVar5 + 1;
      puVar10 = puVar10 + 1;
    }
    if (uVar9 == 0) {
      if (uVar7 < local_50) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(uVar7 != local_50);
      }
    }
    if ((int)uVar9 < 0) {
      plVar13 = (longlong *)plVar8[2];
      plVar8 = local_78;
    }
    else {
      plVar13 = (longlong *)*plVar8;
    }
    local_78 = plVar8;
    plVar8 = plVar13;
    cVar3 = *(char *)((longlong)plVar13 + 0x19);
  }
  if (local_78 != plVar1) {
    puVar5 = (ushort *)(local_78 + 4);
    uVar7 = local_78[6];
    if (7 < (ulonglong)local_78[7]) {
      puVar5 = *(ushort **)puVar5;
    }
    puVar10 = &local_60;
    if (7 < local_48) {
      puVar10 = puVar6;
    }
    uVar12 = uVar7;
    if (local_50 < uVar7) {
      uVar12 = local_50;
    }
    for (; uVar9 = 0, uVar12 != 0; uVar12 = uVar12 - 1) {
      if (*puVar10 != *puVar5) {
        uVar9 = 1;
        if (*puVar10 < *puVar5) {
          uVar9 = 0xffffffff;
        }
        break;
      }
      puVar10 = puVar10 + 1;
      puVar5 = puVar5 + 1;
    }
    if (uVar9 == 0) {
      if (local_50 < uVar7) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)(local_50 != uVar7);
      }
    }
    if (-1 < (int)uVar9) goto LAB_180021fe1;
  }
  local_78 = plVar1;
LAB_180021fe1:
  plVar1 = local_78;
  if (7 < local_48) {
    operator_delete(puVar6);
  }
  local_48 = 7;
  local_50 = 0;
  local_60 = 0;
  if (plVar1 != *(longlong **)(this + 0x25d08)) {
    *(undefined1 *)(plVar1[8] + 0x10238) = 1;
    CancelIo(*(HANDLE *)(plVar1[8] + 0x10230));
    CloseHandle(*(HANDLE *)(plVar1[8] + 0x10230));
    operator_delete((void *)plVar1[8]);
    FUN_180023f40((longlong *)(this + 0x25d08),&local_78,plVar1);
  }
  cVar3 = HSlog_ShouldLog(1);
  if (cVar3 != '\0') {
    if ((DAT_18003cf00 & 1) == 0) {
      DAT_18003cf00 = DAT_18003cf00 | 1;
      FUN_180001360();
      atexit(FUN_18002cbc0);
    }
    puVar11 = &DAT_18003cee0;
    if (0xf < DAT_18003cef8) {
      puVar11 = DAT_18003cee0;
    }
    local_80 = 0x16ce;
    local_88 = "CMyAlgorithmManager::Del_WatchSubFolder";
    HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] delete watch",puVar11,*(undefined4 *)(this + 0x24938)
                  );
  }
  iVar4 = _Mtx_unlock(this + 0x25d00);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  return;
}

