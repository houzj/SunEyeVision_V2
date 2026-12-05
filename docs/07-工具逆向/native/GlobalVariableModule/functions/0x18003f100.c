// rea decompile_all
// name: FUN_18003f100
// address: 0x18003f100
// body: available
// range: 0x18003f100-0x18003f222 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong FUN_18003f100(undefined8 param_1)

{
  undefined8 uVar1;
  undefined1 *puVar2;
  longlong local_58;
  undefined1 local_50;
  undefined1 local_4f [2];
  undefined1 local_4d;
  undefined1 local_4c [4];
  undefined8 local_48;
  undefined8 local_40;
  longlong local_38;
  longlong local_30;
  undefined8 local_28;
  undefined8 local_20;
  undefined8 local_18;
  
  local_18 = 0xfffffffffffffffe;
  uVar1 = Getal(param_1,&local_4d);
  local_58 = FUN_18003f410(uVar1,1);
  local_48 = FUN_180002550(local_58);
  local_20 = Getal(param_1,local_4c);
  uVar1 = FUN_180002550(local_48);
  construct<>(local_20,uVar1,&local_58);
  local_30 = FUN_1800082d0(local_58);
  local_40 = Getal(param_1,&local_50);
  uVar1 = FUN_180002550(local_30);
  construct<>(local_40,uVar1,&local_58);
  local_38 = FUN_1800081b0(local_58);
  local_28 = Getal(param_1,local_4f);
  uVar1 = FUN_180002550(local_38);
  construct<>(local_28,uVar1,&local_58);
  puVar2 = (undefined1 *)FUN_18000b830(local_58);
  *puVar2 = 1;
  puVar2 = (undefined1 *)FUN_1800081a0(local_58);
  *puVar2 = 1;
  return local_58;
}

