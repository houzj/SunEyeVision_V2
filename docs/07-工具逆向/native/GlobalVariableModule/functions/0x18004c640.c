// rea decompile_all
// name: FUN_18004c640
// address: 0x18004c640
// body: available
// range: 0x18004c640-0x18004c71e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18004c640(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 param_5)

{
  undefined8 *puVar1;
  byte *pbVar2;
  undefined1 local_58 [8];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_50;
  undefined8 *local_40;
  undefined8 *local_38;
  undefined8 local_30;
  undefined1 *local_28;
  undefined8 local_20;
  undefined8 local_18 [3];
  
  local_20 = 0xfffffffffffffffe;
  local_50 = (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)
             FUN_180001580(0x38,param_2);
  if (local_50 != (_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)0x0) {
    local_28 = local_58;
    local_40 = local_18;
    FUN_180002550(param_5);
    local_30 = allocator<>(local_28);
    puVar1 = (undefined8 *)FUN_180002550(param_4);
    local_38 = FUN_18000cda0(local_40,puVar1);
    pbVar2 = (byte *)FUN_180002550(param_3);
    FUN_18004cd90(local_50,(ulonglong)*pbVar2,local_38);
  }
  return;
}

