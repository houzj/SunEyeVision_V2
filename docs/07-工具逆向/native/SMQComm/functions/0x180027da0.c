// rea decompile_all
// name: FUN_180027da0
// address: 0x180027da0
// body: available
// range: 0x180027da0-0x18002807f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180027e23 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_180027da0(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 *param_4,
             undefined8 param_5,longlong *param_6)

{
  int *piVar1;
  char cVar2;
  longlong *plVar3;
  code *pcVar4;
  undefined8 *puVar5;
  longlong lVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plVar9;
  
  if (0x2e8ba2e8ba2e8b8 < (ulonglong)param_1[1]) {
    param_5 = param_6 + 5;
    puVar5 = (undefined8 *)*param_5;
    if (puVar5 != (undefined8 *)0x0) {
      LOCK();
      piVar1 = (int *)(puVar5 + 1);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if ((*piVar1 == 0) && (*(char *)((longlong)puVar5 + 0xc) == '\0')) {
        *(undefined1 *)((longlong)puVar5 + 0xc) = 1;
        (**(code **)*puVar5)(puVar5,1,param_3,param_4,0xfffffffffffffffe);
      }
    }
    if ((LPCRITICAL_SECTION)(param_6 + 6) != (LPCRITICAL_SECTION)0x0) {
      DeleteCriticalSection((LPCRITICAL_SECTION)(param_6 + 6));
    }
    operator_delete(param_6);
    std::_Xlength_error("map/set<T> too long");
    pcVar4 = (code *)swi(3);
    puVar5 = (undefined8 *)(*pcVar4)();
    return puVar5;
  }
  param_1[1] = param_1[1] + 1;
  param_6[1] = (longlong)param_4;
  if (param_4 == (undefined8 *)*param_1) {
    ((undefined8 *)*param_1)[1] = param_6;
    *(longlong **)*param_1 = param_6;
    lVar6 = *param_1;
  }
  else {
    if ((char)param_3 != '\0') {
      *param_4 = param_6;
      if (param_4 == *(undefined8 **)*param_1) {
        *(longlong **)*param_1 = param_6;
      }
      goto LAB_180027e71;
    }
    param_4[2] = param_6;
    lVar6 = *param_1;
    if (param_4 != *(undefined8 **)(lVar6 + 0x10)) goto LAB_180027e71;
  }
  *(longlong **)(lVar6 + 0x10) = param_6;
LAB_180027e71:
  cVar2 = *(char *)(param_6[1] + 0x18);
  plVar7 = param_6;
  do {
    if (cVar2 != '\0') {
      *(undefined1 *)(*(longlong *)(*param_1 + 8) + 0x18) = 1;
      *param_2 = param_6;
      return param_2;
    }
    plVar8 = (longlong *)plVar7[1];
    plVar9 = *(longlong **)plVar8[1];
    if (plVar8 == plVar9) {
      lVar6 = ((longlong *)plVar8[1])[2];
      if (*(char *)(lVar6 + 0x18) == '\0') {
        *(undefined1 *)(plVar8 + 3) = 1;
        *(undefined1 *)(lVar6 + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar7[1] + 8) + 0x18) = 0;
        plVar7 = *(longlong **)(plVar7[1] + 8);
      }
      else {
        if (plVar7 == (longlong *)plVar8[2]) {
          plVar7 = (longlong *)plVar8[2];
          plVar8[2] = *plVar7;
          if (*(char *)(*plVar7 + 0x19) == '\0') {
            *(longlong **)(*plVar7 + 8) = plVar8;
          }
          plVar7[1] = plVar8[1];
          if (plVar8 == *(longlong **)(*param_1 + 8)) {
            *(longlong **)(*param_1 + 8) = plVar7;
          }
          else {
            plVar9 = (longlong *)plVar8[1];
            if (plVar8 == (longlong *)*plVar9) {
              *plVar9 = (longlong)plVar7;
            }
            else {
              plVar9[2] = (longlong)plVar7;
            }
          }
          *plVar7 = (longlong)plVar8;
          plVar8[1] = (longlong)plVar7;
          plVar7 = plVar8;
        }
        *(undefined1 *)(plVar7[1] + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar7[1] + 8) + 0x18) = 0;
        plVar8 = *(longlong **)(plVar7[1] + 8);
        plVar9 = (longlong *)*plVar8;
        *plVar8 = plVar9[2];
        if (*(char *)(plVar9[2] + 0x19) == '\0') {
          *(longlong **)(plVar9[2] + 8) = plVar8;
        }
        plVar9[1] = plVar8[1];
        if (plVar8 == *(longlong **)(*param_1 + 8)) {
          *(longlong **)(*param_1 + 8) = plVar9;
        }
        else {
          plVar3 = (longlong *)plVar8[1];
          if (plVar8 == (longlong *)plVar3[2]) {
            plVar3[2] = (longlong)plVar9;
          }
          else {
            *plVar3 = (longlong)plVar9;
          }
        }
        plVar9[2] = (longlong)plVar8;
LAB_180028052:
        plVar8[1] = (longlong)plVar9;
      }
    }
    else {
      if ((char)plVar9[3] != '\0') {
        if (plVar7 == (longlong *)*plVar8) {
          lVar6 = *plVar8;
          *plVar8 = *(longlong *)(lVar6 + 0x10);
          if (*(char *)(*(longlong *)(lVar6 + 0x10) + 0x19) == '\0') {
            *(longlong **)(*(longlong *)(lVar6 + 0x10) + 8) = plVar8;
          }
          *(longlong *)(lVar6 + 8) = plVar8[1];
          if (plVar8 == *(longlong **)(*param_1 + 8)) {
            *(longlong *)(*param_1 + 8) = lVar6;
          }
          else {
            plVar7 = (longlong *)plVar8[1];
            if (plVar8 == (longlong *)plVar7[2]) {
              plVar7[2] = lVar6;
            }
            else {
              *plVar7 = lVar6;
            }
          }
          *(longlong **)(lVar6 + 0x10) = plVar8;
          plVar8[1] = lVar6;
          plVar7 = plVar8;
        }
        *(undefined1 *)(plVar7[1] + 0x18) = 1;
        *(undefined1 *)(*(longlong *)(plVar7[1] + 8) + 0x18) = 0;
        plVar8 = *(longlong **)(plVar7[1] + 8);
        plVar9 = (longlong *)plVar8[2];
        plVar8[2] = *plVar9;
        if (*(char *)(*plVar9 + 0x19) == '\0') {
          *(longlong **)(*plVar9 + 8) = plVar8;
        }
        plVar9[1] = plVar8[1];
        if (plVar8 == *(longlong **)(*param_1 + 8)) {
          *(longlong **)(*param_1 + 8) = plVar9;
        }
        else {
          puVar5 = (undefined8 *)plVar8[1];
          if (plVar8 == (longlong *)*puVar5) {
            *puVar5 = plVar9;
          }
          else {
            puVar5[2] = plVar9;
          }
        }
        *plVar9 = (longlong)plVar8;
        goto LAB_180028052;
      }
      *(undefined1 *)(plVar8 + 3) = 1;
      *(undefined1 *)(plVar9 + 3) = 1;
      *(undefined1 *)(*(longlong *)(plVar7[1] + 8) + 0x18) = 0;
      plVar7 = *(longlong **)(plVar7[1] + 8);
    }
    cVar2 = *(char *)(plVar7[1] + 0x18);
  } while( true );
}

