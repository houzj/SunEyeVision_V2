// rea decompile_all
// name: FUN_1800047b0
// address: 0x1800047b0
// body: available
// range: 0x1800047b0-0x1800048d0 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800047b0(uint *param_1)

{
  u_short uVar1;
  int iVar2;
  SOCKET s;
  undefined1 auStack_58 [32];
  int local_38 [2];
  sockaddr local_30;
  sockaddr local_20;
  ulonglong local_10;
  
  local_10 = DAT_18001c000 ^ (ulonglong)auStack_58;
  if (param_1 == (uint *)0x0) {
    return 0xe0000001;
  }
  s = socket(2,1,0);
  if (s != 0xffffffffffffffff) {
    local_30.sa_family = 2;
    local_30.sa_data[0] = '\0';
    local_30.sa_data[1] = '\0';
    local_30.sa_data[2] = '\0';
    local_30.sa_data[3] = '\0';
    local_30.sa_data[4] = '\0';
    local_30.sa_data[5] = '\0';
    local_30.sa_data[6] = '\0';
    local_30.sa_data[7] = '\0';
    local_30.sa_data[8] = '\0';
    local_30.sa_data[9] = '\0';
    local_30.sa_data[10] = '\0';
    local_30.sa_data[0xb] = '\0';
    local_30.sa_data[0xc] = '\0';
    local_30.sa_data[0xd] = '\0';
    uVar1 = htons(0);
    local_30.sa_data[0] = (char)uVar1;
    local_30.sa_data[1] = (char)(uVar1 >> 8);
    iVar2 = bind(s,&local_30,0x10);
    if (iVar2 == 0) {
      local_38[0] = 0x10;
      local_20.sa_family = 0;
      local_20.sa_data[0] = '\0';
      local_20.sa_data[1] = '\0';
      local_20.sa_data[2] = '\0';
      local_20.sa_data[3] = '\0';
      local_20.sa_data[4] = '\0';
      local_20.sa_data[5] = '\0';
      local_20.sa_data[6] = '\0';
      local_20.sa_data[7] = '\0';
      local_20.sa_data[8] = '\0';
      local_20.sa_data[9] = '\0';
      local_20.sa_data[10] = '\0';
      local_20.sa_data[0xb] = '\0';
      local_20.sa_data[0xc] = '\0';
      local_20.sa_data[0xd] = '\0';
      iVar2 = getsockname(s,&local_20,local_38);
      if (iVar2 == 0) {
        uVar1 = ntohs(local_20.sa_data._0_2_);
        *param_1 = (uint)uVar1;
        closesocket(s);
        return 0;
      }
    }
  }
  return 0xe0000002;
}

