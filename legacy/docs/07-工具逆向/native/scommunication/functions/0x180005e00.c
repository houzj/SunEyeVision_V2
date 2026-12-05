// rea decompile_all
// name: FUN_180005e00
// address: 0x180005e00
// body: available
// range: 0x180005e00-0x180006029 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_180005e00(longlong *param_1,undefined8 *param_2,longlong *param_3,int *param_4,longlong *param_5
             )

{
  char cVar1;
  int iVar2;
  int iVar3;
  longlong *plVar4;
  int iVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  undefined8 in_stack_ffffffffffffffc8;
  longlong *local_28 [2];
  undefined8 local_18;
  
  local_18 = 0xfffffffffffffffe;
  local_28[0] = param_5;
  if (param_1[1] == 0) {
    FUN_180006030(param_1,param_2,'\x01',(undefined8 *)*param_1,in_stack_ffffffffffffffc8,param_5);
  }
  else {
    plVar4 = (longlong *)*param_1;
    if (param_3 == (longlong *)*plVar4) {
      if (*param_4 < *(int *)((longlong)param_3 + 0x1c)) {
        FUN_180006030(param_1,param_2,'\x01',param_3,in_stack_ffffffffffffffc8,param_5);
        return param_2;
      }
    }
    else if (param_3 == plVar4) {
      if (*(int *)(plVar4[2] + 0x1c) < *param_4) {
        FUN_180006030(param_1,param_2,'\0',(undefined8 *)plVar4[2],in_stack_ffffffffffffffc8,param_5
                     );
        return param_2;
      }
    }
    else {
      iVar2 = *param_4;
      iVar3 = *(int *)((longlong)param_3 + 0x1c);
      iVar5 = iVar3 - iVar2;
      if (iVar2 < iVar3) {
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar9 = (longlong *)*param_3;
          if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
            cVar1 = *(char *)(plVar9[2] + 0x19);
            plVar6 = (longlong *)plVar9[2];
            while (cVar1 == '\0') {
              cVar1 = *(char *)(plVar6[2] + 0x19);
              plVar9 = plVar6;
              plVar6 = (longlong *)plVar6[2];
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar6 = (longlong *)param_3[1];
            plVar9 = param_3;
            while ((plVar7 = plVar6, cVar1 == '\0' && (plVar9 == (longlong *)*plVar7))) {
              cVar1 = *(char *)(plVar7[1] + 0x19);
              plVar6 = (longlong *)plVar7[1];
              plVar9 = plVar7;
            }
            if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
              plVar9 = plVar7;
            }
          }
        }
        else {
          plVar9 = (longlong *)param_3[2];
        }
        if (*(int *)((longlong)plVar9 + 0x1c) < iVar2) {
          if (*(char *)(plVar9[2] + 0x19) != '\0') {
            FUN_180006030(param_1,param_2,'\0',plVar9,in_stack_ffffffffffffffc8,param_5);
            return param_2;
          }
          FUN_180006030(param_1,param_2,'\x01',param_3,in_stack_ffffffffffffffc8,param_5);
          return param_2;
        }
        iVar3 = *(int *)((longlong)param_3 + 0x1c);
        iVar5 = iVar3 - iVar2;
      }
      if (SBORROW4(iVar3,iVar2) != iVar5 < 0) {
        plVar9 = param_3;
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar9 = (longlong *)param_3[2];
          if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar9 + 0x19);
            plVar6 = (longlong *)*plVar9;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar6 + 0x19);
              plVar9 = plVar6;
              plVar6 = (longlong *)*plVar6;
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar7 = (longlong *)param_3[1];
            plVar6 = param_3;
            while ((plVar9 = plVar7, cVar1 == '\0' && (plVar6 == (longlong *)plVar9[2]))) {
              cVar1 = *(char *)(plVar9[1] + 0x19);
              plVar7 = (longlong *)plVar9[1];
              plVar6 = plVar9;
            }
          }
        }
        if ((plVar9 == plVar4) || (iVar2 < *(int *)((longlong)plVar9 + 0x1c))) {
          if (*(char *)(param_3[2] + 0x19) != '\0') {
            FUN_180006030(param_1,param_2,'\0',param_3,in_stack_ffffffffffffffc8,param_5);
            return param_2;
          }
          FUN_180006030(param_1,param_2,'\x01',plVar9,in_stack_ffffffffffffffc8,param_5);
          return param_2;
        }
      }
    }
    puVar8 = FUN_1800062e0(param_1,local_28,param_3,param_4,param_5);
    *param_2 = *puVar8;
  }
  return param_2;
}

