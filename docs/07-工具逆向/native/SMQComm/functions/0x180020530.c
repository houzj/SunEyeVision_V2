// rea decompile_all
// name: FUN_180020530
// address: 0x180020530
// body: available
// range: 0x180020530-0x180020619 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_180020530(undefined8 *param_1,undefined8 param_2)

{
  void *_Dst;
  undefined8 uVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 local_58 [16];
  undefined8 local_48;
  undefined8 local_40;
  undefined1 local_38 [16];
  undefined8 local_28;
  undefined8 local_20;
  
  uVar3 = 0xfffffffffffffffe;
  uVar1 = 0;
  uVar2 = 0;
  _Dst = operator_new(0x90);
  if (_Dst != (void *)0x0) {
    memset(_Dst,0,0x90);
    local_40 = 0xf;
    local_48 = 0;
    local_58[0] = 0;
    FUN_180006430(local_58,&DAT_180043964,2);
    local_20 = 0xf;
    local_28 = 0;
    local_38[0] = 0;
    FUN_180006350(local_38,param_2,0,0xffffffffffffffff,uVar2,uVar3);
    uVar1 = FUN_180015cc0(_Dst,local_38,0,local_58);
  }
  *param_1 = uVar1;
  return param_1;
}

