// rea decompile_all
// name: FUN_180006fe0
// address: 0x180006fe0
// body: available
// range: 0x180006fe0-0x180007166 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180006fe0(longlong *param_1)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  longlong *plVar9;
  longlong *plVar10;
  undefined8 local_res10;
  undefined8 local_res18;
  
  *param_1 = (longlong)CModuleSharedMemoryBase::vftable;
  puVar4 = (undefined8 *)param_1[0xe];
  puVar5 = (undefined8 *)*puVar4;
  plVar10 = param_1;
  while (puVar5 != puVar4) {
    puVar6 = (undefined8 *)puVar5[5];
    for (puVar7 = (undefined8 *)*puVar6; puVar7 != puVar6; puVar7 = (undefined8 *)*puVar7) {
      FUN_180008290(plVar10,0xffffffff,(undefined8 *)puVar7[2]);
    }
    plVar8 = (longlong *)puVar5[5];
    plVar9 = (longlong *)*plVar8;
    *plVar8 = (longlong)plVar8;
    *(undefined8 *)(puVar5[5] + 8) = puVar5[5];
    puVar5[6] = 0;
    if (plVar9 != (longlong *)puVar5[5]) {
      do {
        plVar10 = plVar9;
        plVar9 = (longlong *)*plVar10;
        plVar8 = (longlong *)plVar10[3];
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar2 = (int *)((longlong)plVar8 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar8 + 8))(plVar8);
            }
          }
        }
        operator_delete(plVar10);
      } while (plVar9 != (longlong *)puVar5[5]);
    }
    if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
      puVar6 = (undefined8 *)puVar5[2];
      if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
        cVar3 = *(char *)((longlong)*puVar6 + 0x19);
        puVar5 = puVar6;
        puVar6 = (undefined8 *)*puVar6;
        while (cVar3 == '\0') {
          cVar3 = *(char *)((longlong)*puVar6 + 0x19);
          puVar5 = puVar6;
          puVar6 = (undefined8 *)*puVar6;
        }
      }
      else {
        cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
        puVar7 = (undefined8 *)puVar5[1];
        puVar6 = puVar5;
        while ((puVar5 = puVar7, cVar3 == '\0' && (puVar6 == (undefined8 *)puVar5[2]))) {
          cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar7 = (undefined8 *)puVar5[1];
          puVar6 = puVar5;
        }
      }
    }
  }
  FUN_180008c50(param_1 + 0xe,&local_res10,*(longlong **)param_1[0xe],(longlong *)param_1[0xe]);
  operator_delete((void *)param_1[0xe]);
  FUN_180008b20(param_1 + 0xc,&local_res18,*(longlong **)param_1[0xc],(longlong *)param_1[0xc]);
                    /* WARNING: Could not recover jumptable at 0x000180007160. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)param_1[0xc]);
  return;
}

