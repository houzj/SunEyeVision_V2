// rea decompile_all
// name: FUN_180033910
// address: 0x180033910
// body: available
// range: 0x180033910-0x180033b48 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_180033910(longlong param_1,undefined8 param_2,int param_3,ulonglong param_4,
                 undefined4 param_5)

{
  _FILETIME _Var1;
  undefined8 uVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  DWORD DVar6;
  _FILETIME _Var7;
  longlong lVar8;
  undefined8 uVar9;
  _FILETIME _Var10;
  longlong lVar11;
  undefined4 uVar12;
  undefined8 in_stack_ffffffffffffffb0;
  undefined4 uVar13;
  _FILETIME local_48 [2];
  
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
  iVar5 = 0;
  FUN_1800281e0(param_1 + 0x140);
  _Var1 = *(_FILETIME *)(param_1 + 0x170);
  cVar4 = *(char *)((longlong)*(_FILETIME *)((longlong)_Var1 + 8) + 0x19);
  local_48[0] = _Var1;
  _Var10 = *(_FILETIME *)((longlong)_Var1 + 8);
  while (cVar4 == '\0') {
    if (*(ulonglong *)((longlong)_Var10 + 0x20) < param_4) {
      _Var7 = *(_FILETIME *)((longlong)_Var10 + 0x10);
      _Var10 = local_48[0];
    }
    else {
      _Var7 = *(_FILETIME *)_Var10;
    }
    local_48[0] = _Var10;
    _Var10 = _Var7;
    cVar4 = *(char *)((longlong)_Var7 + 0x19);
  }
  if ((local_48[0] == _Var1) || (param_4 < *(ulonglong *)((longlong)local_48[0] + 0x20))) {
    local_48[0] = _Var1;
  }
  if ((local_48[0] != _Var1) && (lVar8 = *(longlong *)((longlong)local_48[0] + 0x28), lVar8 != 0)) {
    GetSystemTimeAsFileTime(local_48);
    lVar3 = (longlong)local_48[0] / 10;
    lVar11 = param_1;
    iVar5 = FUN_18002bd90(lVar8,param_2,param_3,FUN_18002e4a0,param_1,param_5);
    uVar12 = (undefined4)((ulonglong)lVar11 >> 0x20);
    if (iVar5 == 0) {
      if (((undefined8 *)(param_1 + 0x180) == (undefined8 *)0x0) ||
         (DVar6 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x180),3000), DVar6 != 0)) {
        cVar4 = FUN_180002bf0(4);
        if (cVar4 != '\0') {
          uVar2 = *(undefined8 *)(lVar8 + 0x40);
          uVar9 = FUN_180002910();
          FUN_180002af0(uVar9,4,
                        "[%s@%d] ********************send callback signal recv timeout--Socket id[%d]"
                        ,"CMQCommBaseServer::DoSendData",CONCAT44(uVar12,0x2c2),uVar2);
        }
      }
      else if (*(int *)(param_1 + 0x188) == param_3) {
        cVar4 = FUN_180002bf0(2);
        if (cVar4 != '\0') {
          uVar2 = *(undefined8 *)(lVar8 + 0x40);
          lVar8 = FUN_1800393c0();
          uVar9 = FUN_180002910();
          FUN_180002af0(uVar9,2,"[%s@%d] socket id[%d] want send data len[%d] succ,used time[%lld]",
                        "CMQCommBaseServer::DoSendData",CONCAT44(uVar12,0x2b8),uVar2,param_3,
                        lVar8 - (lVar3 + -0x295e9648864000));
        }
      }
      else {
        cVar4 = FUN_180002bf0(4);
        if (cVar4 != '\0') {
          uVar2 = *(undefined8 *)(lVar8 + 0x40);
          uVar9 = FUN_180002910();
          FUN_180002af0(uVar9,4,
                        "[%s@%d] socket id[%d] want send data len[%d],actual send data len[%d]",
                        "CMQCommBaseServer::DoSendData",CONCAT44(uVar12,0x2bd),uVar2,param_3,
                        CONCAT44(uVar13,*(undefined4 *)(param_1 + 0x188)));
        }
      }
    }
  }
  FUN_180028350(param_1 + 0x140);
  return iVar5;
}

