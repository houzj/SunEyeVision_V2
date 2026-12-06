// rea decompile_all
// name: FUN_1800362d0
// address: 0x1800362d0
// body: available
// range: 0x1800362d0-0x1800365f0 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x000180036343) */

_Container_base0 * FUN_1800362d0(_Container_base0 *param_1,_Container_base0 *param_2)

{
  bool bVar1;
  ulonglong uVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined1 local_57;
  undefined1 local_56;
  undefined1 local_55 [5];
  undefined1 *local_50;
  undefined8 local_48;
  ulonglong local_40;
  longlong local_38;
  longlong local_30;
  ulonglong local_20;
  undefined8 local_18;
  
  local_18 = 0xfffffffffffffffe;
  if (param_1 != param_2) {
    local_48 = Getal(param_2,&local_57);
    Getal(param_1,local_55);
    operator!=<>();
    std::_Container_base0::_Orphan_all(param_1);
    bVar1 = FUN_18003a400((longlong *)param_2);
    if (bVar1) {
      FUN_180036810(param_1);
    }
    else {
      local_20 = FUN_180036650((longlong *)param_1);
      uVar2 = FUN_180036650((longlong *)param_2);
      if (local_20 < uVar2) {
        local_40 = FUN_18003a3a0((longlong *)param_1);
        uVar2 = FUN_180036650((longlong *)param_2);
        if (local_40 < uVar2) {
          if (*(longlong *)param_1 != 0) {
            FID_conflict__Destroy(param_1,*(longlong *)param_1,*(longlong *)(param_1 + 8));
            local_38 = (*(longlong *)(param_1 + 0x10) - *(longlong *)param_1) / 0x94;
            uVar4 = Getal(param_1,&local_56);
            deallocate(uVar4,*(void **)param_1);
          }
          uVar2 = FUN_180036650((longlong *)param_2);
          uVar2 = FUN_18003a440((longlong *)param_1,uVar2);
          if ((uVar2 & 0xff) != 0) {
            uVar4 = FUN_180040370(param_1,*(undefined8 *)param_2,*(undefined8 *)(param_2 + 8),
                                  *(undefined8 *)param_1);
            *(undefined8 *)(param_1 + 8) = uVar4;
          }
        }
        else {
          lVar3 = FUN_180036650((longlong *)param_1);
          local_50 = (undefined1 *)(lVar3 * 0x94 + *(longlong *)param_2);
          _Move<>(*(undefined1 **)param_2,local_50,*(undefined1 **)param_1);
          uVar4 = FUN_180040370(param_1,local_50,*(undefined8 *)(param_2 + 8),
                                *(undefined8 *)(param_1 + 8));
          *(undefined8 *)(param_1 + 8) = uVar4;
        }
      }
      else {
        local_30 = _Move<>(*(undefined1 **)param_2,*(undefined1 **)(param_2 + 8),
                           *(undefined1 **)param_1);
        FID_conflict__Destroy(param_1,local_30,*(longlong *)(param_1 + 8));
        lVar3 = FUN_180036650((longlong *)param_2);
        *(longlong *)(param_1 + 8) = lVar3 * 0x94 + *(longlong *)param_1;
      }
    }
  }
  return param_1;
}

