// rea decompile_all
// name: FUN_180028610
// address: 0x180028610
// body: available
// range: 0x180028610-0x180028c28 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_180028610(longlong param_1,longlong *param_2,undefined8 *param_3)

{
  int iVar1;
  undefined1 uVar2;
  longlong lVar3;
  ulonglong uVar4;
  void *pvVar5;
  undefined8 uVar6;
  _String_val<std::_Simple_types<char>_> *p_Var7;
  char *pcVar8;
  longlong lVar9;
  ulonglong local_80;
  int local_78;
  ulonglong local_70;
  
  local_78 = 0;
  lVar3 = FUN_180009510(param_3);
  if (*(longlong *)(lVar3 + 0x470) == 0) {
    FUN_180016480((longlong)param_3);
    local_78 = -0x1fffffe8;
  }
  else {
    lVar3 = FUN_180038250(param_2);
    if (lVar3 == 0) {
      FUN_180016480((longlong)param_3);
      local_78 = -0x1fffffe8;
    }
    else {
      uVar4 = FUN_180038250(param_2);
      lVar3 = FUN_180009510(param_3);
      if (uVar4 == *(uint *)(lVar3 + 0x450)) {
        uVar2 = VM_M_SetGlobalVarLockStatus
                          (*(undefined4 *)(param_1 + 0x48),*(undefined4 *)(param_1 + 0x48),1);
        for (local_80 = 0; uVar4 = FUN_180038250(param_2), local_80 < uVar4; local_80 = local_80 + 1
            ) {
          lVar3 = FUN_180009510(param_3);
          lVar3 = *(longlong *)(lVar3 + 0x470);
          pvVar5 = (void *)FUN_180038280(param_2,local_80);
          memcpy_s(pvVar5,0x100,(void *)(lVar3 + local_80 * 0x130),0x100);
          lVar3 = FUN_180038280(param_2,local_80);
          iVar1 = *(int *)(lVar3 + 0x100);
          if (iVar1 == 0) {
            lVar3 = FUN_180038280(param_2,local_80);
            lVar3 = FUN_180035220((longlong *)(lVar3 + 0x108));
            if (lVar3 == 0) {
              lVar3 = FUN_180038280(param_2,local_80);
              local_78 = VM_M_SetGlobalVarInt(*(undefined8 *)(param_1 + 8),lVar3,0,0);
            }
            else {
              lVar3 = FUN_180038280(param_2,local_80);
              pcVar8 = (char *)FUN_180038280(param_2,local_80);
              local_78 = FUN_1800299a0(param_1,pcVar8,(longlong *)(lVar3 + 0x108),uVar2,'\x01');
            }
          }
          else if (iVar1 == 1) {
            lVar3 = FUN_180038280(param_2,local_80);
            lVar3 = FUN_180035220((longlong *)(lVar3 + 0x120));
            if (lVar3 == 0) {
              lVar3 = FUN_180038280(param_2,local_80);
              local_78 = VM_M_SetGlobalVarFloat(*(undefined8 *)(param_1 + 8),lVar3,0,0);
            }
            else {
              lVar3 = FUN_180038280(param_2,local_80);
              pcVar8 = (char *)FUN_180038280(param_2,local_80);
              local_78 = FUN_18002a2a0(param_1,pcVar8,(longlong *)(lVar3 + 0x120),uVar2,'\x01');
            }
          }
          else if (iVar1 == 2) {
            lVar3 = FUN_180038280(param_2,local_80);
            lVar3 = FUN_1800047a0((longlong *)(lVar3 + 0x138));
            if (lVar3 == 0) {
              lVar3 = FUN_180038280(param_2,local_80);
              local_78 = VM_M_SetGlobalVarString(*(undefined8 *)(param_1 + 8),lVar3,0,0);
            }
            else {
              lVar3 = FUN_180038280(param_2,local_80);
              pcVar8 = (char *)FUN_180038280(param_2,local_80);
              local_78 = FUN_18002acf0(param_1,pcVar8,(longlong *)(lVar3 + 0x138),uVar2,'\x01');
            }
          }
          else if (iVar1 == 3) {
            lVar3 = FUN_180038280(param_2,local_80);
            lVar3 = FUN_1800047a0((longlong *)(lVar3 + 0x150));
            if (lVar3 != 0) {
              lVar3 = FUN_180038280(param_2,local_80);
              lVar3 = FUN_180035730((longlong *)(lVar3 + 0x150),0);
              uVar6 = FUN_180003ee0(lVar3);
              lVar3 = FUN_180038280(param_2,local_80);
              p_Var7 = (_String_val<std::_Simple_types<char>_> *)
                       FUN_180035730((longlong *)(lVar3 + 0x150),0);
              lVar3 = FUN_180003ec0(p_Var7);
              lVar9 = FUN_180038280(param_2,local_80);
              local_78 = FUN_18002b270(param_1,lVar9,lVar3,(int)uVar6,uVar2);
            }
          }
          else if (iVar1 == 4) {
            local_70 = 0;
            while( true ) {
              lVar3 = FUN_180038280(param_2,local_80);
              uVar4 = FUN_1800047a0((longlong *)(lVar3 + 0x150));
              if (uVar4 <= local_70) break;
              lVar3 = FUN_180038280(param_2,local_80);
              lVar3 = FUN_180035730((longlong *)(lVar3 + 0x150),local_70);
              uVar6 = FUN_180003ee0(lVar3);
              lVar3 = FUN_180038280(param_2,local_80);
              p_Var7 = (_String_val<std::_Simple_types<char>_> *)
                       FUN_180035730((longlong *)(lVar3 + 0x150),local_70);
              pvVar5 = (void *)FUN_180003ec0(p_Var7);
              pcVar8 = (char *)FUN_180038280(param_2,local_80);
              local_78 = FUN_18002b2e0(param_1,pcVar8,pvVar5,(int)uVar6,(undefined4)local_70);
              local_70 = local_70 + 1;
            }
          }
        }
        VM_M_SetGlobalVarLockStatus
                  (*(undefined4 *)(param_1 + 0x48),*(undefined4 *)(param_1 + 0x48),0);
        FUN_180016480((longlong)param_3);
      }
      else {
        FUN_180016480((longlong)param_3);
        local_78 = -0x1fffffe8;
      }
    }
  }
  return local_78;
}

