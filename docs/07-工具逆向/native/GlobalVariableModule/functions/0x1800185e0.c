// rea decompile_all
// name: FUN_1800185e0
// address: 0x1800185e0
// body: available
// range: 0x1800185e0-0x180018694 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_1800185e0(undefined8 *param_1)

{
  _Ref_count_base *p_Var1;
  longlong lVar2;
  _Ref_count_base *local_38;
  undefined8 local_18 [3];
  
  p_Var1 = operator_new(0x68);
  if (p_Var1 == (_Ref_count_base *)0x0) {
    local_38 = (_Ref_count_base *)0x0;
  }
  else {
    local_38 = FUN_180018bc0(p_Var1);
  }
  FUN_180018aa0(local_18);
  lVar2 = FUN_1800081b0((longlong)local_38);
  _Resetp0<>(local_18,lVar2,local_38);
  shared_ptr<>(param_1,local_18);
  FUN_180016480((longlong)local_18);
  return param_1;
}

