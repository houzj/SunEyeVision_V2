// rea decompile_all
// name: FUN_180038180
// address: 0x180038180
// body: available
// range: 0x180038180-0x1800382e3 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180038180(SOCKET param_1,sockaddr *param_2)

{
  undefined2 uVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  u_long iError;
  undefined1 auStackY_288 [32];
  u_long local_258 [2];
  u_long local_250 [2];
  timeval local_248 [2];
  fd_set local_238;
  ulonglong local_28;
  
  local_28 = DAT_18005c000 ^ (ulonglong)auStackY_288;
  local_250[0] = 1;
  ioctlsocket(param_1,-0x7ffb9982,local_250);
  uVar1 = param_2->sa_family;
  iVar2 = 0x10;
  if (uVar1 != 2) {
    iVar2 = 0x1c;
  }
  iVar2 = connect(param_1,param_2,iVar2);
  if (iVar2 == 0) {
    return 0;
  }
  iVar3 = WSAGetLastError();
  if (iVar3 != 0x2733) {
    return iVar2;
  }
  local_248[0].tv_sec = 0;
  local_248[0].tv_usec = 5000;
  local_238.fd_count = 1;
  local_238.fd_array[0] = param_1;
  iVar3 = select((int)param_1 + 1,(fd_set *)0x0,&local_238,(fd_set *)0x0,local_248);
  if ((iVar3 < 1) || (iVar4 = __WSAFDIsSet(param_1,&local_238), iVar4 == 0)) {
    if (-1 < iVar3) {
      iError = 0x274c;
      goto LAB_180038298;
    }
  }
  else {
    local_250[0] = 4;
    iVar3 = getsockopt(param_1,0xffff,0x1007,(char *)local_258,(int *)local_250);
    if (iVar3 == 0) {
      iError = local_258[0];
      if (local_258[0] == 0) {
        iVar2 = 0;
        iError = 0;
      }
      goto LAB_180038298;
    }
  }
  iError = WSAGetLastError();
LAB_180038298:
  local_258[0] = 0;
  ioctlsocket(param_1,-0x7ffb9982,local_258);
  if (iVar2 != 0) {
    WSASetLastError(iError);
  }
  return iVar2;
}

