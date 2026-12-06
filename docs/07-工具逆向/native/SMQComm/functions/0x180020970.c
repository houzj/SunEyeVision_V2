// rea decompile_all
// name: FUN_180020970
// address: 0x180020970
// body: available
// range: 0x180020970-0x180020a61 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180020970(longlong *param_1,short *param_2,short *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  short *_Src;
  short *psVar5;
  longlong lVar6;
  
  _Src = param_2;
  while( true ) {
    while( true ) {
      if (param_2 == param_3) {
        FUN_180020b40(*param_1,_Src,param_3);
        return;
      }
      if (*param_2 == 0x7d) break;
      param_2 = param_2 + 1;
    }
    psVar5 = param_2 + 1;
    if ((psVar5 == param_3) || (*psVar5 != 0x7d)) break;
    lVar2 = *param_1;
    puVar3 = *(undefined8 **)(lVar2 + 0x18);
    lVar4 = puVar3[2];
    lVar6 = (longlong)psVar5 - (longlong)_Src >> 1;
    uVar1 = lVar4 + lVar6;
    if ((ulonglong)puVar3[3] < uVar1) {
      (**(code **)*puVar3)(puVar3,uVar1);
    }
    puVar3[2] = uVar1;
    if (lVar6 != 0) {
      memmove((void *)(puVar3[1] + lVar4 * 2),_Src,lVar6 * 2);
    }
    *(undefined8 **)(lVar2 + 0x18) = puVar3;
    param_2 = param_2 + 2;
    _Src = param_2;
  }
  FUN_1800023b0();
  return;
}

