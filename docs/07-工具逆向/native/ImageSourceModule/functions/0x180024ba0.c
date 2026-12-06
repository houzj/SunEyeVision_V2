// rea decompile_all
// name: FUN_180024ba0
// address: 0x180024ba0
// body: available
// range: 0x180024ba0-0x180024ca4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong * FUN_180024ba0(longlong param_1,longlong *param_2,longlong *param_3,byte param_4)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  longlong lVar3;
  int iVar4;
  longlong lVar5;
  longlong lVar6;
  
  lVar5 = param_3[1] + *param_3;
  puVar1 = *(ulonglong **)(param_1 + 0x40);
  uVar2 = *puVar1;
  if ((uVar2 != 0) && (*(ulonglong *)(param_1 + 0x68) < uVar2)) {
    *(ulonglong *)(param_1 + 0x68) = uVar2;
  }
  lVar3 = *(longlong *)_BADOFF_exref;
  lVar6 = lVar5;
  if (lVar5 != lVar3) {
    lVar6 = lVar3;
    if (((param_4 & 1) == 0) || (**(longlong **)(param_1 + 0x38) == 0)) {
      if (((param_4 & 2) != 0) &&
         (((*puVar1 != 0 && (-1 < lVar5)) &&
          (lVar5 <= *(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18))))) {
        iVar4 = ((int)**(longlong **)(param_1 + 0x18) - (int)*puVar1) + (int)lVar5;
        **(int **)(param_1 + 0x58) = **(int **)(param_1 + 0x58) - iVar4;
        **(longlong **)(param_1 + 0x40) = **(longlong **)(param_1 + 0x40) + (longlong)iVar4;
        lVar6 = lVar5;
      }
    }
    else if ((-1 < lVar5) &&
            (lVar5 <= *(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18))) {
      iVar4 = ((int)**(longlong **)(param_1 + 0x18) - (int)**(longlong **)(param_1 + 0x38)) +
              (int)lVar5;
      **(int **)(param_1 + 0x50) = **(int **)(param_1 + 0x50) - iVar4;
      **(longlong **)(param_1 + 0x38) = **(longlong **)(param_1 + 0x38) + (longlong)iVar4;
      lVar6 = lVar5;
      if ((param_4 & 2) != 0) {
        lVar3 = **(longlong **)(param_1 + 0x40);
        if (lVar3 != 0) {
          iVar4 = **(int **)(param_1 + 0x58);
          lVar6 = **(longlong **)(param_1 + 0x38);
          **(longlong **)(param_1 + 0x40) = lVar6;
          **(int **)(param_1 + 0x58) = (iVar4 + (int)lVar3) - (int)lVar6;
          lVar6 = lVar5;
        }
      }
    }
  }
  *param_2 = lVar6;
  param_2[1] = 0;
  *(undefined4 *)(param_2 + 2) = 0;
  return param_2;
}

