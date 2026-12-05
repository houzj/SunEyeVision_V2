// rea decompile_all
// name: FUN_18001e7b0
// address: 0x18001e7b0
// body: available
// range: 0x18001e7b0-0x18001e8b8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_18001e7b0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4)

{
  short *psVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined2 local_48 [8];
  undefined8 local_38;
  undefined8 local_30;
  
  puVar4 = (undefined8 *)0x0;
  puVar2 = operator_new(0x98);
  puVar3 = puVar4;
  if (puVar2 != (undefined8 *)0x0) {
    *(undefined4 *)(puVar2 + 1) = 1;
    *(undefined4 *)((longlong)puVar2 + 0xc) = 1;
    *puVar2 = std::_Ref_count_obj<spdlog::sinks::rotating_file_sink<std::mutex>_>::vftable;
    puVar3 = puVar2;
    if (puVar2 + 2 != (undefined8 *)0x0) {
      psVar1 = (short *)*param_2;
      local_30 = 7;
      local_38 = 0;
      local_48[0] = 0;
      if (*psVar1 != 0) {
        puVar4 = (undefined8 *)0xffffffffffffffff;
        do {
          puVar4 = (undefined8 *)((longlong)puVar4 + 1);
        } while (psVar1[(longlong)puVar4] != 0);
      }
      FUN_18001c550(local_48,psVar1,puVar4);
      FUN_180020620(puVar2 + 2,local_48,*param_3,*param_4);
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180006b60(param_1,puVar3 + 2,puVar3);
  return param_1;
}

