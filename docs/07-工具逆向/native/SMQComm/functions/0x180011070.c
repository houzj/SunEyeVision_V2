// rea decompile_all
// name: FUN_180011070
// address: 0x180011070
// body: available
// range: 0x180011070-0x180011158 inclusive
// range: 0x18001115a-0x180011191 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180011154 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180011070(longlong param_1)

{
  DWORD DVar1;
  char *pcVar2;
  int *piVar3;
  undefined1 auStack_248 [32];
  char local_228;
  undefined7 uStack_227;
  undefined8 local_218;
  ulonglong local_210;
  undefined8 local_208;
  undefined1 local_200 [56];
  _TIME_DYNAMIC_ZONE_INFORMATION local_1c8;
  ulonglong local_18;
  
  local_208 = 0xfffffffffffffffe;
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_248;
  DVar1 = GetDynamicTimeZoneInformation(&local_1c8);
  if (DVar1 != 0xffffffff) {
    if (*(int *)(param_1 + 0x20) != 0) {
      local_1c8.StandardBias = local_1c8.DaylightBias;
    }
    return -local_1c8.StandardBias - local_1c8.Bias;
  }
  local_210 = 0xf;
  local_218 = 0;
  local_228 = '\0';
  FUN_1800066a0(&local_228,0x1e);
  pcVar2 = &local_228;
  if (0xf < local_210) {
    pcVar2 = (char *)CONCAT71(uStack_227,local_228);
  }
  builtin_strncpy(pcVar2,"Failed getting timezone info. ",0x1e);
  local_218 = 0x1e;
  pcVar2 = &local_228;
  if (0xf < local_210) {
    pcVar2 = (char *)CONCAT71(uStack_227,local_228);
  }
  pcVar2[0x1e] = '\0';
  piVar3 = _errno();
  FUN_180010cd0(local_200,&local_228,*piVar3);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_200,(ThrowInfo *)&DAT_18005a640);
}

