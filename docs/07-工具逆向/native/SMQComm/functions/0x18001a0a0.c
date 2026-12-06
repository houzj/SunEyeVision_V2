// rea decompile_all
// name: FUN_18001a0a0
// address: 0x18001a0a0
// body: available
// range: 0x18001a0a0-0x18001a21d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18001a0a0(longlong param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined4 local_a8 [2];
  code *local_a0;
  longlong local_98;
  undefined4 local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined8 local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined8 local_60;
  undefined8 local_58;
  undefined8 local_50;
  undefined8 local_48;
  _SYSTEM_INFO local_38;
  
  local_a8[0] = 0xffffffff;
  local_88 = 0;
  local_80 = 0;
  local_78 = 0;
  local_70 = 0;
  local_68 = 0;
  local_60 = 0;
  local_58 = 0;
  local_50 = 0;
  local_48 = 0;
  local_90 = 500;
  local_a0 = FUN_180019b00;
  local_98 = param_1;
  uVar3 = FUN_180005ec0();
  iVar2 = FUN_180029e20(uVar3,local_a8);
  *(int *)(param_1 + 8) = iVar2;
  if (iVar2 < 0) {
    cVar1 = FUN_180002bf0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_180002910();
      FUN_180002af0(uVar3,4,"[%s@%d] register timer event failed","CCommFactory::InitRes",0x88);
    }
    return 10;
  }
  cVar1 = FUN_180002bf0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_180002910();
    FUN_180002af0(uVar3,2,"[%s@%d] set log---call register timer,timer id[%d],this[%p]",
                  "CCommFactory::InitRes",0x8b,*(undefined4 *)(param_1 + 8),param_1);
  }
  FUN_18001a880(param_1);
  if (DAT_18005f2b0 == 0) {
    GetSystemInfo(&local_38);
    if (4 < (int)local_38.dwNumberOfProcessors) {
      local_38.dwNumberOfProcessors = 4;
    }
    DAT_18005f2b0 = FUN_18003a000(local_38.dwNumberOfProcessors);
  }
  cVar1 = FUN_180002bf0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_180002910();
    FUN_180002af0(uVar3,2,"[%s@%d] HPR Version[0x%x]","CCommFactory::InitRes",0x91,0x101000c);
  }
  return 0;
}

