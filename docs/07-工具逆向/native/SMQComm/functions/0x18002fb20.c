// rea decompile_all
// name: FUN_18002fb20
// address: 0x18002fb20
// body: available
// range: 0x18002fb20-0x18003002e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_18002fb20(longlong param_1,undefined4 *param_2,DWORD param_3,_FILETIME param_4,
                       longlong *param_5)

{
  LPCRITICAL_SECTION lpCriticalSection;
  LPCRITICAL_SECTION lpCriticalSection_00;
  ushort uVar1;
  _FILETIME _Var2;
  ulonglong uVar3;
  longlong *plVar4;
  undefined4 *puVar5;
  char cVar6;
  DWORD DVar7;
  _FILETIME _Var8;
  undefined8 uVar9;
  _FILETIME _Var10;
  _FILETIME _Var11;
  longlong lVar12;
  longlong lVar13;
  longlong lVar14;
  longlong lVar15;
  longlong lVar16;
  undefined1 auStack_108 [32];
  longlong local_e8;
  ulonglong local_e0;
  DWORD local_d8;
  longlong local_d0;
  longlong local_c8;
  longlong local_c0;
  longlong local_b8;
  _FILETIME local_a8;
  _FILETIME local_a0;
  longlong *local_98;
  longlong local_90;
  undefined4 *local_88;
  longlong local_80;
  longlong lStack_78;
  undefined4 local_70;
  undefined4 uStack_6c;
  undefined4 uStack_68;
  undefined4 uStack_64;
  undefined8 local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_50 = DAT_18005c000 ^ (ulonglong)auStack_108;
  local_98 = param_5;
  local_a0 = param_4;
  local_88 = param_2;
  DVar7 = GetCurrentThreadId();
  lpCriticalSection_00 = (LPCRITICAL_SECTION)(param_1 + 0xa8);
  local_58 = (ulonglong)DVar7;
  if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection_00);
  }
  _Var2 = *(_FILETIME *)(param_1 + 0xd0);
  cVar6 = *(char *)((longlong)*(_FILETIME *)((longlong)_Var2 + 8) + 0x19);
  local_a8 = _Var2;
  _Var11 = *(_FILETIME *)((longlong)_Var2 + 8);
  while (cVar6 == '\0') {
    if (*(ulonglong *)((longlong)_Var11 + 0x20) < local_58) {
      _Var8 = *(_FILETIME *)((longlong)_Var11 + 0x10);
      _Var11 = local_a8;
    }
    else {
      _Var8 = *(_FILETIME *)_Var11;
    }
    local_a8 = _Var11;
    _Var11 = _Var8;
    cVar6 = *(char *)((longlong)_Var8 + 0x19);
  }
  if ((local_a8 == _Var2) || (local_58 < *(ulonglong *)((longlong)local_a8 + 0x20))) {
    local_a8 = _Var2;
  }
  _Var11 = local_a8;
  if (local_a8 != _Var2) {
    uVar3 = *(ulonglong *)((longlong)local_a8 + 0x28);
    if (uVar3 != 0) {
      uVar9 = FUN_180005ca0();
      FUN_18002d0b0(uVar9,uVar3,*(undefined4 *)((longlong)_Var11 + 0x30));
      cVar6 = FUN_180002bf0(1);
      if (cVar6 != '\0') {
        uVar9 = FUN_180002910();
        local_e0 = local_58;
        local_e8 = CONCAT44(local_e8._4_4_,0x2e9);
        FUN_180002af0(uVar9,1,"[%s@%d] Push Data to Pool,thread id[%p]",
                      "CMQCommBase::RecvDataNotInputBufMode");
      }
    }
    FUN_180029030(param_1 + 0xd0,&local_90,_Var11);
    param_4 = local_a0;
  }
  if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection_00);
  }
  *param_2 = 0;
  if (param_3 == 0) {
    param_3 = *(DWORD *)(param_1 + 0x68);
  }
  cVar6 = FUN_180002bf0(0);
  if (cVar6 != '\0') {
    uVar9 = FUN_180002910();
    local_d0 = *(undefined8 *)(param_1 + 0x28);
    local_e0 = *(ulonglong *)(param_1 + 0x10);
    local_e8 = CONCAT44(local_e8._4_4_,0x2f1);
    local_d8 = param_3;
    FUN_180002af0(uVar9,0,
                  "[%s@%d] Want Recv Data Ex,socketID[%d]----RecvDataNotInputBufMode,nRecvTimeOut[%d],m_semReadData[%d]"
                  ,"CMQCommBase::RecvDataNotInputBufMode");
  }
  GetSystemTimeAsFileTime(&local_a8);
  local_90 = (longlong)local_a8 / 10 + -0x295e9648864000;
  if (((undefined8 *)(param_1 + 0x28) == (undefined8 *)0x0) ||
     (DVar7 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x28),param_3), DVar7 != 0)) {
    *(undefined4 *)param_4 = 9;
    cVar6 = FUN_180002bf0(0);
    if (cVar6 != '\0') {
      uVar9 = FUN_180002910();
      local_e0 = *(undefined8 *)(param_1 + 0x10);
      local_e8 = CONCAT44(local_e8._4_4_,0x2f7);
      FUN_180002af0(uVar9,0,"[%s@%d] Want Recv Data Ex,socketID[%d]----Timeout",
                    "CMQCommBase::RecvDataNotInputBufMode");
    }
  }
  else {
    GetSystemTimeAsFileTime(&local_a8);
    lVar14 = (longlong)local_a8 / 10 + -0x295e9648864000;
    cVar6 = FUN_180002bf0(0);
    if (cVar6 != '\0') {
      uVar9 = FUN_180002910();
      local_e0 = *(ulonglong *)(param_1 + 0x10);
      local_e8 = CONCAT44(local_e8._4_4_,0x2fd);
      FUN_180002af0(uVar9,0,"[%s@%d] Want Recv Data Ex,socketID[%d]----succ",
                    "CMQCommBase::RecvDataNotInputBufMode");
    }
    lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x30);
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(lpCriticalSection);
    }
    if (*(longlong *)(param_1 + 0x60) != 0) {
      lVar16 = **(longlong **)(param_1 + 0x58);
      local_80 = *(longlong *)(lVar16 + 0x10);
      lStack_78 = *(longlong *)(lVar16 + 0x18);
      local_70 = *(undefined4 *)(lVar16 + 0x20);
      uStack_6c = *(undefined4 *)(lVar16 + 0x24);
      uStack_68 = *(undefined4 *)(lVar16 + 0x28);
      uStack_64 = *(undefined4 *)(lVar16 + 0x2c);
      local_60 = *(undefined8 *)(lVar16 + 0x30);
      plVar4 = (longlong *)**(undefined8 **)(param_1 + 0x58);
      *(longlong *)plVar4[1] = *plVar4;
      *(longlong *)(*plVar4 + 8) = plVar4[1];
      *(longlong *)(param_1 + 0x60) = *(longlong *)(param_1 + 0x60) + -1;
      operator_delete(plVar4);
      if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
        LeaveCriticalSection(lpCriticalSection);
      }
      plVar4 = local_98;
      *local_98 = local_80;
      *(undefined2 *)(local_98 + 1) = (undefined2)local_60;
      if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
        EnterCriticalSection(lpCriticalSection_00);
      }
      _Var2 = *(_FILETIME *)(param_1 + 0xd0);
      cVar6 = *(char *)((longlong)*(_FILETIME *)((longlong)_Var2 + 8) + 0x19);
      _Var11 = _Var2;
      _Var8 = *(_FILETIME *)((longlong)_Var2 + 8);
      while (cVar6 == '\0') {
        if (*(ulonglong *)((longlong)_Var8 + 0x20) < local_58) {
          _Var10 = *(_FILETIME *)((longlong)_Var8 + 0x10);
          _Var8 = _Var11;
        }
        else {
          _Var10 = *(_FILETIME *)_Var8;
        }
        _Var11 = _Var8;
        _Var8 = _Var10;
        cVar6 = *(char *)((longlong)_Var10 + 0x19);
      }
      if ((_Var11 == _Var2) || (local_58 < *(ulonglong *)((longlong)_Var11 + 0x20))) {
        local_a8 = (_FILETIME)&local_58;
        local_e8 = FUN_180030550(param_1 + 0xd0,_Var2,&local_a8);
        FUN_180030590(param_1 + 0xd0,&local_a8,_Var11,local_e8 + 0x20);
        _Var11 = local_a8;
      }
      uVar3 = CONCAT44(uStack_6c,local_70);
      *(ulonglong *)((longlong)_Var11 + 0x28) = uVar3;
      *(undefined4 *)((longlong)_Var11 + 0x30) = uStack_64;
      if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
        LeaveCriticalSection(lpCriticalSection_00);
      }
      puVar5 = local_88;
      *local_88 = uStack_68;
      *(undefined4 *)local_a0 = 0;
      GetSystemTimeAsFileTime(&local_a0);
      lVar16 = *plVar4;
      lVar12 = (longlong)local_a0 / 10 + -0x295e9648864000;
      if (lVar16 == -1) {
        lVar16 = *(longlong *)(param_1 + 0x18);
      }
      cVar6 = FUN_180002bf0(1);
      if (cVar6 == '\0') {
        return uVar3;
      }
      lVar13 = lVar12 - lStack_78;
      uVar1 = *(ushort *)(local_98 + 1);
      lVar15 = lVar14 - local_90;
      uVar9 = FUN_180002910();
      local_d8 = (DWORD)uVar1;
      local_e0 = CONCAT44(local_e0._4_4_,*puVar5);
      local_e8 = CONCAT44(local_e8._4_4_,0x319);
      local_d0 = lVar16;
      local_c8 = lVar13;
      local_c0 = lVar15;
      local_b8 = lVar12 - lVar14;
      FUN_180002af0(uVar9,1,
                    "[%s@%d] Recv data len[%d],ReqNo[%d] socket handle[%d],pop used time[ %ld ].us,sem wait[ %ld ].us,popdata[ %ld ].us"
                    ,"CMQCommBase::RecvDataNotInputBufMode");
      return uVar3;
    }
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection);
    }
    *(undefined4 *)param_4 = 9;
    cVar6 = FUN_180002bf0(1);
    if (cVar6 != '\0') {
      uVar9 = FUN_180002910();
      local_e0 = *(undefined8 *)(param_1 + 0x10);
      local_e8 = CONCAT44(local_e8._4_4_,0x306);
      FUN_180002af0(uVar9,1,"[%s@%d] Get Recv Data Ex Sem,but no data socketID[%d]",
                    "CMQCommBase::RecvDataNotInputBufMode");
    }
  }
  return 0;
}

