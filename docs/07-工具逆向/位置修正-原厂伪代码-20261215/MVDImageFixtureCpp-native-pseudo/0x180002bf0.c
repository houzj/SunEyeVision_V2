// rea decompile_all
// name: FUN_180002bf0
// address: 0x180002bf0
// body: available
// range: 0x180002bf0-0x180002dc7 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDImageFixtureCpp.pdb (GUID 2dd2dd85-ec1c-4d85-a1f2-b4fe9b572f66, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180002bf0(longlong param_1)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  int iVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  char *pcVar7;
  undefined1 auStackY_378 [32];
  CHAR local_348 [272];
  CHAR local_238;
  undefined1 local_237 [271];
  CHAR local_128;
  undefined1 local_127 [271];
  ulonglong local_18;
  
  local_18 = DAT_180008048 ^ (ulonglong)auStackY_378;
  local_238 = '\0';
  memset(local_237,0,0x103);
  local_348[0] = '\0';
  memset(local_348 + 1,0,0x103);
  local_128 = '\0';
  memset(local_127,0,0x103);
  BVar2 = SHGetSpecialFolderPathA((HWND)0x0,local_348,0x24,0);
  if (BVar2 == 0) {
    uVar5 = 0x801000ff;
  }
  else {
    uVar6 = 0xffffffffffffffff;
    pcVar7 = local_348;
    do {
      if (uVar6 == 0) break;
      uVar6 = uVar6 - 1;
      cVar1 = *pcVar7;
      pcVar7 = pcVar7 + 1;
    } while (cVar1 != '\0');
    sprintf_s(local_348 + (~uVar6 - 1),0x104 - (~uVar6 - 1),"\\Temp");
    DVar3 = GetEnvironmentVariableA("MVDALGO_DEV_ENV",&local_238,0x104);
    if (DVar3 != 0) {
      strncat_s(&local_238,0x104,"\\MVDTools\\Log\\LogConfig.ini",0x1b);
      iVar4 = _access(&local_238,0);
      if ((iVar4 == 0) &&
         (DVar3 = GetPrivateProfileStringA("LogConfig","Path","",&local_128,0x104,&local_238),
         DVar3 != 0)) {
        strncmp(&local_128,"X:\\Windows\\Temp",0x104);
      }
    }
    sprintf_s((char *)(param_1 + 9),0x104,"%s\\MVDSDKLog\\DebugImage");
    uVar5 = 0;
  }
  return uVar5;
}

