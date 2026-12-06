// rea decompile_all
// name: FUN_180003600
// address: 0x180003600
// body: available
// range: 0x180003600-0x1800036e4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180003600(longlong param_1,longlong param_2)

{
  undefined2 uVar1;
  char cVar2;
  undefined8 uVar3;
  longlong *plVar4;
  
  if (param_2 != 0) {
    plVar4 = (longlong *)(param_1 + 0x140);
    cVar2 = FUN_180031260(param_2,plVar4,(undefined2 *)(param_1 + 0x13e));
    if (cVar2 != '\0') {
      cVar2 = FUN_180002bf0(2);
      if (cVar2 != '\0') {
        if (0xf < *(ulonglong *)(param_1 + 0x158)) {
          plVar4 = (longlong *)*plVar4;
        }
        uVar1 = *(undefined2 *)(param_1 + 0x13e);
        uVar3 = FUN_180002910();
        FUN_180002af0(uVar3,2,"[%s@%d] bind localip[%s],port[%d]","CMQCommBaseClient::BindPort",0xcd
                      ,plVar4,uVar1);
      }
      return 0;
    }
  }
  cVar2 = FUN_180002bf0(4);
  if (cVar2 != '\0') {
    uVar3 = FUN_180002910();
    FUN_180002af0(uVar3,4,"[%s@%d] get local bind port failed,addr[%s]",
                  "CMQCommBaseClient::BindPort",0xca,param_2);
  }
  return 2;
}

