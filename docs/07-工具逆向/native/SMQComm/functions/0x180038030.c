// rea decompile_all
// name: FUN_180038030
// address: 0x180038030
// body: available
// range: 0x180038030-0x18003817a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

SOCKET FUN_180038030(SOCKET param_1,sockaddr *param_2)

{
  undefined1 auVar1 [16];
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  SOCKET SVar5;
  int iVar6;
  int *addrlen;
  ulonglong uVar7;
  undefined1 auStackY_278 [32];
  timeval local_248;
  int local_240 [2];
  fd_set local_238;
  ulonglong local_28;
  
  local_28 = DAT_18005c000 ^ (ulonglong)auStackY_278;
  local_240[0] = 0x1c;
  local_248.tv_sec = 0;
  local_248.tv_usec = 10000;
  local_238.fd_count = 1;
  local_238.fd_array[0] = param_1;
  lVar3 = FUN_180039410();
  iVar2 = select((int)param_1 + 1,&local_238,(fd_set *)0x0,(fd_set *)0x0,&local_248);
  lVar4 = FUN_180039410();
  uVar7 = lVar4 - lVar3;
  if (uVar7 != 0) {
    auVar1._8_8_ = 0;
    auVar1._0_8_ = uVar7;
    lVar3 = SUB168(ZEXT816(0x624dd2f1a9fbe77) * auVar1,8);
    iVar6 = (int)((uVar7 - lVar3 >> 1) + lVar3 >> 9);
    if (iVar6 < local_248.tv_sec) {
      local_248.tv_sec = local_248.tv_sec - iVar6;
    }
    else {
      local_248.tv_sec = 0;
    }
    if (((int)uVar7 + iVar6 * -1000) * 1000 < local_248.tv_usec) {
      local_248.tv_usec = local_248.tv_usec + (iVar6 * 1000 - (int)uVar7) * 1000;
    }
    else {
      local_248.tv_usec = 0;
    }
  }
  if ((0 < iVar2) && (iVar2 = __WSAFDIsSet(param_1,&local_238), iVar2 != 0)) {
    if (param_2 == (sockaddr *)0x0) {
      addrlen = (int *)0x0;
      param_2 = (sockaddr *)0x0;
    }
    else {
      addrlen = local_240;
    }
    SVar5 = accept(param_1,param_2,addrlen);
    if (SVar5 != 0xffffffffffffffff) {
      return SVar5;
    }
  }
  return 0xffffffffffffffff;
}

