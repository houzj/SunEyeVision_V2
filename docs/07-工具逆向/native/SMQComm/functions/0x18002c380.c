// rea decompile_all
// name: FUN_18002c380
// address: 0x18002c380
// body: available
// range: 0x18002c380-0x18002c49e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18002c380(SOCKET *param_1)

{
  SOCKET SVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 auStackY_88 [32];
  int local_58 [2];
  sockaddr local_50 [2];
  sockaddr local_30 [2];
  ulonglong local_10;
  
  local_10 = DAT_18005c000 ^ (ulonglong)auStackY_88;
  local_58[0] = 1;
  setsockopt(*param_1,0xffff,0x80,(char *)local_58,4);
  SVar1 = *param_1;
  if (SVar1 != 0xffffffffffffffff) {
    local_58[0] = 0x1c;
    iVar3 = getpeername(SVar1,local_50,local_58);
    if (iVar3 == 0) {
      getsockname(SVar1,local_30,local_58);
    }
    cVar2 = FUN_180002bf0(1);
    if (cVar2 != '\0') {
      uVar4 = FUN_180002910();
      FUN_180002af0(uVar4,1,"[%s@%d] Close Listen Port,Handle %p","CloseSocket");
    }
    shutdown(*param_1,2);
    SVar1 = *param_1;
    shutdown(SVar1,2);
    closesocket(SVar1);
    *param_1 = 0xffffffffffffffff;
  }
  return;
}

