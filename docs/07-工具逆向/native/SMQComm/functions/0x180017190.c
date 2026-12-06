// rea decompile_all
// name: FUN_180017190
// address: 0x180017190
// body: available
// range: 0x180017190-0x1800174bc inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180017465) */
/* WARNING: Removing unreachable block (ram,0x00018001746c) */
/* WARNING: Removing unreachable block (ram,0x000180017476) */

void FUN_180017190(undefined4 param_1,char *param_2)

{
  longlong *plVar1;
  undefined8 *puVar2;
  char **ppcVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  void *pvVar6;
  char **ppcVar7;
  longlong in_RCX;
  longlong *plVar8;
  char *pcVar9;
  char *pcVar10;
  char *pcVar11;
  undefined1 auStack_98 [32];
  void *local_78 [2];
  undefined1 local_68 [8];
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined8 local_58;
  char *local_48;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  char *local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_98;
  pcVar11 = param_2;
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    pcVar11 = *(char **)param_2;
  }
  pcVar11 = pcVar11 + *(longlong *)(param_2 + 0x10);
  pcVar10 = (char *)0x0;
  local_38 = (char *)0x0;
  plVar1 = *(longlong **)(in_RCX + 0x80);
  for (plVar8 = *(longlong **)(in_RCX + 0x78); plVar8 != plVar1; plVar8 = plVar8 + 1) {
    puVar2 = (undefined8 *)*plVar8;
    if (puVar2 != (undefined8 *)0x0) {
      param_1 = (**(code **)*puVar2)(puVar2,1);
    }
  }
  *(undefined8 *)(in_RCX + 0x80) = *(undefined8 *)(in_RCX + 0x78);
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    param_2 = *(char **)param_2;
  }
  if (param_2 != pcVar11) {
    do {
      if (*param_2 == '%') {
        if (pcVar10 != (char *)0x0) {
          local_38 = (char *)0x0;
          ppcVar7 = *(char ***)(in_RCX + 0x80);
          pcVar9 = pcVar10;
          local_48 = pcVar10;
          if ((&local_48 < ppcVar7) && (ppcVar3 = *(char ***)(in_RCX + 0x78), ppcVar3 <= &local_48))
          {
            if (ppcVar7 == *(char ***)(in_RCX + 0x88)) {
              param_1 = FUN_18001c2b0(in_RCX + 0x78);
            }
            puVar2 = (undefined8 *)
                     (*(longlong *)(in_RCX + 0x78) +
                     ((longlong)&local_48 - (longlong)ppcVar3 >> 3) * 8);
            puVar4 = *(undefined8 **)(in_RCX + 0x80);
            if (puVar4 != (undefined8 *)0x0) {
              uVar5 = *puVar2;
              *puVar2 = 0;
              *puVar4 = uVar5;
              pcVar9 = local_48;
            }
          }
          else {
            if (ppcVar7 == *(char ***)(in_RCX + 0x88)) {
              param_1 = FUN_18001c2b0(in_RCX + 0x78);
            }
            if (*(undefined8 **)(in_RCX + 0x80) != (undefined8 *)0x0) {
              pcVar9 = (char *)0x0;
              **(undefined8 **)(in_RCX + 0x80) = pcVar10;
            }
          }
          *(longlong *)(in_RCX + 0x80) = *(longlong *)(in_RCX + 0x80) + 8;
          pcVar10 = (char *)0x0;
          if (pcVar9 != (char *)0x0) {
            param_1 = (*(code *)**(undefined8 **)pcVar9)(pcVar9,1);
          }
        }
        local_48 = param_2 + 1;
        FUN_180017070(param_1,local_68,&local_48,pcVar11);
        if (local_48 == pcVar11) break;
        uStack_40 = uStack_60;
        uStack_3c = uStack_5c;
        param_1 = FUN_180016280(in_RCX,*local_48,&local_48);
        param_2 = local_48;
      }
      else {
        if (pcVar10 == (char *)0x0) {
          ppcVar7 = (char **)FUN_18001e180(local_78);
          pvVar6 = local_78[0];
          if (&local_38 != ppcVar7) {
            pcVar10 = *ppcVar7;
            *ppcVar7 = (char *)0x0;
            local_38 = pcVar10;
          }
          if (local_78[0] != (void *)0x0) {
            if (0xf < *(ulonglong *)((longlong)local_78[0] + 0x30)) {
              operator_delete(*(void **)((longlong)local_78[0] + 0x18));
            }
            *(undefined8 *)((longlong)pvVar6 + 0x30) = 0xf;
            *(undefined8 *)((longlong)pvVar6 + 0x28) = 0;
            *(undefined1 *)((longlong)pvVar6 + 0x18) = 0;
            operator_delete(pvVar6);
          }
        }
        param_1 = FUN_18001bc40(pcVar10 + 0x18,1,*param_2);
      }
      param_2 = param_2 + 1;
    } while (param_2 != pcVar11);
    if (pcVar10 != (char *)0x0) {
      local_38 = (char *)0x0;
      ppcVar7 = *(char ***)(in_RCX + 0x80);
      pcVar11 = pcVar10;
      local_48 = pcVar10;
      if ((&local_48 < ppcVar7) && (ppcVar3 = *(char ***)(in_RCX + 0x78), ppcVar3 <= &local_48)) {
        if (ppcVar7 == *(char ***)(in_RCX + 0x88)) {
          FUN_18001c2b0(in_RCX + 0x78);
        }
        puVar2 = (undefined8 *)
                 (*(longlong *)(in_RCX + 0x78) + ((longlong)&local_48 - (longlong)ppcVar3 >> 3) * 8)
        ;
        puVar4 = *(undefined8 **)(in_RCX + 0x80);
        if (puVar4 != (undefined8 *)0x0) {
          uVar5 = *puVar2;
          *puVar2 = 0;
          *puVar4 = uVar5;
          pcVar11 = local_48;
        }
      }
      else {
        if (ppcVar7 == *(char ***)(in_RCX + 0x88)) {
          FUN_18001c2b0(in_RCX + 0x78);
        }
        if (*(undefined8 **)(in_RCX + 0x80) != (undefined8 *)0x0) {
          pcVar11 = (char *)0x0;
          **(undefined8 **)(in_RCX + 0x80) = pcVar10;
        }
      }
      *(longlong *)(in_RCX + 0x80) = *(longlong *)(in_RCX + 0x80) + 8;
      if (pcVar11 != (char *)0x0) {
        (*(code *)**(undefined8 **)pcVar11)(pcVar11,1);
      }
    }
  }
  return;
}

