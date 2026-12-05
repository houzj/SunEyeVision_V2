// rea decompile_all
// name: FUN_18004eb70
// address: 0x18004eb70
// body: available
// range: 0x18004eb70-0x18004ed29 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 FUN_18004eb70(longlong *param_1,longlong param_2)

{
  byte bVar1;
  uint uVar2;
  byte *pbVar3;
  longlong lVar4;
  int local_38;
  
  (**(code **)(*param_1 + 0x40))(param_1,param_2);
  if (*(int *)(param_2 + 0x58488) == 1) {
    for (local_38 = 0; local_38 < *(int *)(param_2 + 0x58490); local_38 = local_38 + 1) {
      pbVar3 = (byte *)(param_2 + 0x58498 + (longlong)local_38 * 0x118);
      lVar4 = (longlong)"DynamicInData" - (longlong)pbVar3;
      do {
        bVar1 = *pbVar3;
        if (bVar1 != pbVar3[lVar4]) {
          uVar2 = -(uint)(bVar1 < pbVar3[lVar4]) | 1;
          goto LAB_18004ec27;
        }
        pbVar3 = pbVar3 + 1;
      } while (bVar1 != 0);
      uVar2 = 0;
LAB_18004ec27:
      if (uVar2 == 0) {
        (**(code **)(*param_1 + 0x18))
                  (param_1,"DynamicInData",
                   *(undefined8 *)(param_2 + 0x585a0 + (longlong)local_38 * 0x118),
                   *(undefined4 *)(param_2 + 0x585a8 + (longlong)local_38 * 0x118));
      }
      else {
        pbVar3 = (byte *)(param_2 + 0x58498 + (longlong)local_38 * 0x118);
        lVar4 = (longlong)"DynamicOutData" - (longlong)pbVar3;
        do {
          bVar1 = *pbVar3;
          if (bVar1 != pbVar3[lVar4]) {
            uVar2 = -(uint)(bVar1 < pbVar3[lVar4]) | 1;
            goto LAB_18004ecbb;
          }
          pbVar3 = pbVar3 + 1;
        } while (bVar1 != 0);
        uVar2 = 0;
LAB_18004ecbb:
        if (uVar2 == 0) {
          (**(code **)(*param_1 + 0x18))
                    (param_1,"DynamicOutData",
                     *(undefined8 *)(param_2 + 0x585a0 + (longlong)local_38 * 0x118),
                     *(undefined4 *)(param_2 + 0x585a8 + (longlong)local_38 * 0x118));
        }
      }
    }
  }
  return 0;
}

