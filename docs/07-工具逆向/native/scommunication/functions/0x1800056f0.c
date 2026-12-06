// rea decompile_all
// name: FUN_1800056f0
// address: 0x1800056f0
// body: available
// range: 0x1800056f0-0x180005780 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong * FUN_1800056f0(longlong *param_1,int *param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  int *local_18 [2];
  
  plVar3 = (longlong *)*param_1;
  plVar4 = plVar3;
  if (*(char *)(plVar3[1] + 0x19) == '\0') {
    plVar1 = (longlong *)plVar3[1];
    do {
      if (*(int *)((longlong)plVar1 + 0x1c) < *param_2) {
        plVar2 = (longlong *)plVar1[2];
      }
      else {
        plVar2 = (longlong *)*plVar1;
        plVar4 = plVar1;
      }
      plVar1 = plVar2;
    } while (*(char *)((longlong)plVar2 + 0x19) == '\0');
  }
  if ((plVar4 != plVar3) && (*(int *)((longlong)plVar4 + 0x1c) <= *param_2)) {
    return plVar4 + 4;
  }
  local_18[0] = param_2;
  plVar3 = (longlong *)FUN_180005dc0(param_1,param_2,local_18);
  FUN_180005e00(param_1,local_18,plVar4,(int *)((longlong)plVar3 + 0x1c),plVar3);
  return (longlong *)(local_18[0] + 8);
}

