// rea decompile_all
// name: HKR_MQ_Close
// address: 0x18002ad70
// body: available
// range: 0x18002ad70-0x18002adf0 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 HKR_MQ_Close(longlong *param_1)

{
  undefined8 *puVar1;
  void *local_28 [3];
  ulonglong local_10;
  
                    /* 0x2ad70  2  HKR_MQ_Close */
  if (param_1 == (longlong *)0x0) {
    return 2;
  }
  if (((*(int *)((longlong)param_1 + 0x7c) - 1U & 0xfffffffc) == 0) &&
     (*(int *)((longlong)param_1 + 0x7c) != 3)) {
    puVar1 = (undefined8 *)FUN_18002ad00(param_1,local_28);
    if (0xf < (ulonglong)puVar1[3]) {
      puVar1 = (undefined8 *)*puVar1;
    }
    (**(code **)(*param_1 + 0x10))(param_1,puVar1);
    if (0xf < local_10) {
      operator_delete(local_28[0]);
    }
  }
  else {
    (**(code **)(*param_1 + 0x48))(param_1,0);
  }
  (**(code **)*param_1)(param_1,1);
  return 0;
}

