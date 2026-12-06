// rea decompile_all
// name: FUN_18000ec70
// address: 0x18000ec70
// body: available
// range: 0x18000ec70-0x18000ef3a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


byte * FUN_18000ec70(longlong param_1,byte *param_2,undefined8 *param_3)

{
  undefined4 uVar1;
  bool bVar2;
  byte *local_res10;
  undefined8 *local_20;
  
  uVar1 = *(undefined4 *)(param_1 + 0xa0);
  local_res10 = (byte *)FUN_18000d450(param_2,(int *)(param_1 + 0xa0));
  if (*local_res10 == 0) {
    *param_3 = 0;
  }
  else {
    bVar2 = FUN_18000d600((char *)local_res10,PTR_DAT_180067018,2);
    if (bVar2) {
      local_20 = FUN_180013e90(param_1,(longlong *)(param_1 + 0x288));
      *(undefined4 *)(local_20 + 6) = *(undefined4 *)(param_1 + 0xa0);
      local_res10 = local_res10 + 2;
    }
    else {
      bVar2 = FUN_18000d600((char *)local_res10,PTR_DAT_180067020,4);
      if (bVar2) {
        local_20 = FUN_180013f40(param_1,(longlong *)(param_1 + 0x288));
        *(undefined4 *)(local_20 + 6) = *(undefined4 *)(param_1 + 0xa0);
        local_res10 = local_res10 + 4;
      }
      else {
        bVar2 = FUN_18000d600((char *)local_res10,PTR_s_<_[CDATA[_1800670f8,9);
        if (bVar2) {
          local_20 = FUN_180013ff0(param_1,(longlong *)(param_1 + 0x208));
          *(undefined4 *)(local_20 + 6) = *(undefined4 *)(param_1 + 0xa0);
          local_res10 = local_res10 + 9;
          FUN_18000d6c0((longlong)local_20,1);
        }
        else {
          bVar2 = FUN_18000d600((char *)local_res10,PTR_DAT_180067048,2);
          if (bVar2) {
            local_20 = FUN_1800140a0(param_1,(longlong *)(param_1 + 0x288));
            *(undefined4 *)(local_20 + 6) = *(undefined4 *)(param_1 + 0xa0);
            local_res10 = local_res10 + 2;
          }
          else {
            bVar2 = FUN_18000d600((char *)local_res10,PTR_DAT_180067120,1);
            if (bVar2) {
              local_20 = FUN_180014150(param_1,(longlong *)(param_1 + 0x108));
              *(undefined4 *)(local_20 + 6) = *(undefined4 *)(param_1 + 0xa0);
              local_res10 = local_res10 + 1;
            }
            else {
              local_20 = FUN_180013ff0(param_1,(longlong *)(param_1 + 0x208));
              *(undefined4 *)(local_20 + 6) = *(undefined4 *)(param_1 + 0xa0);
              *(undefined4 *)(param_1 + 0xa0) = uVar1;
              local_res10 = param_2;
            }
          }
        }
      }
    }
    *param_3 = local_20;
  }
  return local_res10;
}

