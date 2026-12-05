// rea decompile_all
// name: FUN_180024a10
// address: 0x180024a10
// body: available
// range: 0x180024a10-0x180024b9f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong *
FUN_180024a10(longlong param_1,longlong *param_2,longlong param_3,int param_4,uint param_5)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  longlong lVar3;
  longlong lVar4;
  int iVar5;
  
  puVar1 = *(ulonglong **)(param_1 + 0x40);
  uVar2 = *puVar1;
  if ((uVar2 != 0) && (*(ulonglong *)(param_1 + 0x68) < uVar2)) {
    *(ulonglong *)(param_1 + 0x68) = uVar2;
  }
  if ((param_5 & 1) == 0) {
LAB_180024afe:
    if (((param_5 & 2) == 0) || (*puVar1 == 0)) {
      if (param_3 != 0) {
        param_3 = *(longlong *)_BADOFF_exref;
      }
      goto LAB_180024b84;
    }
    if (param_4 == 2) {
      param_3 = param_3 + (*(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18));
    }
    else if (param_4 == 1) {
      param_3 = param_3 + (*puVar1 - **(longlong **)(param_1 + 0x18));
    }
    else if (param_4 != 0) {
      param_3 = *(longlong *)_BADOFF_exref;
    }
    if ((-1 < param_3) &&
       (param_3 <= *(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18))) {
      iVar5 = ((int)**(longlong **)(param_1 + 0x18) - (int)*puVar1) + (int)param_3;
      **(int **)(param_1 + 0x58) = **(int **)(param_1 + 0x58) - iVar5;
      **(longlong **)(param_1 + 0x40) = **(longlong **)(param_1 + 0x40) + (longlong)iVar5;
      goto LAB_180024b84;
    }
  }
  else {
    lVar3 = **(longlong **)(param_1 + 0x38);
    if (lVar3 == 0) goto LAB_180024afe;
    if (param_4 == 2) {
      param_3 = param_3 + (*(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18));
    }
    else if (param_4 == 1) {
      if ((param_5 & 2) == 0) {
        param_3 = param_3 + (lVar3 - **(longlong **)(param_1 + 0x18));
      }
      else {
LAB_180024a8d:
        param_3 = *(longlong *)_BADOFF_exref;
      }
    }
    else if (param_4 != 0) goto LAB_180024a8d;
    if ((-1 < param_3) &&
       (param_3 <= *(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18))) {
      iVar5 = ((int)**(longlong **)(param_1 + 0x18) - (int)**(longlong **)(param_1 + 0x38)) +
              (int)param_3;
      **(int **)(param_1 + 0x50) = **(int **)(param_1 + 0x50) - iVar5;
      **(longlong **)(param_1 + 0x38) = **(longlong **)(param_1 + 0x38) + (longlong)iVar5;
      if ((param_5 & 2) != 0) {
        lVar3 = **(longlong **)(param_1 + 0x40);
        if (lVar3 != 0) {
          iVar5 = **(int **)(param_1 + 0x58);
          lVar4 = **(longlong **)(param_1 + 0x38);
          **(longlong **)(param_1 + 0x40) = lVar4;
          **(int **)(param_1 + 0x58) = (iVar5 + (int)lVar3) - (int)lVar4;
        }
      }
      goto LAB_180024b84;
    }
  }
  param_3 = *(longlong *)_BADOFF_exref;
LAB_180024b84:
  param_2[1] = 0;
  *(undefined4 *)(param_2 + 2) = 0;
  *param_2 = param_3;
  return param_2;
}

