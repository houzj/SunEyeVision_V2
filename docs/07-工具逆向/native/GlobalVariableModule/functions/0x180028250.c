// rea decompile_all
// name: FUN_180028250
// address: 0x180028250
// body: available
// range: 0x180028250-0x18002860d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_180028250(longlong param_1,longlong param_2,int param_3)

{
  int iVar1;
  undefined1 uVar2;
  undefined4 in_register_00000084;
  int local_34;
  ulonglong local_28;
  ulonglong local_20;
  
  local_34 = 0;
  uVar2 = VM_M_SetGlobalVarLockStatus
                    (*(undefined4 *)(param_1 + 0x48),*(undefined4 *)(param_1 + 0x48),
                     CONCAT71((int7)(CONCAT44(in_register_00000084,param_3) >> 8),1));
  for (local_28 = 0; local_28 < (ulonglong)(longlong)param_3; local_28 = local_28 + 1) {
    iVar1 = *(int *)(param_2 + 0x100 + local_28 * 0x130);
    if (iVar1 == 0) {
      if (*(longlong *)(param_2 + 0x108 + local_28 * 0x130) == 0) {
        local_34 = VM_M_SetGlobalVarInt(*(undefined8 *)(param_1 + 8),param_2 + local_28 * 0x130,0,0)
        ;
      }
      else {
        local_34 = FUN_1800295b0(param_1,(char *)(param_2 + local_28 * 0x130),
                                 *(longlong *)(param_2 + 0x108 + local_28 * 0x130),
                                 *(int *)(param_2 + 0x104 + local_28 * 0x130),uVar2,'\x01');
      }
    }
    else if (iVar1 == 1) {
      if (*(longlong *)(param_2 + 0x110 + local_28 * 0x130) == 0) {
        local_34 = VM_M_SetGlobalVarFloat
                             (*(undefined8 *)(param_1 + 8),param_2 + local_28 * 0x130,0,0);
      }
      else {
        local_34 = FUN_180029eb0(param_1,(char *)(param_2 + local_28 * 0x130),
                                 *(float **)(param_2 + 0x110 + local_28 * 0x130),
                                 *(int *)(param_2 + 0x104 + local_28 * 0x130),uVar2,'\x01');
      }
    }
    else if (iVar1 == 2) {
      if (*(longlong *)(param_2 + 0x118 + local_28 * 0x130) == 0) {
        local_34 = VM_M_SetGlobalVarString(*(undefined8 *)(param_1 + 8),param_2 + local_28 * 0x130);
      }
      else {
        local_34 = FUN_18002a7b0(param_1,(char *)(param_2 + local_28 * 0x130),
                                 *(longlong *)(param_2 + 0x118 + local_28 * 0x130),
                                 *(int *)(param_2 + 0x104 + local_28 * 0x130),uVar2,'\x01');
      }
    }
    else if ((iVar1 == 4) && (*(longlong *)(param_2 + 0x118 + local_28 * 0x130) != 0)) {
      for (local_20 = 0;
          local_20 < (ulonglong)(longlong)*(int *)(param_2 + 0x104 + local_28 * 0x130);
          local_20 = local_20 + 1) {
        local_34 = FUN_18002b2e0(param_1,(char *)(param_2 + local_28 * 0x130),
                                 *(void **)(*(longlong *)(param_2 + 0x118 + local_28 * 0x130) +
                                           local_20 * 0x60),
                                 *(int *)(*(longlong *)(param_2 + 0x118 + local_28 * 0x130) + 8 +
                                         local_20 * 0x60),(undefined4)local_20);
      }
    }
  }
  VM_M_SetGlobalVarLockStatus(*(undefined4 *)(param_1 + 0x48),*(undefined4 *)(param_1 + 0x48),0);
  return local_34;
}

