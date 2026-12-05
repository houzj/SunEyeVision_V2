// rea decompile_all
// name: FUN_1800087a0
// address: 0x1800087a0
// body: available
// range: 0x1800087a0-0x180008889 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


char * FUN_1800087a0(char *param_1,char *param_2,longlong *param_3)

{
  char cVar1;
  bool bVar2;
  char *pcVar3;
  char *pcVar4;
  int iVar5;
  uint uVar6;
  
  pcVar4 = param_1 + 1;
  iVar5 = 1;
  pcVar3 = param_1 + (int)(uint)(pcVar4 != param_2);
  uVar6 = (uint)(pcVar4 != param_2);
  do {
    cVar1 = *pcVar3;
    if (cVar1 == '<') {
LAB_180008818:
      if (0 < (int)uVar6) {
        cVar1 = *param_1;
        if (cVar1 == '{') {
          FUN_1800023b0(param_1,"invalid fill character \'{\'");
          return param_1;
        }
        pcVar4 = param_1 + 2;
        *(short *)(*param_3 + 4) = (short)cVar1;
        param_1 = (char *)(ulonglong)(uint)(int)cVar1;
      }
      if ((iVar5 == 4) && (8 < (int)param_3[2] - 1U)) {
        FUN_1800023b0(param_1,"format specifier requires numeric argument");
      }
      *(int *)(*param_3 + 8) = iVar5;
      return pcVar4;
    }
    if (cVar1 == '=') {
      iVar5 = 4;
      goto LAB_180008818;
    }
    if (cVar1 == '>') {
      iVar5 = 2;
      goto LAB_180008818;
    }
    if (cVar1 == '^') {
      iVar5 = 3;
      goto LAB_180008818;
    }
    pcVar3 = pcVar3 + -1;
    bVar2 = (int)uVar6 < 1;
    uVar6 = uVar6 - 1;
    if (bVar2) {
      return param_1;
    }
  } while( true );
}

