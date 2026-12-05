// rea decompile_all
// name: FUN_1800062e0
// address: 0x1800062e0
// body: available
// range: 0x1800062e0-0x180006434 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_1800062e0(longlong *param_1,undefined8 *param_2,undefined8 param_3,int *param_4,
             longlong *param_5)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  bool bVar6;
  longlong *plVar7;
  undefined8 in_stack_ffffffffffffffc8;
  undefined8 local_28;
  longlong *local_20;
  undefined8 local_18;
  
  local_18 = 0xfffffffffffffffe;
  local_20 = param_5;
  plVar2 = (longlong *)*param_1;
  bVar6 = true;
  plVar7 = plVar2;
  if (*(char *)(plVar2[1] + 0x19) == '\0') {
    plVar4 = (longlong *)plVar2[1];
    do {
      plVar7 = plVar4;
      bVar6 = *param_4 < *(int *)((longlong)plVar7 + 0x1c);
      if (bVar6) {
        plVar4 = (longlong *)*plVar7;
      }
      else {
        plVar4 = (longlong *)plVar7[2];
      }
    } while (*(char *)((longlong)plVar4 + 0x19) == '\0');
  }
  plVar4 = plVar7;
  if (bVar6 != false) {
    if (plVar7 == (longlong *)*plVar2) {
      puVar5 = FUN_180006030(param_1,&local_28,'\x01',plVar7,in_stack_ffffffffffffffc8,param_5);
      *param_2 = *puVar5;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
      plVar4 = (longlong *)*plVar7;
      if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
        cVar1 = *(char *)(plVar4[2] + 0x19);
        plVar2 = (longlong *)plVar4[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)(plVar2[2] + 0x19);
          plVar4 = plVar2;
          plVar2 = (longlong *)plVar2[2];
        }
      }
      else {
        cVar1 = *(char *)(plVar7[1] + 0x19);
        plVar2 = (longlong *)plVar7[1];
        plVar4 = plVar7;
        while ((plVar3 = plVar2, cVar1 == '\0' && (plVar4 == (longlong *)*plVar3))) {
          cVar1 = *(char *)(plVar3[1] + 0x19);
          plVar2 = (longlong *)plVar3[1];
          plVar4 = plVar3;
        }
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          plVar4 = plVar3;
        }
      }
    }
    else {
      plVar4 = (longlong *)plVar7[2];
    }
  }
  if (*(int *)((longlong)plVar4 + 0x1c) < *param_4) {
    puVar5 = FUN_180006030(param_1,&local_28,bVar6,plVar7,in_stack_ffffffffffffffc8,param_5);
    *param_2 = *puVar5;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    operator_delete(param_5);
    *param_2 = plVar4;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

