// rea decompile_all
// name: FUN_180027460
// address: 0x180027460
// body: available
// range: 0x180027460-0x18002770d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_180027460(longlong *param_1,undefined8 *param_2,longlong *param_3,ushort *param_4,
             longlong *param_5)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 in_stack_ffffffffffffffc8;
  undefined8 local_20 [3];
  
  if (param_1[1] == 0) {
    FUN_180027bb0(param_1,param_2,'\x01',(undefined8 *)*param_1,in_stack_ffffffffffffffc8,param_5);
  }
  else {
    plVar6 = (longlong *)*param_1;
    plVar7 = param_3;
    if (param_3 == (longlong *)*plVar6) {
      uVar4 = FUN_180026ea0(param_4,(ushort *)(param_3 + 4));
      if ((int)uVar4 < 0) {
        FUN_180027bb0(param_1,param_2,'\x01',param_3,in_stack_ffffffffffffffc8,param_5);
        return param_2;
      }
    }
    else if (param_3 == plVar6) {
      uVar4 = FUN_180026ea0((ushort *)(plVar6[2] + 0x20),param_4);
      plVar7 = param_3;
      if ((int)uVar4 < 0) {
        FUN_180027bb0(param_1,param_2,'\0',*(undefined8 **)(*param_1 + 0x10),
                      in_stack_ffffffffffffffc8,param_5);
        return param_2;
      }
    }
    else {
      uVar4 = FUN_180026ea0(param_4,(ushort *)(param_3 + 4));
      if ((int)uVar4 < 0) {
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar6 = (longlong *)*param_3;
          if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
            cVar1 = *(char *)(plVar6[2] + 0x19);
            plVar2 = (longlong *)plVar6[2];
            while (cVar1 == '\0') {
              cVar1 = *(char *)(plVar2[2] + 0x19);
              plVar6 = plVar2;
              plVar2 = (longlong *)plVar2[2];
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar2 = (longlong *)param_3[1];
            plVar6 = param_3;
            while ((plVar3 = plVar2, cVar1 == '\0' && (plVar6 == (longlong *)*plVar3))) {
              cVar1 = *(char *)(plVar3[1] + 0x19);
              plVar2 = (longlong *)plVar3[1];
              plVar6 = plVar3;
            }
            if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
              plVar6 = plVar3;
            }
          }
        }
        else {
          plVar6 = (longlong *)param_3[2];
        }
        uVar4 = FUN_180026ea0((ushort *)(plVar6 + 4),param_4);
        if ((int)uVar4 < 0) {
          if (*(char *)(plVar6[2] + 0x19) != '\0') {
            FUN_180027bb0(param_1,param_2,'\0',plVar6,in_stack_ffffffffffffffc8,param_5);
            return param_2;
          }
          FUN_180027bb0(param_1,param_2,'\x01',param_3,in_stack_ffffffffffffffc8,param_5);
          return param_2;
        }
      }
      uVar4 = FUN_180026ea0((ushort *)(param_3 + 4),param_4);
      if ((int)uVar4 < 0) {
        plVar6 = param_3;
        if (*(char *)((longlong)param_3 + 0x19) == '\0') {
          plVar6 = (longlong *)param_3[2];
          if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar6 + 0x19);
            plVar2 = (longlong *)*plVar6;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar2 + 0x19);
              plVar6 = plVar2;
              plVar2 = (longlong *)*plVar2;
            }
          }
          else {
            cVar1 = *(char *)(param_3[1] + 0x19);
            plVar3 = (longlong *)param_3[1];
            plVar2 = param_3;
            while ((plVar6 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)plVar6[2]))) {
              cVar1 = *(char *)(plVar6[1] + 0x19);
              plVar3 = (longlong *)plVar6[1];
              plVar2 = plVar6;
            }
          }
        }
        if ((plVar6 == (longlong *)*param_1) ||
           (uVar4 = FUN_180026ea0(param_4,(ushort *)(plVar6 + 4)), (int)uVar4 < 0)) {
          if (*(char *)(param_3[2] + 0x19) != '\0') {
            FUN_180027bb0(param_1,param_2,'\0',param_3,in_stack_ffffffffffffffc8,param_5);
            return param_2;
          }
          FUN_180027bb0(param_1,param_2,'\x01',plVar6,in_stack_ffffffffffffffc8,param_5);
          return param_2;
        }
      }
    }
    puVar5 = FUN_180027e80(param_1,local_20,plVar7,param_4,param_5);
    *param_2 = *puVar5;
  }
  return param_2;
}

