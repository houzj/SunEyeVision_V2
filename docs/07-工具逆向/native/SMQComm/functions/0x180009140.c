// rea decompile_all
// name: FUN_180009140
// address: 0x180009140
// body: available
// range: 0x180009140-0x1800092bc inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


char * FUN_180009140(undefined4 param_1,char *param_2,undefined8 *param_3)

{
  char *in_RCX;
  char *pcVar1;
  uint uVar2;
  char cVar3;
  char *local_28;
  longlong lStack_20;
  
  cVar3 = *in_RCX;
  if ((cVar3 == '}') || (cVar3 == ':')) {
    FUN_18000ab00(*param_3,0);
    return in_RCX;
  }
  if ((byte)(cVar3 - 0x30U) < 10) {
    if (cVar3 == '0') {
      pcVar1 = in_RCX + 1;
      uVar2 = 0;
    }
    else {
      uVar2 = 0;
      pcVar1 = in_RCX;
      do {
        if (0xccccccc < uVar2) {
          uVar2 = 0x80000000;
          goto LAB_1800091c8;
        }
        pcVar1 = pcVar1 + 1;
        uVar2 = (int)cVar3 + (uVar2 * 5 + -0x18) * 2;
      } while ((pcVar1 != param_2) && (cVar3 = *pcVar1, (byte)(cVar3 - 0x30U) < 10));
      if (0x7fffffff < uVar2) {
LAB_1800091c8:
        param_1 = FUN_1800023b0(in_RCX,"number is too big");
      }
    }
    in_RCX = pcVar1;
    if ((pcVar1 != param_2) && ((*pcVar1 == '}' || (*pcVar1 == ':')))) {
      FUN_18000ac40(*param_3,uVar2);
      return pcVar1;
    }
  }
  else if (((byte)(cVar3 + 0xbfU) < 0x3a) &&
          (pcVar1 = in_RCX,
          (0x3ffffff43ffffffU >> ((longlong)(char)(cVar3 + 0xbfU) & 0x3fU) & 1) != 0)) {
    while (pcVar1 = pcVar1 + 1, pcVar1 != param_2) {
      cVar3 = *pcVar1;
      if (((0x39 < (byte)(cVar3 + 0xbfU)) ||
          ((0x3ffffff43ffffffU >> ((longlong)(char)(cVar3 + 0xbfU) & 0x3fU) & 1) == 0)) &&
         ((cVar3 < '0' || ('9' < cVar3)))) break;
    }
    lStack_20 = (longlong)pcVar1 - (longlong)in_RCX;
    local_28 = in_RCX;
    FUN_18000ad70(*param_3,&local_28);
    return pcVar1;
  }
  FUN_1800023b0(param_1,"invalid format string");
  return in_RCX;
}

