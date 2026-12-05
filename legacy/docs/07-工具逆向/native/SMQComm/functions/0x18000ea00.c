// rea decompile_all
// name: FUN_18000ea00
// address: 0x18000ea00
// body: available
// range: 0x18000ea00-0x18000eb14 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 FUN_18000ea00(longlong *param_1)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  longlong *plVar4;
  
  cVar1 = FUN_180002bf0(2);
  if (cVar1 != '\0') {
    plVar4 = param_1 + 0x22;
    if (0xf < (ulonglong)param_1[0x25]) {
      plVar4 = (longlong *)*plVar4;
    }
    uVar3 = FUN_180002910();
    FUN_180002af0(uVar3,2,"[%s@%d] call reconnect to rep server[%s]",
                  "CMQCommRequire::ProcessReconnect",0xf3,plVar4);
  }
  if ((char)param_1[0x21] == '\0') {
    SetEvent((HANDLE)param_1[0x38]);
    cVar1 = FUN_180002bf0(2);
    if (cVar1 != '\0') {
      plVar4 = param_1 + 0x22;
      if (0xf < (ulonglong)param_1[0x25]) {
        plVar4 = (longlong *)*plVar4;
      }
      uVar3 = FUN_180002910();
      FUN_180002af0(uVar3,2,"[%s@%d] [Require] exit reconnect to server[%s]",
                    "CMQCommRequire::ProcessReconnect",0xf6,plVar4);
    }
    return 0;
  }
  ResetEvent((HANDLE)param_1[0x38]);
  plVar4 = param_1 + 0x22;
  if (0xf < (ulonglong)param_1[0x25]) {
    plVar4 = (longlong *)*plVar4;
  }
  uVar2 = (**(code **)(*param_1 + 0x90))(param_1,plVar4,1,5,1);
  SetEvent((HANDLE)param_1[0x38]);
  return uVar2;
}

