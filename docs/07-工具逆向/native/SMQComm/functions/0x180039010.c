// rea decompile_all
// name: FUN_180039010
// address: 0x180039010
// body: available
// range: 0x180039010-0x1800390f5 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 FUN_180039010(char *param_1,u_short param_2,undefined8 *param_3)

{
  char cVar1;
  u_short uVar2;
  ulong uVar3;
  longlong lVar4;
  char *pcVar5;
  
  *param_3 = 0;
  param_3[1] = 0;
  param_3[2] = 0;
  *(undefined4 *)(param_3 + 3) = 0;
  if (param_1 != (char *)0x0) {
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (param_1[lVar4] != '\0');
    if (lVar4 != 0) {
      pcVar5 = strstr(param_1,":");
      if ((pcVar5 == (char *)0x0) && (*param_1 == '0')) {
        pcVar5 = param_1;
        do {
          cVar1 = *pcVar5;
          pcVar5 = pcVar5 + 1;
          if (cVar1 == '\0') break;
        } while (*pcVar5 == pcVar5[(longlong)"0.0.0.0" - (longlong)param_1]);
      }
      uVar3 = inet_addr(param_1);
      *(ulong *)((longlong)param_3 + 4) = uVar3;
      if (uVar3 == 0xffffffff) {
        return 0xffffffff;
      }
      *(undefined2 *)param_3 = 2;
      uVar2 = htons(param_2);
      *(u_short *)((longlong)param_3 + 2) = uVar2;
      return 0;
    }
  }
  *(undefined4 *)((longlong)param_3 + 4) = 0;
  *(undefined2 *)param_3 = 2;
  uVar2 = htons(param_2);
  *(u_short *)((longlong)param_3 + 2) = uVar2;
  return 0;
}

