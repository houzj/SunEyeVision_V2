// rea decompile_all
// name: FUN_18000b550
// address: 0x18000b550
// body: available
// range: 0x18000b550-0x18000b672 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000b672 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong FUN_18000b550(longlong param_1,longlong param_2)

{
  char cVar1;
  char cVar2;
  code *pcVar3;
  int iVar4;
  ulonglong in_RAX;
  char *pcVar5;
  ulonglong uVar6;
  longlong lVar7;
  int iVar8;
  
  if (param_2 == 0) {
    return in_RAX & 0xffffffffffffff00;
  }
  iVar8 = 0;
  iVar4 = (int)((*(longlong *)(param_1 + 0x18) - *(longlong *)(param_1 + 0x10)) / 0x310);
  if (0 < iVar4) {
    do {
      if (((*(longlong *)(param_1 + 0x10) != *(longlong *)(param_1 + 0x18)) &&
          (iVar8 < (int)((*(longlong *)(param_1 + 0x18) - *(longlong *)(param_1 + 0x10)) / 0x310)))
         && (-1 < iVar8)) {
        if ((ulonglong)((*(longlong *)(param_1 + 0x18) - *(longlong *)(param_1 + 0x10)) / 0x310) <=
            (ulonglong)(longlong)iVar8) {
          std::_Xout_of_range("invalid vector<T> subscript");
          pcVar3 = (code *)swi(3);
          uVar6 = (*pcVar3)();
          return uVar6;
        }
        pcVar5 = (char *)((longlong)iVar8 * 0x310 + *(longlong *)(param_1 + 0x10));
        if (pcVar5 != (char *)0x0) {
          lVar7 = param_2 - (longlong)pcVar5;
          do {
            cVar1 = *pcVar5;
            cVar2 = pcVar5[lVar7];
            if (cVar1 != cVar2) break;
            pcVar5 = pcVar5 + 1;
          } while (cVar2 != '\0');
          if (cVar1 == cVar2) {
            *(int *)(param_1 + 8) = iVar8;
            return 1;
          }
        }
      }
      iVar8 = iVar8 + 1;
    } while (iVar8 < iVar4);
  }
  return 0;
}

