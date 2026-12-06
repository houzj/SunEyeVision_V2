// rea decompile_all
// name: FUN_18000c070
// address: 0x18000c070
// body: available
// range: 0x18000c070-0x18000c12a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18000c070(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  void *pvVar2;
  void *_Dst;
  ulonglong uVar3;
  ulonglong uVar4;
  char *pcVar5;
  size_t sVar6;
  char *pcVar7;
  char *pcVar8;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pvVar2 = *(void **)(param_1 + 8);
    _Dst = (void *)*param_2;
    sVar6 = (*(longlong *)(param_1 + 0x10) - (longlong)pvVar2) + (longlong)pvVar2;
    memmove(_Dst,pvVar2,sVar6);
    *param_2 = sVar6 + (longlong)_Dst;
  }
  sVar6 = *(size_t *)(param_1 + 0x20);
  pvVar2 = (void *)*param_2;
  memset(pvVar2,(int)*(char *)(param_1 + 0x18),sVar6);
  lVar1 = (longlong)pvVar2 + sVar6;
  *param_2 = lVar1;
  uVar3 = *(ulonglong *)(*(longlong *)(param_1 + 0x28) + 0x10);
  pcVar7 = (char *)(*(int *)(param_1 + 0x30) + lVar1);
  pcVar5 = "0123456789abcdef";
  pcVar8 = pcVar7;
  if (*(char *)(*(longlong *)(*(longlong *)(param_1 + 0x28) + 8) + 0x11) != 'x') {
    pcVar5 = "0123456789ABCDEF";
  }
  do {
    pcVar8 = pcVar8 + -1;
    uVar4 = uVar3 >> 4;
    *pcVar8 = pcVar5[(uint)uVar3 & 0xf];
    uVar3 = uVar4;
  } while (uVar4 != 0);
  *param_2 = (longlong)pcVar7;
  return;
}

